using InvoiceMatcher.Web.Models;

namespace InvoiceMatcher.Web.Services;

public record VehicleSearchResult(string Method, List<Vehicle> Vehicles);

public class VehicleFinder
{
    public VehicleSearchResult Find(Invoice invoice, List<Vehicle> vehicles)
    {
        var reference = invoice.VehicleReference?.ToUpper() ?? "";
        var exactMatches = vehicles.Where(v => v.Vin == reference || v.StockNumber == reference).ToList();
        if (exactMatches.Count > 0)
        {
            return new("Exact VIN or stock number", exactMatches);
        }
        return new ("No match", []);
    }
}