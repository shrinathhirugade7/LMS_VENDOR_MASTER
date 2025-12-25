using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using System.Threading.Tasks;

namespace Helper_Master.Common
{
    public class ChecksumHelper
    {
        public static string GetFileChecksum(string filePath)
        {
            using (var sha256 = SHA256.Create())
            using (var stream = File.OpenRead(filePath))
            {
                var hashBytes = sha256.ComputeHash(stream);
                return BitConverter.ToString(hashBytes).Replace("-", "").ToLower();
            }
        }

        public static bool VerifyFileChecksum(string filePath, string expectedChecksum)
        {
            string actualChecksum = GetFileChecksum(filePath);
            return string.Equals(actualChecksum, expectedChecksum, StringComparison.OrdinalIgnoreCase);
        }


        public static string GetChecksumFromDataObject(object extractedData)
        {
            if (extractedData == null)
                throw new ArgumentNullException(nameof(extractedData));

            var json = JsonSerializer.Serialize(extractedData, new JsonSerializerOptions
            {
                WriteIndented = false,
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            using var sha256 = SHA256.Create();
            var bytes = Encoding.UTF8.GetBytes(json);
            var hashBytes = sha256.ComputeHash(bytes);

            return Convert.ToHexString(hashBytes).ToLower();
        }


        public static bool VerifyChecksumFromDataObject(object extractedData, string existingChecksum)
        {
            if (string.IsNullOrWhiteSpace(existingChecksum))
                return false;

            var generatedChecksum = GetChecksumFromDataObject(extractedData);

            // Case-insensitive comparison
            return string.Equals(generatedChecksum, existingChecksum, StringComparison.OrdinalIgnoreCase);
        }




    }
}
