using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Models.Process.InvoiceSubmission
{
    public class InvoiceBulkUploadData
    {
        public int PK_Id { get; set; }
        public string? BillType { get; set; }
        public string? InvoiceNo { get; set; }
        public string? AccountNo { get; set; }
        public string? CustomerName { get; set; }
        public string? CircuitId { get; set; }
        public string? PONo { get; set; }
        public string? ServiceType { get; set; }
        public DateTime? InvoiceDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? DueDate { get; set; }
        public string? Type { get; set; }
        public decimal? Bandwidth { get; set; }
        public string? UOM { get; set; }
        public decimal? AnnualCharges { get; set; }
        public decimal? TotalRate { get; set; }
        public decimal? GST { get; set; }
        public decimal? TotalBill { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalInvoiceAmount { get; set; }
        public string? OneOTTGSTNumber { get; set; }
        public string? State { get; set; }
    }

    public class InvoiceBulkTempDto
    {
        public string? BillType { get; set; }
        public string? InvoiceNo { get; set; }
        public string? AccountNo { get; set; }
        public string? CustomerName { get; set; }
        public string? CircuitId { get; set; }
        public string? PONo { get; set; }
        public string? ServiceType { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? DueDate { get; set; }

        public string? Type { get; set; }
        public decimal? Bandwidth { get; set; }
        public string? UOM { get; set; }

        public decimal? AnnualCharges { get; set; }
        public decimal? TotalRate { get; set; }
        public decimal? GstPercent { get; set; }
        public decimal? TotalBill { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalInvoiceAmount { get; set; }

        public string? OneOTTGstNo { get; set; }
        public string? State { get; set; }
    }


    public class InvoiceBulkTempView
    {
        public int TempId { get; set; }
        public string BillType { get; set; }
        public string InvoiceNo { get; set; }
        public string AccountNo { get; set; }
        public string CustomerName { get; set; }
        public string CircuitId { get; set; }
        public string PONo { get; set; }
        public string ServiceType { get; set; }

        public DateTime? InvoiceDate { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }
        public DateTime? DueDate { get; set; }

        public string Type { get; set; }
        public decimal? Bandwidth { get; set; }
        public string UOM { get; set; }

        public decimal? AnnualCharges { get; set; }
        public decimal? TotalRate { get; set; }
        public decimal? GstPercent { get; set; }
        public decimal? TotalBill { get; set; }
        public decimal? TaxAmount { get; set; }
        public decimal? TotalInvoiceAmount { get; set; }

        public string OneOTTGstNo { get; set; }
        public string State { get; set; }

        public bool IsValid { get; set; }
        public string ErrorMessage { get; set; }
    }

}
