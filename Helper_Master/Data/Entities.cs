using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper.Data
{
    public class Entities
    {
        [Table("M_EMPLOYEE")]
        public class Employee
        {
            [Key]
            [Column("PK_EMP_ID")]
            public int EmployeeId { get; set; }

            [Column("AD_ID")]
            public string? AdId { get; set; }


            [Column("PASSWORD")]
            public string? Password { get; set; }

            [Column("EMP_NAME")]
            public string? EmployeeName { get; set; }

            [Column("EMP_CODE")]
            public string? EmployeeCode { get; set; }

            [Column("MOBILE_NO")]
            public string? MobileNo { get; set; }

            [Column("ADDRESS")]
            public string? Address { get; set; }

            [Column("EMAILID")]
            public string? EmailId { get; set; }

            [Column("CREATED_BY")]
            public string? CreatedBy { get; set; }

            [Column("CREATION_DATE")]
            public DateTime? CreatedDate { get; set; }

            [Column("IS_ACTIVE")]
            public int IsActive { get; set; }
        }
        [Table("T_LOGIN")]
        public class TLogin
        {
            [Key]
            [Column("PK_LOGIN_ID")]
            public int LoginId { get; set; }

            [Column("LOGINID")]
            public string? LoginUserId { get; set; }

            [Column("LOGINTIME")]
            public DateTime? LoginTime { get; set; }

            [Column("LOGOUTTIME")]
            public DateTime? LogoutTime { get; set; }

            [Column("TOKENID")]
            public string? TokenId { get; set; }

            [Column("DOMAIN")]
            public string? Domain { get; set; }

            [Column("APP_SESSID")]
            public string? AppSessionId { get; set; }

            [Column("FORCELOGPUTFLAG")]
            public string? ForceLogoutFlag { get; set; }

            [Column("DOMAINHOSTNAME")]
            public string? DomainHostName { get; set; }

            [Column("CREATED_BY")]
            public string? CreatedBy { get; set; }

            [Column("CREATED_DATE")]
            public DateTime? CreatedDate { get; set; }

            [Column("IS_ACTIVE")]
            public int IsActive { get; set; }
        }
        [Table("T_OTP_DETAILS")]
        public class OTP
        {
            [Key]
            [Column("ID")]
            public int Id { get; set; }

            [Column("USERID")]
            public string? UserId { get; set; }

            [Column("OTP_CODE")]
            public string? OtpCode { get; set; }

            [Column("OTP_EXPIRY")]
            public DateTime OtpExpiry { get; set; }

            [Column("OTP_GENERATED_AT")]
            public DateTime OtpGeneratedAt { get; set; }

            [Column("IS_ACTIVE")]
            public bool IsActive { get; set; }

            [Column("CREATED_BY")]
            public string? CreatedBy { get; set; }

            [Column("STATUS")]
            public string? Status { get; set; }

            [Column("CREATED_AT")]
            public DateTime CreatedAt { get; set; }

        }
        [Table("M_ACCESS")]
        public class MAccess
        {
            [Key]
            [Column("OBJ_ID")]
            public int ObjId { get; set; }

            [Column("OBJ_NAME")]
            public string? ObjName { get; set; }

            [Column("OBJ_PARENT_ID")]
            public int ObjParentId { get; set; }

            [Column("OBJ_SEQ")]
            public int ObjSeq { get; set; }

            [Column("OBJ_LEVEL")]
            public int ObjLevel { get; set; }

            [Column("DELETED_YN")]
            public char? DeletedYn { get; set; }

            [Column("PANEL_ID")]
            public int? PanelId { get; set; }

            [Column("PATH")]
            public string? Path { get; set; }
            [Column("TITLE")]
            public string? Title { get; set; }
            [Column("TYPE")]
            public string? Type { get; set; }
            [Column("ICON_TYPE")]
            public string? Icontype { get; set; }
            [Column("IS_COLLAPSED")]
            public bool? IsCollapsed { get; set; }
            [Column("IS_ACTIVE")]
            public bool? IsActive { get; set; }
            // Not mapped to DB, used only for hierarchy building
            [NotMapped]
            public List<MAccess> Children { get; set; } = new List<MAccess>();

        }
        [Table("M_ACCESS_OBJ_ROLE_MAP")]
        public class MAccessObjRoleMap
        {
            [Key]
            [Column("PK_ACCESS_OBJ_ROLE_ID")]
            public long PkAccessObjRoleId { get; set; } // bigint -> long

            [Column("AMD_BY")]
            public string? AmdBy { get; set; }

            [Column("AMD_DATE")]
            public DateTime AmdDate { get; set; }

            [Column("IS_ACTIVE")]
            public int IsActive { get; set; }

            [Column("ACCESS_ROLE_ID")]
            public int AccessRoleId { get; set; }

            [Column("OBJECT_ID")]
            public int ObjectId { get; set; }

            [Column("PANEL_ID")]
            public int? PanelId { get; set; }

            [Column("FK_CLIENTID")]
            public int? FkClientId { get; set; }
        }
        [Table("M_ACCESS_PANEL")]
        public class MAccessPanel
        {
            [Key]
            [Column("PANE_ID")]
            public int PaneId { get; set; }

            [Column("PANE_DESC")]
            public string? PaneDesc { get; set; }

            [Column("DISPLAY_SEQ")]
            public int DisplaySeq { get; set; }

            [Column("PANE_TYPE")]
            public string? PaneType { get; set; }
        }
        [Table("M_ACCESS_ROLES")]
        public class MAccessRole
        {
            [Key]
            [Column("PK_ROLE_ID")]
            public long PkRoleId { get; set; } // bigint -> long

            [Column("ROLE_NAME")]
            public string? RoleName { get; set; }

            [Column("IS_ACTIVE")]
            public int? IsActive { get; set; }

            [Column("AMD_BY")]
            public string? AmdBy { get; set; }

            [Column("AMD_DATE")]
            public DateTime? AmdDate { get; set; }

            [Column("FK_CLIENTID")]
            public int? FkClientId { get; set; }
        }
        [Table("M_ACCESS_USR_ROLE_MAP")]
        public class MAccessUsrRoleMap
        {
            [Key]
            [Column("PK_USER_ROLE_ACCESS_ID")]
            public long PkUserRoleAccessId { get; set; } // bigint -> long

            [Column("USER_ADID")]
            public string? UserAdid { get; set; }

            [Column("ACCESS_ROLE_ID")]
            public int AccessRoleId { get; set; }

            [Column("FK_CLIENTID")]
            public int? FkClientId { get; set; }

            [Column("AMD_BY")]
            public string? AmdBy { get; set; }

            [Column("AMD_DATE")]
            public DateTime AmdDate { get; set; }

            [Column("IS_ACTIVE")]
            public int IsActive { get; set; }
        }
        [Table("M_MENUITEMS")]
        public class MMenuItems
        {
            [Key]
            [Column("OBJ_ID")]
            public int ObjId { get; set; }

            [Column("OBJ_NAME")]
            public string? ObjName { get; set; }

            [Column("OBJ_PARENT_ID")]
            public int ObjParentId { get; set; }

            [Column("OBJ_SEQ")]
            public int ObjSeq { get; set; }

            [Column("DELETED_YN")]
            public char DeletedYN { get; set; }

            [Column("PANEL_ID")]
            public int PanelId { get; set; }

            [Column("PATH")]
            public string? Path { get; set; }

            [Column("TYPE")]
            public string? Type { get; set; }

            [Column("ICONTYPE")]
            public string? IconType { get; set; }

            [Column("ISCOLLAPSED")]
            public bool IsCollapsed { get; set; }

            // Not mapped to DB, used only for hierarchy building
            [NotMapped]
            public List<MMenuItems> Children { get; set; } = new List<MMenuItems>();

        }
        [Table("M_DOCUMENTS")]
        public class MDocuments
        {
            [Key]
            [Column("PK_ID")]
            public int PkId { get; set; }

            [Column("OBJECT_NAME")]
            public string? ObjectName { get; set; }

            [Column("OBJECT_VALUE")]
            public string? ObjectValue { get; set; }

            [Column("FILENAME")]
            public string? FileName { get; set; }

            [Column("PATH")]
            public string? Path { get; set; }

            [Column("DESCRIPTION")]
            public string? Description { get; set; }

            [Column("DOCUMENT_TYPE")]
            public string? DocumentType { get; set; }
        }
        [Table("M_AUDITTRAIL")]
        public class MAuditTrail
        {
            [Key]
            [Column("PK_AUDIT_ID")]
            public int PkAuditId { get; set; }

            [Column("PROCESSID")]
            public int FK_PROCESSID { get; set; }

            [Column("INSTANCEID")]
            public int INSTANCEID { get; set; }

            [Column("STEPNAME")]
            public string? STEPNAME { get; set; }

            [Column("ACTION")]
            public string? ACTION { get; set; }

            [Column("REMARK")]
            public string? REMARK { get; set; }

            [Column("CREATEDBY")]
            public string? CreatedBy { get; set; }

            [Column("CREATEDDATE")]
            public DateTime? CreatedDate { get; set; } = DateTime.Now;

            [Column("PERFORMERTYPE")]
            public string? PERFORMERTYPE { get; set; }

            [Column("ACTIONBYUSER")]
            public string? ACTIONBYUSR { get; set; }

            [Column("ACTIONDATE")]
            public DateTime? ACTIONDATE { get; set; } = DateTime.Now;

            [Column("EMP_NAME")]
            public string? EMP_NAME { get; set; }
        }

        [Table("T_MAILLOG")]
        public class TMailLog
        {
            [Key]
            [Column("PK_MAIL_ID")]
            public int PkMailId { get; set; }

            [Column("FK_PROCESSID")]
            public int? FK_PROCESSID { get; set; }

            [Column("FK_INSTANCEID")]
            public int? INSTANCEID { get; set; }

            [Column("FK_WIID")]
            public int? FK_WIID { get; set; }

            [Column("STEP_NAME")]
            public string? STEPNAME { get; set; }

            [Column("ACTION")]
            public string? ACTION { get; set; }

            [Column("TO_MAIL")]
            public string? ExitActionMailId { get; set; }

            [Column("CC_MAIL")]
            public string? ExitActionMailCC { get; set; }

            [Column("MAIL_BODY")]
            public string? ExitActionMailBody { get; set; }

            [Column("MAILSENT_FLAG")]
            public bool? MailSentFlag { get; set; } = false;

            [Column("CREATION_DATE")]
            public DateTime? CreationDate { get; set; } = DateTime.Now;

            [Column("SENT_DATE")]
            public DateTime? SentDate { get; set; }

            [Column("HEADER")]
            public string? ExitActionMailSubject { get; set; }

            [Column("SENDINGFAIL_FLAG")]
            public bool? SendingFailFlag { get; set; }

            [Column("ERROR_MSG")]
            public string? ErrorMsg { get; set; }
        }
        [Table("M_APPROVAL_MATRIX")]
        public class MApprovalMatrix
        {
            [Key]
            [Column("PKID")]
            public int PkId { get; set; }

            [Column("APPROVAL_STEP")]
            public string? ApprovalStep { get; set; }

            [Column("APPROVAL_ADID")]
            public string? ApprovalAdid { get; set; }

            [Column("APPROVAL_MAIL")]
            public string? ApprovalMail { get; set; }
        }

        [Table("T_INVOICE_HDR")]
        public class T_INVOICE_HDR
        {
            [Key]
            [Column("PK_INVOICE_HDR_ID")]
            public int InvoiceHeaderId { get; set; }

            [Column("FK_PROCESS_ID")]
            public int ProcessId { get; set; }

            [Column("FK_INSTANCE_ID")]
            public int InstanceId { get; set; }

            [Column("REQUEST_NO")]
            public string? RequestNo { get; set; }

            [Column("EMAIL_RECEVIEDDATE")]
            public string? EmailReceivedDate { get; set; }

            [Column("EMAIL_SUBJECT")]
            public string? EmailSubject { get; set; }

            [Column("EMAIL_BODY")]
            public string? EmailBody { get; set; }

            [Column("DOC_PATH")]
            public string? DocPath { get; set; }

            [Column("FK_VESSEL_ID")]
            public int? VesselId { get; set; }

            [Column("INVOICE_TYPE")]
            public string? InvoiceType { get; set; }

            [Column("INV_BOOK_TYPE")]
            public string? InvoiceBookType { get; set; }

            [Column("MSME_VENDOR")]
            public string? MsmeVendor { get; set; }

            [Column("INVC_AGAINST_ADVANCE")]
            public string? InvoiceAgainstAdvance { get; set; }

            [Column("FK_VENDOR_ID")]
            public int? VendorId { get; set; }

            [Column("PO_TYPE")]
            public string? PoType { get; set; }

            [Column("ORDER_NO")]
            public string? OrderNo { get; set; }

            [Column("DUE_DATE")]
            public DateTime? DueDate { get; set; }

            [Column("PO_AMOUNT")]
            public decimal? PoAmount { get; set; }

            [Column("BALANCE_AMOUNT")]
            public decimal? BalanceAmount { get; set; }

            [Column("INVOICE_NO")]
            public string? InvoiceNo { get; set; }

            [Column("INVOICE_DATE")]
            public DateTime? InvoiceDate { get; set; }

            [Column("OTHER_REF_NO")]
            public string? OtherRefNo { get; set; }

            [Column("REF_INVOICE_NO")]
            public string? RefInvoiceNo { get; set; }

            [Column("REF_INVOICE_DATE")]
            public DateTime? RefInvoiceDate { get; set; }

            [Column("SGST_AMOUNT")]
            public decimal? SgstAmount { get; set; }

            [Column("CGST_AMOUNT")]
            public decimal? CgstAmount { get; set; }

            [Column("IGST_AMOUNT")]
            public decimal? IgstAmount { get; set; }

            [Column("BASIC_AMOUNT")]
            public decimal? BasicAmount { get; set; }

            [Column("FK_LOC_ID")]
            public int? LocationId { get; set; }

            [Column("FK_NATURE_ID")]
            public int? NatureId { get; set; }

            [Column("FK_PRIODICITYEXP_ID")]
            public int? PeriodicityExpId { get; set; }

            [Column("FK_EXP_TYPE")]
            public int? ExpenseTypeId { get; set; }

            [Column("INVOICE_PERIOD_START_DATE")]
            public DateTime? InvoicePeriodStartDate { get; set; }

            [Column("INVOICE_PERIOD_END_DATE")]
            public DateTime? InvoicePeriodEndDate { get; set; }

            [Column("COMPANY_GST_NO")]
            public string? CompanyGstNo { get; set; }

            [Column("VENDOR_GST_NO")]
            public string? VendorGstNo { get; set; }

            [Column("SOURCE_TYPE")]
            public string? SourceType { get; set; }

            [Column("UTR_NO")]
            public string? UtrNo { get; set; }

            [Column("CONFIDENCE_LEVEL_FLAG")]
            public bool? ConfidenceLevelFlag { get; set; }

            [Column("STATUS")]
            public string? Status { get; set; }

            [Column("TALLY_STATUS")]
            public string? TallyStatus { get; set; }

            [Column("REMARK")]
            public string? Remark { get; set; }

            [Column("SUBMITED_BY")]
            public string? SubmittedBy { get; set; }

            [Column("SUBMIT_DATE")]
            public DateTime? SubmitDate { get; set; }

            [Column("PENDING_WITH")]
            public string? PendingWith { get; set; }

            [Column("ASSIGN_DATE")]
            public DateTime? AssignDate { get; set; }

            [Column("ERROR_CODE")]
            public string? ErrorCode { get; set; }

            [Column("IS_ACTIVE")]
            public int? IsActive { get; set; }
        }

        [Table("M_VENDOR")]
        public class MVendor
        {
            [Key]
            [Column("PK_VENDOR_ID")]
            public int PkVendorId { get; set; }

            [Column("VENDOR_CODE")]
            public string? VendorCode { get; set; }

            [Column("VENDOR_NAME")]
            public string? VendorName { get; set; }

            [Column("PASSWORD")]
            public string? Password { get; set; }

            [Column("VENDOR_ADDRESS")]
            public string? VendorAddress { get; set; }

            [Column("VENDOR_EMAIL")]
            public string? VendorEmail { get; set; }

            [Column("GST_NUMBER")]
            public string? GstNumber { get; set; }

            [Column("MOBILE_NUMBER")]
            public string? MobileNumber { get; set; }

            [Column("BILLING_TYPE")]
            public string? BillingType { get; set; }

            [Column("CREATED_DATE")]
            public DateTime? CreatedDate { get; set; }

            [Column("UPDATED_DATE")]
            public DateTime? UpdatedDate { get; set; }

            [Column("CREATED_BY")]
            public string? CreatedBy { get; set; }

            [Column("IS_ACTIVE")]
            public bool? IsActive { get; set; }

            [Column("STATUS")]
            public string? Status { get; set; }
        }

        [Table("T_EXPORTFILE_CHECKSUM")]
        public class TExportFileChecksum
        {
            [Key]
            [Column("PKID")]
            public int PkId { get; set; }

            [Column("VENDOREMAIL")]
            public string VendorEmail { get; set; }
            [Column("INVOICE_MONTH")]
            public string InvoiceMonth { get; set; }

            [Column("FILENAME")]
            public string FileName { get; set; }

            [Column("CHECKSOME")]
            public string CheckSome { get; set; }

            [Column("CREATED_BY")]
            public string? CreatedBy { get; set; }

            [Column("CREATION_DATE")]
            public DateTime? CreationDate { get; set; }

            [Column("IS_ACTIVE")]
            public bool? IsActive { get; set; }
        }
    }
}
