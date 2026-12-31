using System;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace Eng360Web.Models.Utility
{
    /// <summary>
    /// Shared server-side validation helpers for file uploads, dates, numbers, and ModelState errors.
    /// </summary>
    public static class ValidationHelper
    {
        public static readonly string[] ImageExtensions = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
        public static readonly string[] DocumentExtensions = { ".pdf", ".doc", ".docx", ".xls", ".xlsx", ".csv", ".jpg", ".jpeg", ".png", ".gif", ".txt" };

        public static bool IsNonEmpty(string value)
        {
            return !string.IsNullOrWhiteSpace(value);
        }

        public static bool IsValidFileUpload(HttpPostedFileBase file, string[] allowedExtensions, long maxBytes, out string error)
        {
            error = null;
            if (file == null)
            {
                error = "No file was uploaded.";
                return false;
            }
            if (file.ContentLength <= 0)
            {
                error = "Uploaded file is empty.";
                return false;
            }
            if (maxBytes > 0 && file.ContentLength > maxBytes)
            {
                long maxMb = Math.Max(1, maxBytes / (1024 * 1024));
                error = string.Format("File size exceeds the maximum allowed limit of {0} MB.", maxMb);
                return false;
            }
            var ext = Path.GetExtension(file.FileName ?? string.Empty).ToLowerInvariant();
            if (string.IsNullOrEmpty(ext) || !allowedExtensions.Contains(ext))
            {
                error = string.Format("Invalid file type '{0}'. Allowed types: {1}.", ext, string.Join(", ", allowedExtensions));
                return false;
            }
            return true;
        }

        public static bool TryParseDate(string value, out DateTime parsed)
        {
            parsed = DateTime.MinValue;
            if (string.IsNullOrWhiteSpace(value)) return false;
            string[] formats = { "dd/MM/yyyy", "d/M/yyyy", "MM/dd/yyyy", "yyyy-MM-dd", "dd-MM-yyyy" };
            if (DateTime.TryParseExact(value.Trim(), formats, CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed))
                return true;
            return DateTime.TryParse(value.Trim(), CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);
        }

        public static bool IsValidDateRange(string fromStr, string toStr, out string error)
        {
            error = null;
            DateTime fromDt, toDt;
            if (!TryParseDate(fromStr, out fromDt))
            {
                error = "Please enter a valid From Date.";
                return false;
            }
            if (!TryParseDate(toStr, out toDt))
            {
                error = "Please enter a valid To Date.";
                return false;
            }
            if (fromDt.Date > toDt.Date)
            {
                error = "From Date cannot be later than To Date.";
                return false;
            }
            return true;
        }

        public static bool IsValidNonNegativeDecimal(string value, bool required, bool allowZero, out decimal parsed, out string error)
        {
            parsed = 0m;
            error = null;
            if (string.IsNullOrWhiteSpace(value))
            {
                if (required)
                {
                    error = "This numeric field is required.";
                    return false;
                }
                return true;
            }
            if (!decimal.TryParse(value.Trim(), NumberStyles.Any, CultureInfo.InvariantCulture, out parsed))
            {
                error = "Please enter a valid numeric value.";
                return false;
            }
            if (parsed < 0m || (!allowZero && parsed == 0m))
            {
                error = allowZero ? "Value cannot be negative." : "Value must be greater than zero.";
                return false;
            }
            return true;
        }

        public static string FirstModelError(ModelStateDictionary modelState)
        {
            if (modelState == null) return "Validation failed.";
            foreach (var state in modelState.Values)
            {
                if (state.Errors != null && state.Errors.Count > 0)
                    return state.Errors[0].ErrorMessage;
            }
            return "Please check the highlighted fields and try again.";
        }
    }
}
