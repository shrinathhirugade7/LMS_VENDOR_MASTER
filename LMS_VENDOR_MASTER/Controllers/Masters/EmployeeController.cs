using Helper_Master.Interfaces.IMasters;
using Helper_Master.Masters;
using Helper_Master.Models;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace LMS_VENDOR_MASTER.Controllers.Masters
{
    [Route("api/[controller]")]
    [ApiController]
    public class EmployeeController : ControllerBase
    {

        public readonly IEmployee _IEmployee;

        public EmployeeController(IEmployee Employee)
        {
            _IEmployee = Employee;
        }

       
        [Route("getEmpInfo")]
        [HttpPost]
        public async Task<ActionResult> getEmpInfo(EmployeeData employee)
        {
            try
            {
                var list = await _IEmployee.GetEmployeeDropdown(employee.FK_CLIENT_ID);
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
        }



        [Route("GetEmployeeByADID")]
        [HttpPost]
        public async Task<ActionResult> GetEmployeeByADID(Employee employee)
        {

            try
            {
               // if (User.Identity.IsAuthenticated)
               // {
                    var list = await _IEmployee.GetEmployeeByADID(employee.AdId);

                    return Ok(list);
               // }
               // else return Unauthorized();
            }
            catch (Exception ex)
            {
                return BadRequest(ex.Message);
            }
           
        }


    }
}
