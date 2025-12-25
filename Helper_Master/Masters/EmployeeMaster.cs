using Helper.Data;
using Helper_Master.Common;
using Helper_Master.Interfaces.IMasters;
using Helper_Master.Models;
using Microsoft.EntityFrameworkCore;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper_Master.Masters
{
    public class EmployeeMaster : IEmployee
    {
        private readonly DataDbContext _datacontext;
        public EmployeeMaster(DataDbContext datacontext)
        {
            _datacontext = datacontext;
        }
        public async Task<List<DropDownItems>> GetEmployeeDropdown(string FK_CLIENT_ID)
        {
            return await _datacontext.Employees.Select(r => new DropDownItems
            {
                Id =  r.AdId,
                Label = r.EmployeeName
            }).ToListAsync();
        }

        public async Task<Employee> GetEmployeeByADID(string ADID)
        {
            Employee emp = await _datacontext.Employees.
                                    Where(r => r.AdId == ADID)
                                    .AsNoTracking()
                                    .FirstOrDefaultAsync();
            emp.EmailId = CommonFunctions.Decrypt(emp.EmailId);
            return emp;
        }

        
    }
}
