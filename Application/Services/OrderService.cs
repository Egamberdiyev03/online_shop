using Application.DTOs.CurierDto;
using Application.DTOs.DeliveryDto;
using Application.DTOs.Order;
using Application.DTOs.OrderItem;
using Application.DTOs.Payment;
using Application.Extentions;
using Application.Interfaces;
using Application.Services.DeliveryServices.Application.Services;
using AutoMapper;
using DataAccess.Database;
using DataAccess.Filter;
using DataAccess.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using System.ComponentModel.Design;
using System.Globalization;
using System.Linq.Expressions;
using System.Net;
using System.Security.AccessControl;
//using Telegram.Bot.Types;
namespace Application.Services
{
    public  class OrderService : IOrderService
    {
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<Cart> _cartRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<CompanyBranch> _branchRepository;
        private readonly IRepository<User> _userRepo; 
        private readonly INotificationService _notificationservice;
        private readonly INotificationRepository _notificationRepository;
        private readonly IRepository<CurierProfile> _curierRepository;
        private readonly IDeliveryFeeService _feeService;
        private readonly IMapper _mapper;
        public OrderService
            (IRepository<Order> orderRepository,
            IMapper mapper,
            IRepository<Cart> cartRepository,
            IRepository<CompanyBranch> branchRepository,
            IRepository<Product> productRepository,
            INotificationService notificationservice,
            INotificationRepository notificationRepository,
            IRepository<CurierProfile> curierRepository,
            IDeliveryFeeService feeService,
            IRepository<User> userRepo
            )
        {
            _orderRepository = orderRepository;
            _cartRepository = cartRepository;
            _branchRepository = branchRepository;
            _productRepository = productRepository;
            _mapper = mapper;
            _notificationservice = notificationservice;
            _notificationRepository = notificationRepository;
            _curierRepository = curierRepository;
            _feeService = feeService;
            _userRepo = userRepo;
        }
        public async Task<ResponseModel<bool>> CreateOrder (int UserId,CreateOrderDto? dto=null)
        {      
            var cart = await _cartRepository
                .GetAsQueryable()
                .Include(c => c.CartItems)
                .ThenInclude(t=>t.Product)
                .FirstOrDefaultAsync(s => s.UserId == UserId);

            if (cart == null)
                return new($"Bu Userda faol savat topilmadi ", HttpStatusCode.NotFound);

            var items = cart.CartItems.ToList();

            if (!items.Any())
                return new("Savat bo`sh", HttpStatusCode.BadRequest);

            var orderBranchId = items.First().Product.CompanyBranchId;

            if (items.Any(i => i.Product.CompanyBranchId != orderBranchId))
                return new("Savatda turli filial mahsulotlari bor. Savatni tozalab, qayta qo'shing.", HttpStatusCode.BadRequest);

            foreach(var item in items)
            {
                if (item.Product.Quantity < item.Quantity)
                {
                    return new($"\"{item.Product.Name}\" mahsulotidan yetarli miqdorda qolmagan. Omborda: {item.Product.Quantity} ta", HttpStatusCode.BadRequest);
                }
            }
            
            decimal deliveryFee = 0; double distanceKm = 0;
            if (dto?.DeliveryLatitude != null && dto.DeliveryLongitude != null)
            {
                var branch = await _branchRepository.GetByIdAsync(orderBranchId);

                if (branch?.Latitude == null || branch.Longitude == null)
                    return new("Filial lokatsiyasi kiritilmagan", HttpStatusCode.BadRequest);

                var fee = _feeService.Calculate(branch.Latitude.Value, branch.Longitude.Value,
                    dto.DeliveryLatitude.Value, dto.DeliveryLongitude.Value,
                    items.Sum(i => i.Product.Price * i.Quantity));
                if (!fee.IsAvailable) return new(fee.Error!, HttpStatusCode.BadRequest);
                deliveryFee = fee.Fee; distanceKm = fee.DistanceKm;
            }
            
            Order order;
            await using var transaction = await _orderRepository.BeginTransactionAsync();
            try
            {
                decimal totalPrice = items.Sum(i => i.Product.Price * i.Quantity);

                foreach (var item in items)
                {
                    item.Product.Quantity -= item.Quantity;
                    await _productRepository.UpdateAsync(item.Product);
                }

                 order = new Order
                {
                    CompanyBranchId = orderBranchId,
                    TotalPrice = totalPrice,
                    CreatedAt = DateTime.UtcNow,
                    UserId = cart.UserId,
                    Status = OrderStatus.Pending,
                    ProductCount = cart.CartItems.Count,
                     DeliveryAddress = dto?.DeliveryAddress,
                     DeliveryLatitude = dto?.DeliveryLatitude,
                     DeliveryLongitude = dto?.DeliveryLongitude,
                     DeliveryNotes = dto?.DeliveryNotes,
                     DeliveryFee = deliveryFee,
                     DistanceKm = distanceKm,
                     OrderItems = cart.CartItems.Select(o => new OrderItem
                    {
                        ProductId = o.ProductId,
                        Quantity = o.Quantity,
                        UnitPrice = o.Product.Price
                    }).ToList()
                };

                await _orderRepository.AddAsync(order);
                await _cartRepository.DeleteAsync(cart.Id);
                await _orderRepository.SaveChangesAsync();

                await transaction.CommitAsync();
            }

            catch
            {
                await transaction.RollbackAsync();           // xato bo'lsa hammasi bekor
                throw;
            }
            try 
            { 
                await _notificationservice.SendAsync(UserId, NotificationFactory.Created(order.Id, orderBranchId));
                await _notificationRepository.SaveChangesAsync();

                var branchAdmins = await _userRepo.GetAsQueryable()
                   .Where(b => b.Role == Role.SuperAdmin || b.CompanyBranchId == orderBranchId)
                   .Select(u => u.Id)
                    .ToListAsync();

                await _notificationservice.SendToUsersAsync(branchAdmins, NotificationFactory.NewForBranch(order.Id, orderBranchId));
                await _notificationRepository.SaveChangesAsync();
                //await _notificationservice.SendToUsersAsync(branchAdmins, notificationRequestToBranchAdmin);
            }
            catch
            {
                // Bildirishnoma yuborishdagi xatolik asosiy amalni to'xtatmaydi
            }
         return new(true);
        }
        public async Task<ResponseModel<PagedResult<OrderDto>>> GetAllOrder(PagedQuery filter)
        {
            var query = _orderRepository.GetAsQueryable().AsNoTracking();

            if(filter.Filters != null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
            }

            var items = await query.Select(ToDto).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }
        public async Task<ResponseModel<OrderDto>> GetOrderById(int id)
        {
           var order= await _orderRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(o=>o.Id==id)
                .Select(ToDto)
                .FirstOrDefaultAsync();

            if (order == null)
                return new($"Order topilmadi", HttpStatusCode.NotFound);

            return new(order);
        }
        public async Task<ResponseModel<PagedResult<OrderDto>>> GetByOrderUserId (int UserId, PagedQuery filter)
        {
            var query = _orderRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(c => c.UserId == UserId);
            
            if(filter.Filters != null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if(!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
            }

            var items = await query.Select(ToDto).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }
        public async Task<ResponseModel<PagedResult<OrderDto>>> GetOrdersByBranchId(int branchId,PagedQuery filter)
        {
            var query = _orderRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(c => c.CompanyBranchId == branchId);

            if(filter.Filters != null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
            }

            var items = await query.Select(ToDto).ToPagedListAsync(filter.PageNumber, filter.PageSize);
           
            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }
        public async Task<ResponseModel<PagedResult<OrderDto>>> GetOrdersByDateRange(DateTime from, DateTime to,PagedQuery filter)
        {
            var uzbekistanTimeZone = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tashkent");
            from = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(from, DateTimeKind.Unspecified), uzbekistanTimeZone);
            to = TimeZoneInfo.ConvertTimeToUtc(DateTime.SpecifyKind(to, DateTimeKind.Unspecified), uzbekistanTimeZone);

            var query = _orderRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(c => c.CreatedAt >= from && c.CreatedAt <= to);

            var items = await query.Select(ToDto).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }
        public async Task<ResponseModel<bool>> UpdateOrderStatus(int orderId, OrderStatus status)
        {
            var order = await _orderRepository.GetByIdAsync(orderId);

            if (order == null)
                return new($"Bu OrderId {orderId} li buyurtma topilmadi", HttpStatusCode.NotFound);

            if (status == OrderStatus.Cancelled)
            {
                return await CancelOrder(orderId);
            }

            if (order.Status == OrderStatus.Cancelled)
            {
                return new("Bekor qilingan buyurtma statusini o'zgartirib bo'lmaydi", HttpStatusCode.BadRequest);
            }

            if (order.Status == OrderStatus.Delivered)
            {
                return new("Yetkazilgan buyurtma allaqachon yakunlangan", HttpStatusCode.BadRequest);
            }

            if (status == OrderStatus.Delivered && order.Status != OrderStatus.Shipped)
                return new("Avval buyurtma Shipped holatida bo'lishi kerak", HttpStatusCode.BadRequest);

            if (status == OrderStatus.Shipped && order.CurierProfileId == null)
                return new("Avval kuryer biriktiring", HttpStatusCode.BadRequest);

            order.Status = status;
            await _orderRepository.SaveChangesAsync();
            try
            {
                if (status == OrderStatus.Shipped)
                {
                    await _notificationservice.SendAsync(order.UserId, NotificationFactory.OnTheWay(order.Id, order.CompanyBranchId));
                }
                else if (status == OrderStatus.Delivered)
                {
                    await _notificationservice.SendAsync(order.UserId, NotificationFactory.Completed(order.Id, order.CompanyBranchId, false));
                }
            }
            catch
            {
                // Bildirishnoma yuborishdagi xatolik asosiy amalni to'xtatmaydi
            }
            return new(true);
        }
        public async Task<ResponseModel<bool>> CancelOrder(int orderId)
        {
            var order = await _orderRepository.GetAsQueryable()
            .Include(o => o.OrderItems)
            .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return new($"Order topilmadi", HttpStatusCode.NotFound);

            if (order.Status == OrderStatus.Cancelled)
                return new("Order allaqachon bekor qilingan", HttpStatusCode.BadRequest);

            if (order.Status == OrderStatus.Delivered || order.Status == OrderStatus.Shipped)
                return new($"{order.Status} holatidagi orderni bekor qilib bo'lmaydi", HttpStatusCode.BadRequest);

            foreach (var item in order.OrderItems)
            {
                var product = await _productRepository.GetByIdAsync(item.ProductId);
                if (product != null)
                    product.Quantity += item.Quantity;
            }

            order.Status = OrderStatus.Cancelled;
            await _orderRepository.SaveChangesAsync();
            await _notificationservice.SendAsync(order.UserId, NotificationFactory.CancelledForCustomer(order.Id, order.CompanyBranchId));

            var branchAdmins = await _userRepo.GetAsQueryable()
               .Where(b => b.CompanyBranchId == order.CompanyBranchId)
               .Select(u => u.Id)
                .ToListAsync();

            await _notificationservice.SendToUsersAsync(branchAdmins, NotificationFactory.CancelledByCustomer(order.Id, order.CompanyBranchId));

            if (order.CurierProfileId != null)
            {
                var curierUserId = await _curierRepository.GetAsQueryable()
                    .Where(c => c.Id == order.CurierProfileId)
                    .Select(c => c.UserId)
                    .FirstOrDefaultAsync();

                await _notificationservice.SendAsync(curierUserId,
                    NotificationFactory.CancelledForCurier(order.Id, order.CompanyBranchId));
            }

            return new(true);
        }

