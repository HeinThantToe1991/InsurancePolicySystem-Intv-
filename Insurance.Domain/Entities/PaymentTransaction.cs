using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Insurance.Domain.Entities
{
    public class PaymentTransaction
    {
        public Guid Id { get; set; }
        public Guid UserId { get; set; }
        public string InvoiceNo { get; set; }
        public decimal Amount { get; set; }
        public string Status { get; set; }
        public DateTime CreatedOn { get; set; }
    }
}
