using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Models.Process.InvoiceSubmission
{
    public class TExportFileChecksumDto
    {
        public object ExtractedData { get; set; }
        public string? VendorEmail { get; set; }
        public string? InvoiceMonth { get; set; }
        public string? FileName { get; set; }
        public string? CheckSome { get; set; }
        public string? CreatedBy { get; set; }
    }
}
