using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.RentalDTOs
{
     public class RentalItemRequestDto
    {
        public int ProductId { get; set; }
        public int Quantity { get; set; } = 1;
    }
}
