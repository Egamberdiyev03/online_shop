using Application.DTOs.CurierDto;
using Application.DTOs.OrderItem;
using Application.DTOs.Payment;
using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.Order
{
    public class OrderDto
    {
        public int Id { get; set; }
        public int UserId { get; set; }
        public int CompanyBranchId { get; set; }
        public DateTime CreatedAt { get; set; }
        public decimal TotalPrice { get; set; }
        public OrderStatus Status { get; set; }

        public string? DeliveryAddress { get; set; }
        public double? DeliveryLatitude { get; set; }
        public double? DeliveryLongitude { get; set; }
        public string? DeliveryNotes { get; set; }
        public DateTime? AssignedAt { get; set; }
        public DateTime? PickedUpAt { get; set; }
        public DateTime? DeliveredAt { get; set; }
        public decimal GrandTotal => TotalPrice + DeliveryFee;

        public int? CurierProfileId { get; set; }
        public CurierShortDto? Curier { get; set; }
        public List<OrderItemDto> OrderItems { get; set; }
        public PaymentDto? Payment { get; set; }
        public double DistanceKm { get; set; }
        public decimal DeliveryFee { get; set; }


    }
}
