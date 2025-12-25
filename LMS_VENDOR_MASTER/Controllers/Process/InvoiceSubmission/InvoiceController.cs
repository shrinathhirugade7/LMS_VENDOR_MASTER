using Helper_Master.Interfaces;
using Helper_Master.Interfaces.IProcess.IInvoiceSubmission;
using Microsoft.AspNetCore.Mvc;

namespace LMS_VENDOR_MASTER.Controllers.Process.InvoiceSubmission
{
    [Route("api/[controller]")]
    [ApiController]
    public class InvoiceController : ControllerBase
    {
        private readonly IInvoiceService _invoiceService;

        public InvoiceController(IInvoiceService invoiceService)
        {
            _invoiceService = invoiceService;
        }

        //// GET: api/Invoice/GetBulkInvoices
        //[HttpGet("GetBulkInvoices")]
        //public async Task<IActionResult> GetBulkInvoices()
        //{
        //    try
        //    {
        //        var invoices = await _invoiceService.GetBulkInvoices();

        //        return Ok(invoices);
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(StatusCodes.Status500InternalServerError, ex.Message);
        //    }
        //}

        [HttpGet("GetInvoices")]
        public async Task<IActionResult> GetInvoices()
        {
            try
            {
                var data = await _invoiceService.GetInvoiceBulkDataAsync();

                return Ok(data);
                //return Ok(new
                //{
                //    success = true,
                //    data
                //});
            }
            catch (Exception ex)
            {
                return Ok(BadRequest(ex.Message));
                //return Ok(new
                //{
                //    success = false,
                //    message = ex.Message
                //});
            }
        }
    }
}