        public async Task<ResponseModel<bool>> AssignCurier(AssignCurierDto dto)
        {
            var order = await _orderRepository.GetByIdAsync(dto.OrderId);

            if (order == null)
                return new($"Order topilmadi", HttpStatusCode.NotFound);

            if(order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
                return new("Faqat Pending yoki Confirmed holatidagi orderga kuryer biriktiriladi", HttpStatusCode.BadRequest);

            var curier = await _curierRepository.GetAsQueryable().Include(c => c.User)
                .FirstOrDefaultAsync(c => c.Id == dto.CurierProfileId); 

            if (curier == null)
                return new($"Kuryer topilmadi", HttpStatusCode.NotFound);

            if(!curier.IsActive || !curier.IsOnline)
                return new("Faqat faol va onlayn kuryerga biriktirish mumkin", HttpStatusCode.BadRequest);
            
            order.CurierProfileId = dto.CurierProfileId;

            await _orderRepository.SaveChangesAsync();
            try
            {
                await _notificationservice.SendAsync(order.UserId, NotificationFactory.CurierAssignedForCustomer(order.Id, order.CompanyBranchId, curier.User.Name));
                await _notificationservice.SendAsync(curier.UserId, NotificationFactory.AssignedToCurier(order.Id, order.CompanyBranchId));
                await _notificationRepository.SaveChangesAsync();
            }
            catch
            {
                // Bildirishnoma yuborishdagi xatolik asosiy amalni to'xtatmaydi
            }
                return new(true);
        }

        public async Task<ResponseModel<bool>> UnassignCurier(int orderId)
        {
            var order = await _orderRepository.GetAsQueryable().FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return new("Order topilmadi", HttpStatusCode.NotFound);

            if (order.CurierProfileId == null)
                return new("Orderga kuryer biriktirilmagan", HttpStatusCode.BadRequest);

            if (order.Status is OrderStatus.Shipped or OrderStatus.Delivered or OrderStatus.Cancelled)
                return new($"{order.Status} holatidagi buyurtmadan kuryerni olib bo'lmaydi", HttpStatusCode.BadRequest);

            var curierUserId = await _curierRepository.GetAsQueryable()
                .Where(c => c.Id == order.CurierProfileId)
                .Select(c => c.UserId)
                .FirstOrDefaultAsync();

            order.CurierProfileId = null;
            await _orderRepository.SaveChangesAsync();

            try
            {
                if (curierUserId != 0)
                {
                    await _notificationservice.SendAsync(curierUserId, NotificationFactory.UnassignedFromCurier(order.Id, order.CompanyBranchId));
                }
                await _notificationRepository.SaveChangesAsync();
            }
            catch
            {
                // Bildirishnoma yuborishdagi xatolik asosiy amalni to'xtatmaydi
            }

            return new(true);
        }
        public async Task<ResponseModel<PagedResult<OrderDto>>> GetCurierOrders(int userId, PagedQuery filter)
        {
            var query =  _orderRepository.GetAsQueryable().AsNoTracking().Where(c=>c.CurierProfileId !=null && c.CurierProfile.UserId == userId);

            if(filter.Filters != null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if(!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(t => t.CreatedAt).ThenByDescending(t => t.Id);
            }

            var items = await query.Select(ToDto).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }

        public async Task<ResponseModel<bool>> CurierUpdateStatus(int userId, int orderId, OrderStatus status)
        {
            var order = await  _orderRepository.GetAsQueryable()
                .Include(o=>o.CurierProfile)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return new("Buyurtma topilmadi", HttpStatusCode.NotFound);

            if (order.CurierProfile == null || order.CurierProfile.UserId != userId)
                return new("Bu buyurtma sizga biriktirilmagan", HttpStatusCode.Forbidden);

            if (status != OrderStatus.Shipped && status != OrderStatus.Delivered)
                return new("Siz faqat Shipped yoki Delivered qo'ya olasiz", HttpStatusCode.BadRequest);

            if (status == OrderStatus.Shipped && order.Status is not (OrderStatus.Pending or OrderStatus.Confirmed))
                return new($"{order.Status} holatidan Shipped ga o'tib bo'lmaydi", HttpStatusCode.BadRequest);

            if (status == OrderStatus.Delivered && order.Status != OrderStatus.Shipped)
                return new("Avval buyurtmani olib chiqing (Shipped)", HttpStatusCode.BadRequest);

            
            return await UpdateOrderStatus(orderId, status);
        }

        public async Task<ResponseModel<bool>> RejectAssignment(int userId, int orderId)
        {
             var order = await _orderRepository.GetAsQueryable()
                .Include(o => o.CurierProfile)
                .ThenInclude(c => c!.User)
                .FirstOrDefaultAsync(o => o.Id == orderId);

            if (order == null)
                return new("Buyurtma topilmadi", HttpStatusCode.NotFound);

            // 1. Faqat o'z buyurtmasi
            if (order.CurierProfile == null || order.CurierProfile.UserId != userId)
                return new("Bu buyurtma sizga biriktirilmagan", HttpStatusCode.Forbidden);

            // 2. Olib chiqib ketgan bo'lsa rad etib bo'lmaydi
            if (order.Status is OrderStatus.Shipped or OrderStatus.Delivered or OrderStatus.Cancelled)
                return new($"{order.Status} holatidagi buyurtmani rad etib bo'lmaydi", HttpStatusCode.BadRequest);

            var curierName = order.CurierProfile.User.Name;

            order.CurierProfileId = null;
            await _orderRepository.SaveChangesAsync();

            // 3. Filial adminlariga xabar
            try
            {
                var admins = await _userRepo.GetAsQueryable()
                    .Where(u => u.Role == Role.SuperAdmin || u.CompanyBranchId == order.CompanyBranchId)
                    .Select(u => u.Id)
                    .ToListAsync();

                await _notificationservice.SendToUsersAsync(admins,
                    NotificationFactory.AssignmentRejected(order.Id, order.CompanyBranchId, curierName));
                await _notificationRepository.SaveChangesAsync();
            }
            catch
            {
                // Xabar xatosi asosiy amalni to'xtatmasin
            }

            return new(true);
        }



        public async Task<ResponseModel<DeliveryFeePreviewDto>> GetDeliveryFeePreview(int userId, double lat, double lon)
        {
            var cart = await _cartRepository.GetAsQueryable()
                .Include(c => c.CartItems).ThenInclude(i => i.Product)
                .FirstOrDefaultAsync(c => c.UserId == userId);

            if (cart == null || !cart.CartItems.Any())
                return new("Savat bo'sh", HttpStatusCode.BadRequest);

            var branchId = cart.CartItems.First().Product.CompanyBranchId;
            var branch = await _branchRepository.GetByIdAsync(branchId);

            if (branch?.Latitude == null || branch.Longitude == null)
                return new("Filial lokatsiyasi kiritilmagan", HttpStatusCode.BadRequest);

            var itemsTotal = cart.CartItems.Sum(i => i.Product.Price * i.Quantity);

            var fee = _feeService.Calculate(branch.Latitude.Value, branch.Longitude.Value, lat, lon, itemsTotal);

            return new("OK", HttpStatusCode.OK, new DeliveryFeePreviewDto
            {
                IsAvailable = fee.IsAvailable,
                Error = fee.Error,
                ItemsTotal = itemsTotal,
                DeliveryFee = fee.Fee,
                DistanceKm = fee.DistanceKm,
                GrandTotal = itemsTotal + fee.Fee
            });
        }


        private static readonly Expression<Func<Order, OrderDto>> ToDto = c => new OrderDto
        {
            Id = c.Id,
            CompanyBranchId = c.CompanyBranchId,
            UserId = c.UserId,
            Status = c.Status,
            CreatedAt = c.CreatedAt,
            TotalPrice = c.TotalPrice,
            CurierProfileId = c.CurierProfileId,
            DeliveryAddress = c.DeliveryAddress,
            DeliveryLatitude = c.DeliveryLatitude,
            DeliveryLongitude = c.DeliveryLongitude,
            DeliveryNotes = c.DeliveryNotes,
            AssignedAt = c.AssignedAt,
            PickedUpAt = c.PickedUpAt,
            DeliveredAt = c.DeliveredAt,
            DeliveryFee = c.DeliveryFee,
            DistanceKm = c.DistanceKm,
            Curier = c.CurierProfile == null ? null : new CurierShortDto
            {
                Id = c.CurierProfile.Id,
                Name = c.CurierProfile.User.Name,
                PhoneNumber = c.CurierProfile.User.PhoneNumber,
                VehicleType = c.CurierProfile.VehicleType,
                ProfilePictureUrl = c.CurierProfile.ProfilePictureUrl
            },
            Payment = c.Payment == null ? null : new PaymentDto
            {
                Id = c.Payment.Id,
                OrderId = c.Payment.OrderId,
                Amount = c.Payment.Amount,
                Status = c.Payment.Status,
                PaymentMethod = c.Payment.PaymentMethod,
                ChekUrl = c.Payment.ChekUrl,
                TransactionNote = c.Payment.TransactionNote,
                CreatedAt = c.Payment.CreatedAt,
                ConfirmedAt = c.Payment.ConfirmedAt,
                RejectionReason = c.Payment.RejectionReason,
                ConfirmedByUserId = c.Payment.ConfirmedByUserId,
                CurierProfileId = c.Payment.CurierProfileId
            },
            OrderItems = c.OrderItems.Select(o => new OrderItemDto
            {
                ProductId = o.ProductId,
                Quantity = o.Quantity,
                ProductName = o.Product.Name,
                UnitPrice = o.UnitPrice
            }).ToList()
        };
    }
}
