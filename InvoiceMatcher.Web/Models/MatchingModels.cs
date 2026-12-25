namespace InvoiceMatcher.Web.Models;

public class Vehicle
{
    public int Id { get; set; }
    public string Vin { get; set; } = "";
    public string StockNumber { get; set; } = "";
    public int Year { get; set; }
    public string Make { get; set; } = "";
    public string Model { get; set; } = "";
    public List<RepairOrder> RepairOrders { get; set; } = [];
}

public class RepairOrder
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public int VehicleId { get; set; }
    public string Description { get; set; } = "";
    public decimal ExpectedCost { get; set; }
}

public class Invoice
{
    public int Id { get; set; }
    public string Number { get; set; } = "";
    public string VendorName { get; set; } = "";
    public string? VehicleReference { get; set; } // full VIN, partial VIN or stock number
    public int? Year { get; set; }
    public string? Make { get; set; }
    public string? Model { get; set; }
    public string Description { get; set; } = "";
    public decimal Amount { get; set; }
}