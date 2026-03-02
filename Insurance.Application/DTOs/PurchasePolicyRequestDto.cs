using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance.Application.DTOs
{
    public class PurchasePolicyRequestDto
    {
        public Guid UserId { get; set; }
        public string ProductType { get; set; }
        public decimal Amount { get; set; }
    }
}
