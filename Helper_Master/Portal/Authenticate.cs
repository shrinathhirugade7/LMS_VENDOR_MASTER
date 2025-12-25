using Helper.Data;
using Helper_Master.Common;
using Helper_Master.Interfaces.IPortal;
using Helper_Master.Masters;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.IdentityModel.Tokens;
using System;
using System.Collections.Generic;
using System.IdentityModel.Tokens.Jwt;
using System.Linq;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;
using static Helper.Data.Entities;
using static System.Net.WebRequestMethods;

namespace Helper_Master.Portal
{
    public class Authenticate : IAuthService
    {
        private readonly DataDbContext _datacontext;
        private readonly IConfiguration _configuration;
        private readonly CryptoHelper _cryptoHelper;

        public Authenticate(DataDbContext datacontext, IConfiguration configuration)
        {
            _datacontext = datacontext;
            _configuration = configuration;
            // Initialize CryptoHelper here
            _cryptoHelper = new CryptoHelper(_configuration);
        }
        public AuthenticateData Login(AuthenticateData obj)
        {
            Notification objNotification = new Notification(_configuration);
            var authData = new AuthenticateData();
            try
            {
                if (new[] { obj.VendorEmail, obj.Password }.Any(string.IsNullOrWhiteSpace))
                {
                    authData.Result = Messages.InvalidRequest;
                    return authData;
                }
                string decryptedEmail = string.Empty;
                string decryptedPassword = string.Empty;

                var users = _datacontext.MVendors
                    .Where(e => e.IsActive == true)
                    .AsEnumerable(); // move to memory

                var user = users.FirstOrDefault(e =>
                {
                    var decrypted = _cryptoHelper.DecryptMultiple(
                        new Dictionary<string, string>
                        {
                            { "EmailId", e.VendorEmail ?? "" },
                            { "Password", e.Password ?? "" }
                        });

                    decryptedEmail = decrypted["EmailId"];
                    decryptedPassword = decrypted["Password"];

                    return decryptedEmail == obj.VendorEmail &&
                           decryptedPassword == obj.Password;
                });

                if (user == null)
                {
                    authData.Result = Messages.InvalidCredentials;
                    return authData;
                }


                // Generate OTP
                var otp = CommonFunctions.GenerateOtp();

                // Create token
                var token = GetToken(decryptedEmail, decryptedPassword).FirstOrDefault();

                //authData.EmployeeId = user.EmployeeId;
                //authData.AdId = user.AdId;
                //authData.EmployeeName = user.EmployeeName;
                //authData.EmailId = decryptedEmail;
                //authData.MobileNo = user.MobileNo;
                //authData.Address = user.Address;
                //authData.TokenId = token;


                authData.VendorCode = user.VendorCode;
                authData.VendorName = user.VendorName;
                authData.VendorAddress = user.VendorAddress;
                authData.VendorEmail = user.VendorEmail ?? string.Empty;
                authData.GstNumber = user.GstNumber;
                authData.MobileNumber = user.MobileNumber;
                authData.BillingType = user.BillingType;
                authData.TokenId = token;
                authData.VendorEmail = decryptedEmail;

                SaveOTP(decryptedEmail, otp);
                objNotification.SendOtpEmail(decryptedEmail, otp);

                try
                {
                    DateTime? otpTime = _datacontext.TOTPs
                        .Where(l => l.UserId == decryptedEmail && l.IsActive == true)
                        .OrderByDescending(l => l.Id)
                        .Select(l => l.OtpExpiry)
                        .FirstOrDefault();

                    authData.OTPTime = otpTime ?? DateTime.Now;
                }
                catch (Exception ex)
                {
                    authData.OTPTime = DateTime.Now;
                }
                authData.Result = Messages.LoginSuccess;
            }
            catch (DbUpdateException)
            {
                authData.Result = Messages.DatabaseError;
            }
            catch (Exception)
            {
                authData.Result = Messages.InternalServerError;
            }

            return authData;
        }
        public string[] GetToken(string userName, string password)
        {
            string[] jwt_token = new string[1];
            try
            {
                string tokentime = _configuration.GetSection("TokenSettings")["TokenExpirieTime"] ?? "0";
                string domain = _configuration.GetSection("TokenSettings")["Domain"] ?? "0";
                string key = _configuration["Jwt:Key"] ?? "";
                var issuer = _configuration["Jwt:Issuer"] ?? "";

                var securityKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(key));
                var credentials = new SigningCredentials(securityKey, SecurityAlgorithms.HmacSha256);

                var permClaims = new List<Claim>
                {
                    new Claim(JwtRegisteredClaimNames.Jti, Guid.NewGuid().ToString()),
                    new Claim("valid", "1"),
                    new Claim("userid", userName),
                    new Claim("name", password)
                };

                var token = new JwtSecurityToken(
                    issuer,
                    issuer,
                    permClaims,
                    expires: DateTime.Now.AddMinutes(Convert.ToDouble(tokentime)),
                    signingCredentials: credentials
                );

                jwt_token[0] = new JwtSecurityTokenHandler().WriteToken(token);

                // Save token
                TLogin objlogin = new TLogin
                {
                    LoginUserId = userName,
                    LoginTime = DateTime.Now,
                    TokenId = jwt_token[0],
                    Domain = domain,
                    DomainHostName = "",
                    AppSessionId = "",
                    CreatedDate = DateTime.Now,
                    IsActive = 1,
                    CreatedBy = "flologic"
                };

                _datacontext.TLogins.Add(objlogin);
                _datacontext.SaveChanges();
            }
            catch
            {
                jwt_token[0] = string.Empty;
            }
            return jwt_token;
        }
        public string Logout(AuthenticateData objauthdata)
        {
            string result = string.Empty;

            try
            {
                var objuser = (from login in _datacontext.TLogins
                               where login.LoginUserId == objauthdata.VendorEmail
                                     && login.TokenId == objauthdata.TokenId && login.IsActive == 1
                               select login).FirstOrDefault();

                if (objuser != null)
                {
                    objuser.LogoutTime = DateTime.Now;
                    objuser.IsActive = 0;
                    _datacontext.SaveChanges();

                    result = objauthdata.Result = Messages.LogoutSuccess;
                }
                else
                {
                    result = objauthdata.Result = Messages.InvalidToken;
                }
            }
            catch (Exception ex)
            {
                result = objauthdata.Result = Messages.InternalServerError;
            }
            return result;
        }

