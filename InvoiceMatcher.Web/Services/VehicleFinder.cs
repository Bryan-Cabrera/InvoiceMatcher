using InvoiceMatcher.Web.Models;

namespace InvoiceMatcher.Web.Services;

public record VehicleSearchResult(string Method, List<Vehicle> Vehicles);

public class VehicleFinder
{
    public VehicleSearchResult Find(Invoice invoice, List<Vehicle> vehicles)
    {
        var reference = invoice.VehicleReference?.ToUpper() ?? "";
        return new ("No match", []);
    }
}