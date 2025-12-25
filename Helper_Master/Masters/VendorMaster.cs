using Helper.Data;
using Helper_Master.Common;
using Helper_Master.Interfaces.IMaster;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper_Master.Masters
{
    public class VendorMaster : IVendor
    {
        private readonly DataDbContext _datacontext;
        private readonly CryptoHelper _cryptoHelper;
        private readonly IConfiguration _configuration;
        public VendorMaster(DataDbContext datacontext, IConfiguration configuration)
        {
            _datacontext = datacontext;
            _configuration = configuration;
            _cryptoHelper = new CryptoHelper(_configuration);
        }

        public async Task<string> AddVendor(MVendor vendor)
        {
           // try
           // {
                if (vendor == null || string.IsNullOrEmpty(vendor.VendorEmail) || string.IsNullOrEmpty(vendor.VendorName) || string.IsNullOrEmpty(vendor.Password))
                {
                    return Messages.MandatoryFields;
                }

                var decrypted = _cryptoHelper.EncryptMultiple(
                        new Dictionary<string, string>
                        {
                            { "VendorEmail", vendor.VendorEmail ?? "" },
                            { "Password", vendor.Password ?? "" }
                        });

                vendor.VendorEmail = decrypted["VendorEmail"];
                vendor.Password = decrypted["Password"];

                vendor.IsActive = true;
                vendor.CreatedDate = DateTime.Now;
                vendor.Status = Messages.StatusActive;


                await _datacontext.MVendors.AddAsync(vendor);
                await _datacontext.SaveChangesAsync();
                return Messages.VendorAdded;
           // }
           // catch
           // {
           //     return Messages.OperationFailed;
           // }
        }

        public async Task<List<MVendor>> GetAllVendors()
        {
            //var vendors = await _datacontext.MVendors
            //        .AsNoTracking()
            //        .Where(v => v.IsActive == true)
            //        .ToListAsync();

            //vendors.AsParallel().ForAll(v =>
            //{
            //    v.Password = _cryptoHelper.DecryptSingle(v.Password);
            //    v.VendorEmail = _cryptoHelper.DecryptSingle(v.VendorEmail);
            //});


            return (await _datacontext.MVendors
                    .AsNoTracking()
                    .Where(v => v.IsActive == true)
                    .ToListAsync())
                    .Select(v => new MVendor
                    {
                        PkVendorId = v.PkVendorId,
                        VendorCode = v.VendorCode,
                        VendorName = v.VendorName,
                        VendorAddress = v.VendorAddress,
                        GstNumber = v.GstNumber,
                        MobileNumber = v.MobileNumber,
                        BillingType = v.BillingType,
                        CreatedDate = v.CreatedDate,
                        UpdatedDate = v.UpdatedDate,
                        CreatedBy = v.CreatedBy,
                        IsActive = v.IsActive,
                        Status = v.Status,

                        // 🔐 decrypted fields
                        VendorEmail = _cryptoHelper.DecryptSingle(v.VendorEmail),
                        Password = _cryptoHelper.DecryptSingle(v.Password)
                    })
                    .ToList();

            //return vendors;

        }

        public async Task<MVendor?> GetVendorById(int id)
        {
            var vendor = await _datacontext.MVendors
                   .AsNoTracking()
                   .FirstOrDefaultAsync(v => v.IsActive == true && v.PkVendorId == id);
            if (vendor != null)
            {
                vendor.VendorEmail = _cryptoHelper.DecryptSingle(vendor.VendorEmail);
                vendor.Password = _cryptoHelper.DecryptSingle(vendor.Password);
            }
            return vendor;
        }

        public async Task<string> UpdateVendor(MVendor vendor)
        {

            if (vendor == null || string.IsNullOrEmpty(vendor.VendorEmail) || string.IsNullOrEmpty(vendor.VendorName) || string.IsNullOrEmpty(vendor.Password))
            {
                return Messages.MandatoryFields;
            }

            var existingVendor = await _datacontext.MVendors
                .FirstOrDefaultAsync(x => x.PkVendorId == vendor.PkVendorId);

            if (existingVendor == null)
            {
                return Messages.RecordNotFound;
            }

            existingVendor.VendorCode = vendor.VendorCode;
            existingVendor.VendorName = vendor.VendorName;
            existingVendor.Password = _cryptoHelper.EncryptSingle(vendor.Password);
            existingVendor.VendorAddress = vendor.VendorAddress;
            existingVendor.VendorEmail = _cryptoHelper.EncryptSingle(vendor.VendorEmail);
            existingVendor.GstNumber = vendor.GstNumber;
            existingVendor.MobileNumber = vendor.MobileNumber;
            existingVendor.BillingType = vendor.BillingType;
            existingVendor.UpdatedDate = DateTime.Now;
            //existingVendor.CreatedBy = vendor.CreatedBy;
            //existingVendor.IsActive = vendor.IsActive;
            //existingVendor.Status = vendor.Status;

            await _datacontext.SaveChangesAsync();

            return Messages.VendorUpdated;


        }

        public async Task<string> DeleteVendor(int PkVendorId)
        {
           // try
          //  {
                var existingVendor = await _datacontext.MVendors
                    .FirstOrDefaultAsync(x => x.PkVendorId == PkVendorId);

                if (existingVendor == null)
                {
                    return Messages.RecordNotFound;
                }

                existingVendor.IsActive = false;
                existingVendor.Status = "InActive";
                existingVendor.UpdatedDate = DateTime.Now;

                await _datacontext.SaveChangesAsync();

                return Messages.VendorDeleted;
          //  }
          //  catch
          //  {
          //      return Messages.OperationFailed;
          //  }
        }


    }
}
