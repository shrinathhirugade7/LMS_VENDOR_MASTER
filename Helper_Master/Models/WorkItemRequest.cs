using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Models
{
    public class WorkItemRequest
    {
        public string? AdId { get; set; }
        public DateTime? fromDate { get; set; }
        public DateTime? toDate { get; set; }
        public string? invoiceNo { get; set; }
        public string? MasterUrl { get; set; }
    }
}
