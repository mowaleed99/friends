namespace Friends.Services
{
    public static class SettingsService
    {
        public static bool IsVatEnabled { get; set; } = false;
        public static decimal VatRate => IsVatEnabled ? 0.05m : 0m;
        public static string Currency => "ر.ع.";

        public static string ReceiptPrinter { get; set; } = string.Empty;
        public static string BarcodePrinter { get; set; } = string.Empty;
        public static string ReportPrinter { get; set; } = string.Empty;
    }
}
