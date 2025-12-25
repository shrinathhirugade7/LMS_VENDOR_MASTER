using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper_Master.Interfaces.IMaster
{
    public interface IVendor
    {
        public Task<List<MVendor>> GetAllVendors();
        public Task<MVendor> GetVendorById(int id);
        public Task<string> AddVendor(MVendor vendor);
        public Task<string> UpdateVendor(MVendor vendor);
        public Task<string> DeleteVendor(int PkVendorId);
    }
}
