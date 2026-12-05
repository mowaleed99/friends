namespace Friends.Services
{
    public static class SettingsService
    {
        public static bool IsVatEnabled
        {
            get => DatabaseService.GetSetting("IsVatEnabled", "false") == "true";
            set => DatabaseService.SaveSetting("IsVatEnabled", value ? "true" : "false");
        }

        public static decimal VatRate => IsVatEnabled ? 0.05m : 0m;
        public static string Currency => "ر.ع.";

        public static string ReceiptPrinter
        {
            get => DatabaseService.GetSetting("ReceiptPrinter", "");
            set => DatabaseService.SaveSetting("ReceiptPrinter", value);
        }

        public static string BarcodePrinter
        {
            get => DatabaseService.GetSetting("BarcodePrinter", "");
            set => DatabaseService.SaveSetting("BarcodePrinter", value);
        }

        public static string ReportPrinter
        {
            get => DatabaseService.GetSetting("ReportPrinter", "");
            set => DatabaseService.SaveSetting("ReportPrinter", value);
        }

        public static string AdminPassword
        {
            get => DatabaseService.GetSetting("AdminPassword", "1234");
            set => DatabaseService.SaveSetting("AdminPassword", value);
        }

        public static string ShopName
        {
            get => DatabaseService.GetSetting("ShopName", "الأصدقاء للكمبيوتر — FRIENDS COMPUTER");
            set => DatabaseService.SaveSetting("ShopName", value);
        }

        public static string ShopCR
        {
            get => DatabaseService.GetSetting("ShopCR", "1667759");
            set => DatabaseService.SaveSetting("ShopCR", value);
        }

        public static string ShopPhone
        {
            get => DatabaseService.GetSetting("ShopPhone", "92006071 / 75149686");
            set => DatabaseService.SaveSetting("ShopPhone", value);
        }

        public static string ShopAddress
        {
            get => DatabaseService.GetSetting("ShopAddress", "Salalah - Alquf Street, Sultanate of Oman");
            set => DatabaseService.SaveSetting("ShopAddress", value);
        }

        public static bool IsAdminUnlocked { get; set; } = false;
    }
}
