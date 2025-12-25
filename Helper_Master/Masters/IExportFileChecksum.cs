using Helper.Data;
using Helper_Master.Common;
using Helper_Master.Interfaces.IMasters;
using Helper_Master.Models.Process.InvoiceSubmission;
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
    public class ExportFileChecksum : IExportFileChecksum
    {
        private readonly DataDbContext _datacontext;
        public ExportFileChecksum(DataDbContext datacontext)
        {
            _datacontext = datacontext;
        }



        public async Task<string> AddChecksum(TExportFileChecksumDto checksumDto)
        {

            string checkSum = ChecksumHelper.GetChecksumFromDataObject(checksumDto.ExtractedData);
            TExportFileChecksum checkRow = new TExportFileChecksum();

            checkRow.InvoiceMonth = checksumDto.InvoiceMonth;
            checkRow.FileName = checksumDto.FileName;
            checkRow.CheckSome = checkSum;
            checkRow.VendorEmail = checksumDto.VendorEmail;
            checkRow.CreationDate = DateTime.Now;
            checkRow.CreatedBy = checksumDto.VendorEmail;
            checkRow.IsActive = true;

            await _datacontext.ExportFileChecksum.AddAsync(checkRow);
            await _datacontext.SaveChangesAsync();
            return Messages.ChecksumAdded;
        }

        public async Task<TExportFileChecksum?> GetChecksumByMonth(string month)
        {
            var checkSum = await _datacontext.ExportFileChecksum
                   .AsNoTracking()
                   .FirstOrDefaultAsync(r => r.IsActive == true && r.InvoiceMonth == month);
            
            return checkSum;
        }

       
    }
}
