using Application.DTOs.Comment;
using Application.Extentions;
using Application.Interfaces;
using AutoMapper;
using DataAccess.Filter;
using DataAccess.Repositories;
using Domain.Entities;
using Domain.Enums;
using Microsoft.EntityFrameworkCore;
using Microsoft.VisualBasic;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services
{
    public class CommentService : ICommentService
    {
        private readonly IRepository<Comment> _commentRepository;
        private readonly IRepository<Product> _productRepository;
        private readonly IRepository<Order> _orderRepository;
        private readonly IRepository<User> _userRepository;

        private readonly IMapper _mapper;

        public CommentService(
            IRepository<Comment> commentRepository,
            IRepository<Product> productRepository,
            IRepository<Order> orderRepository,
            IRepository<User> userRepository,
            IMapper mapper)
        {
            _commentRepository = commentRepository;
            _productRepository = productRepository;
            _orderRepository = orderRepository;
            _userRepository = userRepository;
            _mapper = mapper;
        }

        public async Task<ResponseModel<CommentDto>> CreateComment (CreateCommentDto dto,int userId)
        {
            if (dto.StarRating < 1 || dto.StarRating > 5)
                return new("Baho 1 dan 5 gacha bo'lishi kerak", HttpStatusCode.BadRequest);

            var product = await  _productRepository.GetByIdAsync(dto.ProductId);

            if (product == null)
                return new($"Product mavjud emas", HttpStatusCode.BadRequest);

            var purchased = await _orderRepository.GetAsQueryable()
                        .AnyAsync(o => o.UserId == userId
                    && o.Status == OrderStatus.Delivered
                    && o.OrderItems.Any(i => i.ProductId == dto.ProductId));

            if (!purchased)
                return new("Sharh qoldirish uchun mahsulotni sotib olgan bo'lishingiz kerak", HttpStatusCode.Forbidden);

            var alreadyReviewed = await _commentRepository.GetAsQueryable()
                   .AnyAsync(c => c.UserId == userId && c.ProductId == dto.ProductId);

            if (alreadyReviewed)
                return new("Siz bu mahsulotga allaqachon sharh yozgansiz", HttpStatusCode.Conflict);

            var comment = _mapper.Map<Comment>(dto);
            comment.UserId = userId;
            comment.CreatedAt = DateTime.UtcNow;

                await  _commentRepository.AddAsync(comment);
                await  _commentRepository.SaveChangesAsync();

            return new(_mapper.Map<CommentDto>(comment));
        }
        public async Task<ResponseModel<PagedResult<CommentDto>>> GetAllComment(PagedQuery filter)
        {
            var query = _commentRepository.GetAsQueryable().AsNoTracking();

            if (filter.Filters != null && filter.Filters.Any())
            {
                query = query.ApplyFilters(filter.Filters);
            }

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
            {
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            }
            else
            {
                query = query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
            }

            var items = await query.Select(c => new CommentDto
            {
                Id = c.Id,
                ProductName=c.Product.Name,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserId = c.UserId,
                ProductId = c.ProductId,
                StarRating = c.StarRating,
                UserName = c.User.Name
            }).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }

        public async Task<ResponseModel<CommentDto>> GetCommentById (int id)
        {
            var comment = await _commentRepository.GetByIdAsync(id);
            if(comment==null)
                return  new($"comment {id} topilmadi",HttpStatusCode.NotFound);

            return new(_mapper.Map<CommentDto>(comment));  
        }

        public async Task<bool> DeleteComment (int id,int userId,bool isAdmin)
        {
            var exists = await _commentRepository.GetAsQueryable().AnyAsync(f => f.Id == id && (isAdmin || f.UserId == userId));
            if (!exists)
                return false;

            return await _commentRepository.DeleteAsync(id); 
        }

        public async Task<ResponseModel<CommentDto>> UpdateComment (UpdateCommentDto dto)
        {
            var comment =  await _commentRepository.GetByIdAsync(dto.Id);

            if (comment == null)
                return  new($"Comment {dto.Id} topilmadi",HttpStatusCode.NotFound);

            comment.Content = dto.Content;
            comment.StarRating = dto.StarRating;
            comment.UpdatedAt = DateTime.UtcNow;
            await _commentRepository.SaveChangesAsync();

            return new(_mapper.Map<CommentDto>(comment));
        }

        public async Task<ResponseModel<PagedResult<CommentDto>>> GetCommentsByProductId(int productId, PagedQuery filter)
        {
            var query =  _commentRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(c => c.ProductId == productId);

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
                query = query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
            }

            var items = await query.Select(c => new CommentDto
            {
                Id = c.Id,
                ProductName=c.Product.Name,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserId = c.UserId,
                ProductId = c.ProductId,
                StarRating = c.StarRating,
                UserName = c.User.Name
            }).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }

        public async Task<ResponseModel<PagedResult<CommentDto>>> GetCommentsByUserId(int UserId, PagedQuery filter)
        {
            var query = _commentRepository.GetAsQueryable()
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
                query = query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);
            }

            var items = await query.Select(c => new CommentDto
            {
                Id = c.Id,
                ProductName=c.Product.Name,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserId = c.UserId,
                ProductId = c.ProductId,
                StarRating = c.StarRating,
                UserName = c.User.Name
            }).ToPagedListAsync(filter.PageNumber, filter.PageSize);    

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }

        public async Task<ResponseModel<double>> GetAverageRatingByProductId(int productId)
        {
            var productRatings = _commentRepository.GetAsQueryable()
                .Where(p => p.ProductId == productId)
                .Select(c => c.StarRating);

            if (!await productRatings.AnyAsync())
                return new("Bu productga tegishli comment topilmadi",HttpStatusCode.NotFound);

            double average = await productRatings.AverageAsync(r => r);
           
            return new(average);
        }

        public async Task<ResponseModel<PagedResult<CommentDto>>> GetByBranch(int userId, bool isGlobal, int? branchId, PagedQuery filter)
        {
            int? targetBranchId = branchId;

            if (!isGlobal)
            {
                // Filial xodimi faqat o'z filialini ko'radi (so'ralgan branchId e'tiborsiz)
                targetBranchId = await _userRepository.GetAsQueryable()
                    .Where(u => u.Id == userId)
                    .Select(u => u.CompanyBranchId)
                    .FirstOrDefaultAsync();

                if (targetBranchId == null)
                    return new("Sizga filial biriktirilmagan", HttpStatusCode.Forbidden);
            }

            var query = _commentRepository.GetAsQueryable()
                .AsNoTracking()
                .Where(c => targetBranchId == null || c.Product.CompanyBranchId == targetBranchId);

            if (filter.Filters != null && filter.Filters.Any())
                query = query.ApplyFilters(filter.Filters);

            if (!string.IsNullOrWhiteSpace(filter.SortBy))
                query = query.ApplySorting(filter.SortBy, filter.IsDescending);
            else
                query = query.OrderByDescending(c => c.CreatedAt).ThenByDescending(c => c.Id);

            var items = await query.Select(c => new CommentDto
            {
                Id = c.Id,
                Content = c.Content,
                CreatedAt = c.CreatedAt,
                UserId = c.UserId,
                ProductId = c.ProductId,
                ProductName = c.Product.Name,
                StarRating = c.StarRating,
                UserName = c.User.Name
            }).ToPagedListAsync(filter.PageNumber, filter.PageSize);

            return new("Muvaffaqiyatli", HttpStatusCode.OK, items);
        }

        public async Task<ResponseModel<bool>> DeleteByStaff(int id, int staffUserId, bool isGlobal, string reason)
        {
            if (string.IsNullOrWhiteSpace(reason))
                return new("O'chirish sababini kiriting", HttpStatusCode.BadRequest);

            var comment = await _commentRepository.GetAsQueryable()
                .Include(c => c.Product)
                .FirstOrDefaultAsync(c => c.Id == id);

            if (comment == null)
                return new("Sharh topilmadi", HttpStatusCode.NotFound);

            if (!isGlobal)
            {
                var branchId = await _userRepository.GetAsQueryable()
                    .Where(u => u.Id == staffUserId)
                    .Select(u => u.CompanyBranchId)
                    .FirstOrDefaultAsync();

                if (branchId == null || comment.Product.CompanyBranchId != branchId)
                    return new("Bu sharh sizning filialingizga tegishli emas", HttpStatusCode.Forbidden);
            }

            comment.IsDeleted = true;
            comment.DeletedAt = DateTime.UtcNow;
            comment.DeletedByUserId = staffUserId;
            comment.DeleteReason = reason.Trim();

            await _commentRepository.SaveChangesAsync();
            return new(true);
        }
    }
}
