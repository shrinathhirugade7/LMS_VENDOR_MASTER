using Helper_Master.Models.Process.InvoiceSubmission;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static Helper.Data.Entities;

namespace Helper_Master.Interfaces.IMasters
{
    public interface IExportFileChecksum
    {
        public Task<TExportFileChecksum> GetChecksumByMonth(string month);
        public Task<string> AddChecksum(TExportFileChecksumDto checksum);

    }
}
