using Helper_Master.Interfaces;
using Helper_Master.Interfaces.IPortal;
using Helper_Master.Masters;
using Helper_Master.Models;
using Helper_Master.Portal;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using static Helper.Data.Entities;

namespace LMS_VENDOR_MASTER.Controllers.Portal
{
    [Route("api/[controller]")]
    [ApiController]
    public class WorkItemController : ControllerBase
    {

        public readonly IWorkItem _IWorkItem;

        public WorkItemController(IWorkItem WorkItem)
        {
            _IWorkItem = WorkItem;
        }

        [Route("GetUserMenus")]
        [HttpPost]
        public ActionResult GetUserMenus([FromBody] Employee employee)
        {
            try
            {
                if (User.Identity.IsAuthenticated)
                {
                    var list = _IWorkItem.GetUserMenus(employee.AdId);
                    return Ok(list);
                }
                else return Unauthorized();
            }
            catch (Exception ex)
            {
                return StatusCode(HttpContext.Response.StatusCode, ex.Message);
            }
        }

        //[Route("GetPersonalqitem")]
        //[HttpPost]
        //public ActionResult GetPersonalqitem([FromBody] Employee employee)
        //{
        //    try
        //    {
        //        //if (User.Identity.IsAuthenticated)
        //        //{
        //        List<TaskWorkItem> WorkItemlist = _IWorkItem.GetPersonalqitem(employee.AdId);
        //        return Ok(WorkItemlist);
        //        // }
        //        //else return Unauthorized();
        //    }
        //    catch (Exception ex)
        //    {
        //        return StatusCode(HttpContext.Response.StatusCode, ex.Message);
        //    }
        //}

        [HttpPost]
        [Route("GetPersonalqitem")]
        public ActionResult GetPersonalqitem([FromBody] WorkItemRequest request)
        {
            try
            {
                List<TaskWorkItem> WorkItemlist = _IWorkItem.GetPersonalqitem(request.AdId,request.fromDate,request.toDate,request.invoiceNo,request.MasterUrl);

                return Ok(WorkItemlist);
            }
            catch (Exception ex)
            {
                return StatusCode(500, ex.Message);
            }
        }
    }
}