        public void SaveOTP(string userName, string otpCode)
        {
            try
            {
                int otpExpiryMinutes = Convert.ToInt32(_configuration["OtpSettings:ExpiryMinutes"]);
                DateTime otpExpiry = DateTime.Now.AddMinutes(otpExpiryMinutes);
                OTP objlogin = new OTP
                {
                    UserId = userName,
                    OtpCode = otpCode,
                    OtpGeneratedAt = DateTime.Now,
                    OtpExpiry = otpExpiry,
                    CreatedAt = DateTime.Now,
                    Status = Status.Pending,
                    IsActive = true,
                    CreatedBy = "flologic"
                };
                _datacontext.TOTPs.Add(objlogin);
                _datacontext.SaveChanges();
            }
            catch (Exception ex)
            {

            }
        }

        public OTPData OTPVerification(OTPData objotpata)
        {
            OTPData data = new OTPData();
            try
            {

                var objotp = _datacontext.TOTPs
                    .Where(l => l.OtpCode == objotpata.OtpGen && l.UserId == objotpata.EmailId && l.Status == Status.Pending)  // Match OTP and UserId
                    .OrderByDescending(l => l.Id)
                    .Select(l => new
                    {
                        l.Id,
                        l.OtpExpiry,
                        l.Status,
                        l.IsActive,
                        l.CreatedAt
                    }).FirstOrDefault();
                if (objotp != null)
                {
                    if (DateTime.Now > objotp.OtpExpiry)
                    {
                        var otpToUpdate = _datacontext.TOTPs.FirstOrDefault(l => l.Id == objotp.Id);
                        if (otpToUpdate != null)
                        {
                            otpToUpdate.Status = Status.Expired;
                            otpToUpdate.IsActive = false;
                            _datacontext.SaveChanges();
                        }

                        data.Result = Messages.OTPExpired;
                    }
                    else
                    {
                        var otpToUpdate = _datacontext.TOTPs.FirstOrDefault(l => l.Id == objotp.Id);
                        if (otpToUpdate != null)
                        {
                            otpToUpdate.Status = Status.Verified;
                            otpToUpdate.IsActive = false;

                            _datacontext.SaveChanges();
                        }
                        data.Result = Messages.OTPVerified;
                    }
                }
                else
                {
                    data.Result = Messages.InvalidOTP;
                }
            }
            catch (Exception ex)
            {
                data.Result = Messages.InternalServerError;
            }
            return data;
        }
        public OTPData ResendOTP(OTPData objdata)
        {
            Notification objNotification = new Notification(_configuration);
            OTPData response = new OTPData();
            try
            {
                string newOtpCode = CommonFunctions.GenerateOtp();

                int otpExpiryMinutes = Convert.ToInt32(_configuration["OtpSettings:ExpiryMinutes"]);
                DateTime otpExpiry = DateTime.Now.AddMinutes(otpExpiryMinutes);

                OTP newOtp = new OTP
                {
                    UserId = objdata.EmailId,
                    OtpCode = newOtpCode,
                    OtpGeneratedAt = DateTime.Now,
                    OtpExpiry = otpExpiry,
                    CreatedAt = DateTime.Now,
                    Status = Status.Pending,
                    IsActive = true,
                    CreatedBy = "flologic"
                };
                _datacontext.TOTPs.Add(newOtp);
                _datacontext.SaveChanges();

                objNotification.SendOtpEmail(objdata.EmailId ?? string.Empty, newOtpCode);

                response.OtpGen = newOtpCode;
                response.EmailId = objdata.EmailId;
                response.OtpResendExpiryDate = otpExpiry.ToString();
                response.Result = Messages.OTPGenerated;
            }
            catch (Exception ex)
            {
                response.Result = Messages.InternalServerError;

            }
            return response;
        }
    }
}
