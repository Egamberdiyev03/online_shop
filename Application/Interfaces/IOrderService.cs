using Application.DTOs.CurierDto;
using Application.DTOs.DeliveryDto;
using Application.DTOs.Order;
using Application.Extentions;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Interfaces
{
    public interface IOrderService 
    {
        Task<ResponseModel<bool>> CreateOrder(int UserId,CreateOrderDto? dto=null);
        Task<ResponseModel<PagedResult<OrderDto>>> GetAllOrder(PagedQuery filter);
        Task<ResponseModel<OrderDto>> GetOrderById(int id);

        Task<ResponseModel<PagedResult<OrderDto>>> GetByOrderUserId(int userId, PagedQuery filter);
        Task<ResponseModel<PagedResult<OrderDto>>> GetOrdersByBranchId(int branchId, PagedQuery filter);
        Task<ResponseModel<PagedResult<OrderDto>>> GetOrdersByDateRange(DateTime from, DateTime to,PagedQuery filter);
        Task<ResponseModel<bool>> UpdateOrderStatus(int orderId, OrderStatus status);
        Task<ResponseModel<bool>> CancelOrder(int orderId);

        Task<ResponseModel<bool>> AssignCurier(AssignCurierDto dto);
        Task<ResponseModel<bool>> UnassignCurier(int orderId);
        Task<ResponseModel<PagedResult<OrderDto>>> GetCurierOrders(int userId, PagedQuery filter);
        Task<ResponseModel<bool>> CurierUpdateStatus(int userId, int orderId, OrderStatus status);
        Task<ResponseModel<bool>> RejectAssignment(int userId, int orderId);

        Task<ResponseModel<DeliveryFeePreviewDto>> GetDeliveryFeePreview(int userId, double lat, double lon);
    }
}
