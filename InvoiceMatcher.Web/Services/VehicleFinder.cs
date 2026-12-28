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

        var last8Matches = vehicles.Where(v => v.Vin.EndsWith(reference)).ToList();
        if (reference.Length == 8 && last8Matches.Count > 0)
        {
            return new("Last 8 of VIN", last8Matches);
        }


        return new ("No match", []);
    }
}