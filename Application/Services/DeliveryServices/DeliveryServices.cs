using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.Services.DeliveryServices
{
    using Microsoft.Extensions.Options;

    namespace Application.Services
    {
        // ---------- Sozlamalar (appsettings.json dan o'qiladi) ----------
        public class DeliveryZone
        {
            public double UpToKm { get; set; }   // shu radiusgacha
            public decimal Price { get; set; }   // narx (so'm)
        }

        public class DeliveryFeeOptions
        {
            // Radius bo'yicha doiralar. Tartibi muhim emas, kod o'zi saralaydi.
            public List<DeliveryZone> Zones { get; set; } = new()
        {
            new() { UpToKm = 5,  Price = 15000 },
            new() { UpToKm = 10, Price = 20000 },
            new() { UpToKm = 15, Price = 25000 },
            new() { UpToKm = 20, Price = 30000 },
        };

            public decimal FreeDeliveryFrom { get; set; } = 0;   // shu summadan yuqori buyurtma bepul (0 = o'chirilgan)
            public decimal PeakMultiplier { get; set; } = 1;     // 1 = o'chirilgan; masalan 1.3 = +30%
            public int PeakStartHour { get; set; } = 12;         // tushlik 12:00-14:00
            public int PeakEndHour { get; set; } = 14;
            public decimal RoundTo { get; set; } = 500;
        }

        public record DeliveryFeeResult(bool IsAvailable, decimal Fee, double DistanceKm, string? Error = null);

        public interface IDeliveryFeeService
        {
            DeliveryFeeResult Calculate(double fromLat, double fromLon, double toLat, double toLon,
                                        decimal orderTotal, DateTime? utcNow = null);
        }

        public class DeliveryFeeService : IDeliveryFeeService
        {
            private readonly DeliveryFeeOptions _o;
            public DeliveryFeeService(IOptions<DeliveryFeeOptions> options) => _o = options.Value;

            public DeliveryFeeResult Calculate(double fromLat, double fromLon, double toLat, double toLon,
                                               decimal orderTotal, DateTime? utcNow = null)
            {
                var km = Math.Round(Haversine(fromLat, fromLon, toLat, toLon), 2);

                var zones = _o.Zones.OrderBy(z => z.UpToKm).ToList();
                var zone = zones.FirstOrDefault(z => km <= z.UpToKm);

                if (zone == null)
                    return new(false, 0, km, $"Yetkazish faqat {zones.Last().UpToKm} km radius ichida mumkin");

                if (_o.FreeDeliveryFrom > 0 && orderTotal >= _o.FreeDeliveryFrom)
                    return new(true, 0, km);

                var fee = zone.Price;

                if (_o.PeakMultiplier != 1 && IsPeak(utcNow ?? DateTime.UtcNow))
                    fee *= _o.PeakMultiplier;

                fee = Math.Round(fee / _o.RoundTo, MidpointRounding.AwayFromZero) * _o.RoundTo;
                return new(true, fee, km);
            }

            private bool IsPeak(DateTime utc)
            {
                var tz = TimeZoneInfo.FindSystemTimeZoneById("Asia/Tashkent");
                var h = TimeZoneInfo.ConvertTimeFromUtc(utc, tz).Hour;
                return h >= _o.PeakStartHour && h < _o.PeakEndHour;
            }

            private static double Haversine(double lat1, double lon1, double lat2, double lon2)
            {
                const double R = 6371; // km
                double dLat = ToRad(lat2 - lat1), dLon = ToRad(lon2 - lon1);
                double a = Math.Sin(dLat / 2) * Math.Sin(dLat / 2) +
                           Math.Cos(ToRad(lat1)) * Math.Cos(ToRad(lat2)) *
                           Math.Sin(dLon / 2) * Math.Sin(dLon / 2);
                return R * 2 * Math.Atan2(Math.Sqrt(a), Math.Sqrt(1 - a));
            }
            private static double ToRad(double deg) => deg * Math.PI / 180;
        }
    }

    /* =====================================================================
       Program.cs:
         builder.Services.Configure<DeliveryFeeOptions>(builder.Configuration.GetSection("DeliveryFee"));
         builder.Services.AddScoped<IDeliveryFeeService, DeliveryFeeService>();

       appsettings.json:
         "DeliveryFee": {
           "Zones": [
             { "UpToKm": 5,  "Price": 15000 },
             { "UpToKm": 10, "Price": 20000 },
             { "UpToKm": 15, "Price": 25000 },
             { "UpToKm": 20, "Price": 30000 }
           ],
           "FreeDeliveryFrom": 0,
           "PeakMultiplier": 1
         }

       Order entity ga: public decimal DeliveryFee { get; set; }  public double DistanceKm { get; set; }
       (OrderDto va ToDto ga ham qo'shing, keyin migration)

       OrderService.CreateOrder, stock tekshiruvidan keyin, try dan oldin:

         decimal deliveryFee = 0; double distanceKm = 0;
         if (dto?.DeliveryLatitude != null && dto.DeliveryLongitude != null)
         {
             var branch = await _branchRepository.GetByIdAsync(orderBranchId);
             var fee = _feeService.Calculate(branch.Latitude, branch.Longitude,
                 dto.DeliveryLatitude.Value, dto.DeliveryLongitude.Value,
                 items.Sum(i => i.Product.Price * i.Quantity));
             if (!fee.IsAvailable) return new(fee.Error!, HttpStatusCode.BadRequest);
             deliveryFee = fee.Fee; distanceKm = fee.DistanceKm;
         }

       new Order { ... } ichiga:
         DeliveryFee = deliveryFee, DistanceKm = distanceKm, TotalPrice = totalPrice + deliveryFee,
       ===================================================================== */
}
