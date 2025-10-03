using System.Collections.Generic;

// Helper class that maps VatCategory to decimal VAT rates
public static class VatRates
{
    public static readonly Dictionary<VatCategory, decimal> Rates = new Dictionary<VatCategory, decimal>
    {
        { VatCategory.Standard, 0.16m },
        { VatCategory.ZeroRated, 0.00m },
        // Use 0.00m for exempt too; Product.GetVatAmount() treats exempt as no VAT
        { VatCategory.Exempt, 0.00m }
    };
}
