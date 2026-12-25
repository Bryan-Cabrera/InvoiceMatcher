using InvoiceMatcher.Web.Models;
using InvoiceMatcher.Web.Services;

namespace InvoiceMatcher.Tests;

public class VehicleFinderTests
{
    // Fictional vehicles. The two Summits share the same last 5 characters.
    private readonly List<Vehicle> _vehicles =
    [
        new() { Vin = "TESTAAAA1R1234567", StockNumber = "ST100", Year = 2024, Make = "Northstar", Model = "Summit" },
        new() { Vin = "TESTBBBB2R9934567", StockNumber = "ST200", Year = 2024, Make = "Northstar", Model = "Summit" },
        new() { Vin = "TESTCCCC3P7654321", StockNumber = "ST300", Year = 2023, Make = "Keystone", Model = "Metro" }
    ];

    [Theory]
    [InlineData("TESTAAAA1R1234567", "Exact VIN or stock number", 1)]
    [InlineData("st300", "Exact VIN or stock number", 1)]
    [InlineData("R1234567", "Last 8 of VIN", 1)]
    [InlineData("X1234567", "Last 7 of VIN", 1)]
    [InlineData("34567", "Last 5 of VIN", 2)]
    [InlineData("00000", "No match", 0)]
    [InlineData(null, "No match", 0)]
    public void Find_UsesTheStrongestMatch(string? reference, string method, int count)
    {
        var invoice = new Invoice { VehicleReference = reference };

        var result = new VehicleFinder().Find(invoice, _vehicles);

        Assert.Equal(method, result.Method);
        Assert.Equal(count, result.Vehicles.Count);
    }

    [Fact]
    public void Find_UsesVehicleDetails_WhenVinIsMissing()
    {
        var invoice = new Invoice { Year = 2023, Make = "Keystone", Model = "Metro" };

        var result = new VehicleFinder().Find(invoice, _vehicles);

        Assert.Equal("Vehicle details", result.Method);
        Assert.Equal("ST300", Assert.Single(result.Vehicles).StockNumber);
    }
}