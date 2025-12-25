using Helper_Master.Masters;
using Helper_Master.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper_Master.Interfaces.IMasters
{
    public interface IEmployee
    {
        public Task<List<DropDownItems>> GetEmployeeDropdown(string FK_CLIENT_ID);
        public Task<Employee> GetEmployeeByADID(string ADID);
    }
}
