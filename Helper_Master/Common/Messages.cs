namespace Helper_Master.Masters
{
    public static class Messages
    {
        // ------------------------
        // Login & Authentication
        // ------------------------
        public const string InvalidRequest = "Invalid request. Please provide valid credentials.";
        public const string InvalidCredentials = "The username or password entered is incorrect.";
        public const string LoginSuccess = "Login successful.";
        public const string TokenGenerationFailed = "Login succeeded, but token generation failed.";
        public const string LogoutSuccess = "User logged out successfully.";
        public const string InvalidToken = "Invalid token or session expired.";

        // ------------------------
        // Database
        // ------------------------
        public const string DatabaseError = "A database error occurred. Please try again later.";

        // ------------------------
        // Server
        // ------------------------
        public const string InternalServerError = "An unexpected error occurred. Please contact support.";

        // ------------------------
        // Generic
        // ------------------------
        public const string OperationSuccess = "Operation completed successfully.";
        public const string OperationFailed = "Operation failed. Please try again.";

        // ------------------------
        // Logger-specific messages
        // ------------------------
        public const string LogDbError = "Database error during login for {AdId}.";
        public const string LogUnexpectedError = "Unexpected error during login for {AdId}.";
        public const string LogTokenError = "Error while generating token for user {UserName}.";

        // ------------------------
        // OTP
        // ------------------------
        public const string OTPGenerated = "OTP generated successfully.";
        public const string OTPActive = "OTP is still active and valid.";
        public const string OTPVerified = "OTP verified successfully.";
        public const string OTPExpired = "Invalid OTP, email, or OTP has expired.";
        public const string InvalidOTP = "Invalid OTP.";

        // ------------------------
        // Process-related messages
        // ------------------------
        public const string ErrorMessage = "Error occurred while executing the operation.";
        public const string FieldsMandate = "All fields are mandatory.";
        public const string Duplicate = "Duplicate request.";
        public const string ApproverNotFound = "Approver not found.";
        public const string DataRequired = "All data is required.";
        public const string ProcessDataNotFound = "Data with the specified request number was not found.";
        public const string AlreadyApproved = "Request has already been approved.";
        public const string ApproveSuccess = "Request approved successfully with Request No {0}.";


        // ------------------------
        // Dynamic Data Messages for master
        // ------------------------
        public static string DataSaveSuccess(string entityName) => $"{entityName} data saved successfully.";
        public static string DataSaveFailed(string entityName) => $"Failed to save {entityName} data. Please try again.";
        public static string DataUpdateSuccess(string entityName) => $"{entityName} data updated successfully.";
        public static string DataUpdateFailed(string entityName) => $"Failed to update {entityName} data. Please try again.";
        public static string DataDeleteSuccess(string entityName) => $"{entityName} data deleted successfully.";
        public static string DataDeleteFailed(string entityName) => $"Failed to delete {entityName} data. Please try again.";
        public static string DataNotFound(string entityName) => $"No {entityName} data found.";

        // ------------------------
        // Report-related messages
        // ------------------------
        public static string ReportDataNotFound(string detail)
        {
            return string.IsNullOrWhiteSpace(detail)
                ? "No report data found."
                : $"No report data found for {detail}.";
        }

        // ------------------------
        // Encryption & Decryption messages
        // ------------------------

        public static string AESKeyNotConfigured = "AES key not configured in appsettings.json!";
        public static string AESKeyLimit = "AES key must be 32 bytes for AES-256.";


        //Vendor
        public const string VendorAdded = "Vendor Added Successfully";
        public const string VendorUpdated = "Vendor Updated Successfully";
        public const string VendorDeleted = "Vendor Deleted Successfully";
        public const string MandatoryFields = "Star Fields are mandatory";
        public const string RecordNotFound = "Requested record not found";
        public const string StatusActive = "Active";


        //Checksum
        public const string ChecksumAdded = "Checksum Added Successfully";

    }
}
