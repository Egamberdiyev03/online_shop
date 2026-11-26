using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Application.DTOs.CurierDto
{
     public class AssignCurierDto
    {
        [Required] public int OrderId { get; set; }
        [Required] public int CurierProfileId { get; set; }
    }
}
