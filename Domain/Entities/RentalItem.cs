using Domain.Enums;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Entities
{
    public class RentalItem
    {
        public int Id { get; set; }
        public int RentalOrderId { get; set; }
        public int ProductId { get; set; }
        public int Quantity { get; set; }

        // Buyurtma paytidagi narxlar (snapshot): keyin narx o'zgarsa ham eski buyurtma buzilmaydi
        public decimal UnitPrice { get; set; }
        public RentalPriceUnit Unit { get; set; }
        public int Periods { get; set; }            // nechta birlik (masalan 3 kun)
        public decimal DepositPerUnit { get; set; }
        public decimal Subtotal { get; set; }       // UnitPrice * Periods * Quantity

        public RentalOrder RentalOrder { get; set; }
        public Product Product { get; set; }
    }
}
