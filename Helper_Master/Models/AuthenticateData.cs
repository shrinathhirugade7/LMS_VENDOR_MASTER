using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Masters
{
    public class AuthenticateData
    {
        public string? VendorCode { get; set; }

        public string? VendorName { get; set; }

        public string? VendorAddress { get; set; }

        public string? VendorEmail { get; set; }
        public string? Password { get; set; }
        public string? Result { get; set; }

        public string? GstNumber { get; set; }

        public string? MobileNumber { get; set; }

        public string? BillingType { get; set; }
        public string? TokenId { get; set; }
        public DateTime? OTPTime { get; set; }

    }
    public class OTPData
    {
        public string? OtpGen { get; set; }
        public string? EmailId { get; set; }
        public string? Result { get; set; }
        public string? OtpResendExpiryDate { get; set; }
    }
}
