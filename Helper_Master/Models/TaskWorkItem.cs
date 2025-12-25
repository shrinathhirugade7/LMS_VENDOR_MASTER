using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace Helper_Master.Masters
{
    public class TaskWorkItem
    {
        [JsonPropertyName("PkId")]
        public int PkId { get; set; }
        [JsonPropertyName("requestNo")]
        public string? HEADER_INFO { get; set; }
        [JsonPropertyName("employeeName")]
        public string? EMP_NAME { get; set; }

        [JsonPropertyName("processId")]
        public int PK_PROCESSID { get; set; }
        [JsonPropertyName("performerName")]
        public string? PERFORMER_NAME { get; set; }
        [JsonPropertyName("processName")]
        public string? PROCESS_NAME { get; set; }
        [JsonPropertyName("pk_transId")]
        public int PK_TRANSID { get; set; }
        [JsonPropertyName("instanceId")]
        public int INSTANCE_ID { get; set; }
        public int FK_STEPID { get; set; }
        [JsonPropertyName("step_Name")]
        public string? STEP_NAME { get; set; }

        [JsonPropertyName("assignDate")]
        public DateTime? ASSIGN_DATE { get; set; }
        //[JsonPropertyName("targetDate")]
        //public DateTime TARGET_DATE { get; set; }
        //[JsonPropertyName("isEscalated")]
        // public string? IS_ESCALATED { get; set; }
        //[JsonPropertyName("acknowledgeBy")]
        //public string? ACKNOWLEDGEDBY { get; set; }
        [JsonPropertyName("page")]
        public string? RELATED_PAGE { get; set; }
        //[JsonPropertyName("IsAssigned")]
        //public string? ISASSIGNEND { get; set; }
        [JsonPropertyName("dataslotValue")]
        public string? DATASLOT_VALUE { get; set; }
        //[JsonPropertyName("pkDataslotId")]
        // public int PK_DATASLOTID { get; set; }
        [JsonPropertyName("initiatorId")]
        public string? INITIATOR_EMPID { get; set; }
        [JsonPropertyName("action")]
        public string? ACTION { get; set; }
        [JsonPropertyName("initiatorEmail")]
        public string? EMAILID { get; set; }

        [JsonPropertyName("invoiceNo")]
        public string? INVOICE_NO { get; set; }

        [JsonPropertyName("invoiceDate")]
        public DateTime? INVOICE_DATE { get; set; }

        [JsonPropertyName("poamount")]
        public decimal? PO_AMOUNT { get; set; }

        [JsonPropertyName("basicamount")]
        public decimal? BASIC_AMOUNT { get; set; }

        [JsonPropertyName("cgstamount")]
        public decimal? CGST_AMOUNT { get; set; }

        [JsonPropertyName("sgstamount")]
        public decimal? SGST_AMOUNT { get; set; }

        [JsonPropertyName("igstamount")]
        public decimal? IGST_AMOUNT { get; set; }

        [JsonPropertyName("fkvendorid")]
        public int? FK_VENDOR_ID { get; set; }

        [JsonPropertyName("vendorName")]
        public string? VENDOR_NAME { get; set; }


    }
}
