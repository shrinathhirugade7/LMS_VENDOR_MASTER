using Helper_Master.Models.Process.InvoiceSubmission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Interfaces.IProcess.IInvoiceSubmission
{
    public interface IInvoiceService
    {
       // Task<List<InvoiceBulkUploadData>> GetBulkInvoices();
        Task<List<InvoiceBulkUploadData>> GetInvoiceBulkDataAsync();
        Task SaveAndValidateTempAsync(List<InvoiceBulkTempDto> list, string sessionId);
        Task<List<InvoiceBulkTempView>> GetInvoiceTempAsync(string sessionId);
    }
}
