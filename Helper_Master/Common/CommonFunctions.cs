using Microsoft.Extensions.Configuration;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Helper_Master.Common
{
    public class CommonFunctions
    {
       
        private static readonly Cryptography.BlowFish _blowFish = new Cryptography.BlowFish();
        private static Dictionary<string, (string Otp, DateTime Expiry)> otpDict =
         new Dictionary<string, (string Otp, DateTime Expiry)>();
        public static string Decrypt(string encryptedValue)
        {
            if (string.IsNullOrWhiteSpace(encryptedValue))
                return string.Empty;

            return _blowFish.Decrypt(encryptedValue);
        }
        public static string Encrypt(string plainValue)
        {
            if (string.IsNullOrWhiteSpace(plainValue))
                return string.Empty;

            return _blowFish.Encrypt(plainValue);
        }
        public static string GenerateOtp()
        {
            var random = new Random();
            return random.Next(100000, 999999).ToString();
        }
        public static void SaveOtp(string email, string otp, IConfiguration configuration)
        {
            int otpExpiryMinutes = Convert.ToInt32(configuration["OtpSettings:ExpiryMinutes"]);
            DateTime otpExpiry = DateTime.UtcNow.AddMinutes(otpExpiryMinutes);

            otpDict[email] = (otp, otpExpiry);
            Task.Delay(TimeSpan.FromMinutes(otpExpiryMinutes)).ContinueWith(_ =>
            {
                otpDict.Remove(email);
            });
        }
        public static bool ValidateOtp(string email, string enteredOtp)
        {
            if (!otpDict.ContainsKey(email)) return false;

            var (storedOtp, expiry) = otpDict[email];

            // OTP automatically invalid if expired
            if (DateTime.UtcNow > expiry)
            {
                otpDict.Remove(email);
                return false;
            }

            bool isValid = storedOtp == enteredOtp;
            if (isValid) otpDict.Remove(email); 
            return isValid;
        }
    }
}
