using Helper.Data;
using Helper_Master.Interfaces;
using Helper_Master.Interfaces.IProcess.IInvoiceSubmission;
using Helper_Master.Models;
using Helper_Master.Models.Process.InvoiceSubmission;
using Microsoft.EntityFrameworkCore;
using System.Data;
using Dapper;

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

        //public async Task SaveAndValidateTempAsync(List<InvoiceBulkTempDto> list, string sessionId)
        //{
        //    using var connection = _dbContext.Database.GetDbConnection();
        //    await connection.OpenAsync();

        //    using var transaction = connection.BeginTransaction();

        //    try
        //    {
        //        //Cleanup old session data
        //        await connection.ExecuteAsync(
        //            "DELETE FROM T_INVOICE_BULK_TEMP WHERE SESSION_ID=@sessionId",
        //            new { sessionId }, transaction);

        //        //Insert data
        //        foreach (var x in list)
        //        {
        //            await connection.ExecuteAsync(@"
        //                INSERT INTO T_INVOICE_BULK_TEMP
        //                (SESSION_ID,BILL_TYPE,INVOICE_NO,ACCOUNT_NO,CUSTOMER_NAME,
        //                 CIRCUIT_ID,PO_NO,SERVICE_TYPE,INVOICE_DATE,START_DATE,
        //                 END_DATE,DUE_DATE,TYPE,BANDWIDTH,UOM,
        //                 ANNUAL_CHARGES,TOTAL_RATE,GST_PERCENT,TOTAL_BILL,
        //                 TAX_AMOUNT,TOTAL_INVOICE_AMOUNT,ONEOTT_GST_NO,STATE)
        //                VALUES
        //                (@sessionId,@BillType,@InvoiceNo,@AccountNo,@CustomerName,
        //                 @CircuitId,@PONo,@ServiceType,@InvoiceDate,@StartDate,
        //                 @EndDate,@DueDate,@Type,@Bandwidth,@UOM,
        //                 @AnnualCharges,@TotalRate,@GstPercent,@TotalBill,
        //                 @TaxAmount,@TotalInvoiceAmount,@OneOTTGstNo,@State)",
        //                new
        //                {
        //                    sessionId,
        //                    x.BillType,
        //                    x.InvoiceNo,
        //                    x.AccountNo,
        //                    x.CustomerName,
        //                    x.CircuitId,
        //                    x.PONo,
        //                    x.ServiceType,
        //                    x.InvoiceDate,
        //                    x.StartDate,
        //                    x.EndDate,
        //                    x.DueDate,
        //                    x.Type,
        //                    x.Bandwidth,
        //                    x.UOM,
        //                    x.AnnualCharges,
        //                    x.TotalRate,
        //                    x.GstPercent,
        //                    x.TotalBill,
        //                    x.TaxAmount,
        //                    x.TotalInvoiceAmount,
        //                    x.OneOTTGstNo,
        //                    x.State
        //                },
        //                transaction);
        //        }

        //        // Validation SP
        //        await connection.ExecuteAsync(
        //            "P_VALIDATE_INVOICE_TEMP",
        //            new { SESSION_ID = sessionId },
        //            transaction,
        //            commandType: CommandType.StoredProcedure);

        //        transaction.Commit();
        //    }
        //    catch
        //    {
        //        transaction.Rollback();
        //        throw;
        //    }
        //}

        public async Task SaveAndValidateTempAsync(List<InvoiceBulkTempDto> list, string sessionId)
        {
            using var connection = _dbContext.Database.GetDbConnection();
            await connection.OpenAsync();

            var table = new DataTable();
            table.Columns.Add("BILL_TYPE");
            table.Columns.Add("INVOICE_NO");
            table.Columns.Add("ACCOUNT_NO");
            table.Columns.Add("CUSTOMER_NAME");
            table.Columns.Add("CIRCUIT_ID");
            table.Columns.Add("PO_NO");
            table.Columns.Add("SERVICE_TYPE");
            table.Columns.Add("INVOICE_DATE", typeof(DateTime));
            table.Columns.Add("START_DATE", typeof(DateTime));
            table.Columns.Add("END_DATE", typeof(DateTime));
            table.Columns.Add("DUE_DATE", typeof(DateTime));
            table.Columns.Add("TYPE");
            table.Columns.Add("BANDWIDTH");
            table.Columns.Add("UOM");
            table.Columns.Add("ANNUAL_CHARGES", typeof(decimal));
            table.Columns.Add("TOTAL_RATE", typeof(decimal));
            table.Columns.Add("GST_PERCENT", typeof(decimal));
            table.Columns.Add("TOTAL_BILL", typeof(decimal));
            table.Columns.Add("TAX_AMOUNT", typeof(decimal));
            table.Columns.Add("TOTAL_INVOICE_AMOUNT", typeof(decimal));
            table.Columns.Add("ONEOTT_GST_NO");
            table.Columns.Add("STATE");

            foreach (var x in list)
            {
                table.Rows.Add(
                    x.BillType, x.InvoiceNo, x.AccountNo, x.CustomerName,
                    x.CircuitId, x.PONo, x.ServiceType, x.InvoiceDate,
                    x.StartDate, x.EndDate, x.DueDate, x.Type,
                    x.Bandwidth, x.UOM, x.AnnualCharges, x.TotalRate,
                    x.GstPercent, x.TotalBill, x.TaxAmount,
                    x.TotalInvoiceAmount, x.OneOTTGstNo, x.State
                );
            }

            var param = new DynamicParameters();
            param.Add("@SESSION_ID", sessionId);
            param.Add("@DATA", table.AsTableValuedParameter("dbo.INVOICE_BULK_TEMP_TYPE"));

            await connection.ExecuteAsync(
                "P_SAVE_VALIDATE_INVOICE_TEMP",
                param,
                commandType: CommandType.StoredProcedure);
        }


        public async Task<List<InvoiceBulkTempView>> GetInvoiceTempAsync(string sessionId)
        {
            using var connection = _dbContext.Database.GetDbConnection();

            var result = await connection.QueryAsync<InvoiceBulkTempView>(@"
            SELECT 
            TEMP_ID,
            BILL_TYPE,
            INVOICE_NO,
            ACCOUNT_NO,
            CUSTOMER_NAME,
            CIRCUIT_ID,
            PO_NO,
            SERVICE_TYPE,
            INVOICE_DATE,
            START_DATE,
            END_DATE,
            DUE_DATE,
            TYPE,
            BANDWIDTH,
            UOM,
            ANNUAL_CHARGES,
            TOTAL_RATE,
            GST_PERCENT,
            TOTAL_BILL,
            TAX_AMOUNT,
            TOTAL_INVOICE_AMOUNT,
            ONEOTT_GST_NO,
            STATE,
            IS_VALID,
            ERROR_MESSAGE
            FROM T_INVOICE_BULK_TEMP
            WHERE SESSION_ID = @sessionId
            ORDER BY TEMP_ID",
                    new { sessionId });

            return result.ToList();
        }

    }
}
