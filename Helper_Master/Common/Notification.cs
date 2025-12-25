using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.Mail;
using System.Net;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Extensions.Configuration;
using Helper.Data;
using System.IO;

namespace Helper_Master.Common
{
    public class Notification
    {
        private readonly IConfiguration _configuration;
        public Notification(IConfiguration configuration)
        {
            _configuration = configuration;
        }
        public void SendOtpEmail(string toEmail, string otp)
        {
            try
            {
                var emailConfig = _configuration.GetSection("OTPNotification");
                var otpSettings = _configuration.GetSection("OtpSettings");
                string otpExpireTime = otpSettings["ExpiryMinutes"] ?? string.Empty;
                string mailFormatFilePath = emailConfig["OtpTemplatePath"]?? string.Empty; 
                string envName = emailConfig["Name"] ?? string.Empty;
                string fromMail = emailConfig["FromMail"] ?? string.Empty;
                string toMailUAT = emailConfig["ToMail"] ?? string.Empty;
                string ccMail = emailConfig["CCMail"] ?? string.Empty;
                string username = emailConfig["Username"] ?? string.Empty;
                string password = emailConfig["Password"] ?? string.Empty;

                MailMessage mail = new MailMessage();
                SmtpClient SmtpServer = new SmtpClient("smtp.gmail.com");

                mail.From = new MailAddress(fromMail);
                string toRecipient = envName.ToUpper() == "UAT" ? toMailUAT : toEmail;
                mail.To.Add(toRecipient);
                if (!string.IsNullOrWhiteSpace(ccMail))
                    mail.CC.Add(ccMail);

                mail.Subject = "Your OTP Code";

                string mailBody;
                using (var sr = new StreamReader(mailFormatFilePath))
                {
                    mailBody = sr.ReadToEnd();
                }

                mailBody = mailBody.Replace("{otp}", otp)
                    .Replace("{time}", otpExpireTime.ToString());
                mail.Body = mailBody;
                mail.IsBodyHtml = true;
                SmtpServer.Port = 587;
                SmtpServer.UseDefaultCredentials = false;
                SmtpServer.Credentials = new System.Net.NetworkCredential(
                   username,
                    password
                );
                SmtpServer.EnableSsl = true;
                SmtpServer.Send(mail);
            }
            catch (SmtpException smtpEx)
            {
                Console.WriteLine($"SMTP Error: {smtpEx.Message}");
            }
            catch (FileNotFoundException fnfEx)
            {
                Console.WriteLine($"Template file not found: {fnfEx.Message}");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Error sending OTP email: {ex.Message}");
            }
        }
    }
}
