using Helper_Master.Masters;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Interfaces.IPortal
{
    public interface IAuthService
    {
        public AuthenticateData Login(AuthenticateData obj);
        public string[] GetToken(string userName, string password);
        public string Logout(AuthenticateData objauthdata);
        public OTPData OTPVerification(OTPData objotpata);
        public void SaveOTP(string userName, string otpCode);
        public OTPData ResendOTP(OTPData objdata);

    }
}
