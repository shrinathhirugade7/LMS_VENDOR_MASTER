using Helper_Master.Interfaces.IMaster;
using Helper_Master.Interfaces.IMasters;
using Helper_Master.Masters;
using Helper_Master.Models.Process.InvoiceSubmission;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Helper.Data.Entities;

namespace LMS_VENDOR_MASTER.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class ChecksumController : ControllerBase
    {
        public readonly IExportFileChecksum _IChecksum;

        public ChecksumController(IExportFileChecksum IChecksum)
        {
            _IChecksum = IChecksum;
        }

        [HttpGet("GetChecksumByMonth/{month}")]
        public async Task<IActionResult> GetChecksumByMonth(string month)
        {
            try
            {
                var Checksom = await _IChecksum.GetChecksumByMonth(month);

                if (Checksom == null)
                    return NotFound();

                return Ok(Checksom);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


        [Route("AddChecksum")]
        [HttpPost]
        public async Task<ActionResult> AddChecksum(TExportFileChecksumDto checksum)
        {
            try
            {
                //if (User.Identity.IsAuthenticated)
                //{
                var resp = await _IChecksum.AddChecksum(checksum);
                return Ok(resp);
                // }
                //else return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }


    }
}
