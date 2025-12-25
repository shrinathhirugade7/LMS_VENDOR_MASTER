using Helper.Data;
using Helper_Master.Interfaces;
using Helper_Master.Interfaces.IProcess.IInvoiceSubmission;
using Helper_Master.Models;
using Helper_Master.Models.Process.InvoiceSubmission;
using Microsoft.EntityFrameworkCore;
using System.Data;

namespace Helper_Master.Process.InvoiceSubmission
{
    public class InvoiceService : IInvoiceService
    {
        private readonly DataDbContext _dbContext;

        public InvoiceService(DataDbContext dbContext)
        {
            _dbContext = dbContext;
        }

        //public async Task<List<InvoiceBulkUploadData>> GetBulkInvoices()
        //{
        //    return await _dbContext.TGetInvoiceFrozenData
        //        .Where(x => x.IsActive == true)
        //        .OrderByDescending(x => x.InvoiceDate)
        //        .Select(x => new InvoiceBulkUploadData
        //        {
        //            BillType = x.BillType,
        //            InvoiceNo = x.InvoiceNo,
        //            AccountNo = x.AccountNo,
        //            CustomerName = x.CustomerName,
        //            CircuitId = x.CircuitId,
        //            PONo = x.PONo,
        //            ServiceType = x.ServiceType,
        //            InvoiceDate = x.InvoiceDate,
        //            StartDate = x.StartDate,
        //            EndDate = x.EndDate,
        //            DueDate = x.DueDate,
        //            Type = x.Type,
        //            Bandwidth = x.Bandwidth,
        //            UOM = x.UOM,
        //            AnnualCharges = x.AnnualCharges,
        //            TotalRate = x.TotalRate,
        //            GST = x.GST,
        //            TotalBill = x.TotalBill,
        //            TaxAmount = x.TaxAmount,
        //            TotalInvoiceAmount = x.TotalInvoiceAmount,
        //            OneOTTGSTNumber = x.OneOTTGSTNumber,
        //            State = x.State
        //        })
        //        .ToListAsync();
        //}

        public async Task<List<InvoiceBulkUploadData>> GetInvoiceBulkDataAsync()
        {
            var invoices = new List<InvoiceBulkUploadData>();

            using (var connection = _dbContext.Database.GetDbConnection())
            {
                using (var command = connection.CreateCommand())
                {
                    command.CommandText = "P_GET_MONTHLY_FROZEN_DATA";
                    command.CommandType = CommandType.StoredProcedure;

                    if (connection.State != ConnectionState.Open)
                        await connection.OpenAsync();

                    using (var reader = await command.ExecuteReaderAsync())
                    {
                        while (await reader.ReadAsync())
                        {
                            invoices.Add(new InvoiceBulkUploadData
                            {
                                // 🔹 SP MAPPED COLUMNS
                                CircuitId = reader["CircuitId"]?.ToString(),
                                PONo = reader["PONo"]?.ToString(),
                                StartDate = reader["StartDate"] != DBNull.Value
                                                ? Convert.ToDateTime(reader["StartDate"])
                                                : (DateTime?)null,

                                EndDate = reader["EndDate"] != DBNull.Value
                                                ? Convert.ToDateTime(reader["EndDate"])
                                                : (DateTime?)null,

                                Bandwidth = reader["Bandwidth"] != DBNull.Value
                                                ? Convert.ToDecimal(reader["Bandwidth"])
                                                : (decimal?)null,

                                UOM = reader["UOM"]?.ToString(),
                                ServiceType = reader["ServiceType"]?.ToString(),

                                TotalRate = reader["TotalRate"] != DBNull.Value
                                                ? Convert.ToDecimal(reader["TotalRate"])
                                                : (decimal?)null,

                                AnnualCharges = reader["AnnualCharges"] != DBNull.Value
                                                ? Convert.ToDecimal(reader["AnnualCharges"])
                                                : (decimal?)null,

                                TotalBill = reader["TotalBill"] != DBNull.Value
                                                ? Convert.ToDecimal(reader["TotalBill"])
                                                : (decimal?)null,

                                CustomerName = reader["CustomerName"]?.ToString(),
                                State = reader["State"]?.ToString(),
                                                                
                                BillType = "TAX INVOICE",
                                //InvoiceNo = "",
                                //AccountNo = "",
                                //InvoiceDate = null,
                                //DueDate = null,
                                //Type = "",
                                //GST = null,
                                //TaxAmount = null,
                                //TotalInvoiceAmount = null,
                                OneOTTGSTNumber = "27AADCP6815A2ZO"
                            });
                        }
                    }
                }
            }

            return invoices;
        }

    }
}
