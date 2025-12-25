using Helper_Master.Masters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper_Master.Interfaces.IPortal
{
    public interface IWorkItem
    {
        public List<MAccess> GetUserMenus(string? ADID);
        public List<TaskWorkItem> GetPersonalqitem(string? adid, DateTime? fromDate, DateTime? toDate, string? invoiceNo, string? MasterUrl);
    }
}
