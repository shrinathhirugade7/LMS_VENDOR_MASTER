using Helper_Master.Interfaces.IMaster;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Helper.Data.Entities;

namespace LMS_VENDOR_MASTER.Controllers.Masters
{
    [Authorize]
    [Route("api/[controller]")]
    [ApiController]
    public class VendorController : ControllerBase
    {
        public readonly IVendor _IVendor;

        public VendorController(IVendor Vendor)
        {
            _IVendor = Vendor;
        }

        //[Authorize]
        [Route("GetAllVendors")]
        [HttpGet]
        public async Task<ActionResult> GetAllVendors()
        {
            try
            {
                //if (User.Identity.IsAuthenticated)
                //{
                var list = await _IVendor.GetAllVendors();
                return Ok(list);
                // }
                //else return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        [HttpGet("{id:int}")]
        public async Task<IActionResult> GetVendorById(int id)
        {
            try
            {
                var vendor = await _IVendor.GetVendorById(id);

                if (vendor == null)
                    return NotFound();

                return Ok(vendor);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[Authorize]
        [Route("AddVendor")]
        [HttpPost]
        public async Task<ActionResult> AddVendor(MVendor vendor)
        {
            try
            {
                //if (User.Identity.IsAuthenticated)
                //{
                var resp = await _IVendor.AddVendor(vendor);
                return Ok(resp);
                // }
                //else return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[Authorize]
        [Route("UpdateVendor")]
        [HttpPut]
        public async Task<ActionResult> UpdateVendor(MVendor vendor)
        {
            try
            {
                //if (User.Identity.IsAuthenticated)
                //{
                var resp = await _IVendor.UpdateVendor(vendor);
                return Ok(resp);
                // }
                //else return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }

        //[Authorize]
        [Route("DeleteVendor/{PkVendorId:int}")]
        [HttpDelete]
        public async Task<ActionResult> DeleteVendor(int PkVendorId)
        {
            try
            {
                //if (User.Identity.IsAuthenticated)
                //{
                var resp = await _IVendor.DeleteVendor(PkVendorId);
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
