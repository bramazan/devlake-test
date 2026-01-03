using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Payment.Infrastructure.Persistence.Migrations
{
    /// <inheritdoc />
    public partial class SeedCurrencyData : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            // ISO 4217 Currency Codes - Major and Regional Currencies
            migrationBuilder.InsertData(
                table: "currencies",
                columns: new[] { "code", "name", "symbol", "numeric_code", "decimal_places", "is_active" },
                values: new object[,]
                {
                    // Major World Currencies
                    { "USD", "US Dollar", "$", "840", 2, true },
                    { "EUR", "Euro", "€", "978", 2, true },
                    { "GBP", "British Pound Sterling", "£", "826", 2, true },
                    { "JPY", "Japanese Yen", "¥", "392", 0, true },
                    { "CHF", "Swiss Franc", "CHF", "756", 2, true },
                    { "CAD", "Canadian Dollar", "C$", "124", 2, true },
                    { "AUD", "Australian Dollar", "A$", "036", 2, true },
                    { "NZD", "New Zealand Dollar", "NZ$", "554", 2, true },

                    // Turkish Lira
                    { "TRY", "Turkish Lira", "₺", "949", 2, true },

                    // Middle East & North Africa
                    { "AED", "UAE Dirham", "د.إ", "784", 2, true },
                    { "SAR", "Saudi Riyal", "ر.س", "682", 2, true },
                    { "QAR", "Qatari Riyal", "ر.ق", "634", 2, true },
                    { "KWD", "Kuwaiti Dinar", "د.ك", "414", 3, true },
                    { "BHD", "Bahraini Dinar", "د.ب", "048", 3, true },
                    { "OMR", "Omani Rial", "ر.ع.", "512", 3, true },
                    { "JOD", "Jordanian Dinar", "د.ا", "400", 3, true },
                    { "ILS", "Israeli New Shekel", "₪", "376", 2, true },
                    { "EGP", "Egyptian Pound", "ج.م", "818", 2, true },
                    { "MAD", "Moroccan Dirham", "د.م.", "504", 2, true },
                    { "TND", "Tunisian Dinar", "د.ت", "788", 3, true },
                    { "DZD", "Algerian Dinar", "د.ج", "012", 2, true },
                    { "LBP", "Lebanese Pound", "ل.ل", "422", 2, true },

                    // European Currencies (Non-Euro)
                    { "SEK", "Swedish Krona", "kr", "752", 2, true },
                    { "NOK", "Norwegian Krone", "kr", "578", 2, true },
                    { "DKK", "Danish Krone", "kr", "208", 2, true },
                    { "PLN", "Polish Zloty", "zł", "985", 2, true },
                    { "CZK", "Czech Koruna", "Kč", "203", 2, true },
                    { "HUF", "Hungarian Forint", "Ft", "348", 2, true },
                    { "RON", "Romanian Leu", "lei", "946", 2, true },
                    { "BGN", "Bulgarian Lev", "лв", "975", 2, true },
                    { "HRK", "Croatian Kuna", "kn", "191", 2, true },
                    { "RUB", "Russian Ruble", "₽", "643", 2, true },
                    { "UAH", "Ukrainian Hryvnia", "₴", "980", 2, true },

                    // Asian Currencies
                    { "CNY", "Chinese Yuan", "¥", "156", 2, true },
                    { "HKD", "Hong Kong Dollar", "HK$", "344", 2, true },
                    { "SGD", "Singapore Dollar", "S$", "702", 2, true },
                    { "KRW", "South Korean Won", "₩", "410", 0, true },
                    { "INR", "Indian Rupee", "₹", "356", 2, true },
                    { "MYR", "Malaysian Ringgit", "RM", "458", 2, true },
                    { "THB", "Thai Baht", "฿", "764", 2, true },
                    { "IDR", "Indonesian Rupiah", "Rp", "360", 2, true },
                    { "PHP", "Philippine Peso", "₱", "608", 2, true },
                    { "VND", "Vietnamese Dong", "₫", "704", 0, true },
                    { "PKR", "Pakistani Rupee", "₨", "586", 2, true },
                    { "BDT", "Bangladeshi Taka", "৳", "050", 2, true },
                    { "LKR", "Sri Lankan Rupee", "Rs", "144", 2, true },

                    // Latin American Currencies
                    { "BRL", "Brazilian Real", "R$", "986", 2, true },
                    { "MXN", "Mexican Peso", "$", "484", 2, true },
                    { "ARS", "Argentine Peso", "$", "032", 2, true },
                    { "CLP", "Chilean Peso", "$", "152", 0, true },
                    { "COP", "Colombian Peso", "$", "170", 2, true },
                    { "PEN", "Peruvian Sol", "S/", "604", 2, true },
                    { "UYU", "Uruguayan Peso", "$U", "858", 2, true },
                    { "VES", "Venezuelan Bolívar", "Bs.", "928", 2, true },

                    // African Currencies
                    { "ZAR", "South African Rand", "R", "710", 2, true },
                    { "NGN", "Nigerian Naira", "₦", "566", 2, true },
                    { "KES", "Kenyan Shilling", "KSh", "404", 2, true },
                    { "GHS", "Ghanaian Cedi", "₵", "936", 2, true },
                    { "UGX", "Ugandan Shilling", "USh", "800", 0, true },
                    { "TZS", "Tanzanian Shilling", "TSh", "834", 2, true },
                    { "ETB", "Ethiopian Birr", "Br", "230", 2, true },

                    // Other Currencies
                    { "IRR", "Iranian Rial", "﷼", "364", 2, true },
                    { "IQD", "Iraqi Dinar", "د.ع", "368", 3, true },
                    { "AFN", "Afghan Afghani", "؋", "971", 2, true },
                    { "AMD", "Armenian Dram", "֏", "051", 2, true },
                    { "AZN", "Azerbaijani Manat", "₼", "944", 2, true },
                    { "GEL", "Georgian Lari", "₾", "981", 2, true },
                    { "KZT", "Kazakhstani Tenge", "₸", "398", 2, true },
                    { "UZS", "Uzbekistani Som", "so'm", "860", 2, true },

                    // Cryptocurrencies & Digital (if needed in future)
                    // Note: ISO 4217 doesn't officially include cryptocurrencies yet

                    // Special Drawing Rights
                    { "XDR", "SDR (Special Drawing Rights)", "XDR", "960", 2, true }
                });
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            // Delete all seeded currency data
            migrationBuilder.DeleteData(
                table: "currencies",
                keyColumn: "code",
                keyValues: new object[]
                {
                    "USD", "EUR", "GBP", "JPY", "CHF", "CAD", "AUD", "NZD",
                    "TRY",
                    "AED", "SAR", "QAR", "KWD", "BHD", "OMR", "JOD", "ILS", "EGP", "MAD", "TND", "DZD", "LBP",
                    "SEK", "NOK", "DKK", "PLN", "CZK", "HUF", "RON", "BGN", "HRK", "RUB", "UAH",
                    "CNY", "HKD", "SGD", "KRW", "INR", "MYR", "THB", "IDR", "PHP", "VND", "PKR", "BDT", "LKR",
                    "BRL", "MXN", "ARS", "CLP", "COP", "PEN", "UYU", "VES",
                    "ZAR", "NGN", "KES", "GHS", "UGX", "TZS", "ETB",
                    "IRR", "IQD", "AFN", "AMD", "AZN", "GEL", "KZT", "UZS",
                    "XDR"
                });
        }
    }
}
