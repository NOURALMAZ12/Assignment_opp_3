using System;

// =====================================================
// Q5 - Class Relationships
// Aggregation: Driver
// =====================================================

public class Driver
{
    public int DriverId { get; }
    public string FullName { get; }
    public string PhoneNumber { get; }

    public Driver(int id, string name, string phone)
    {
        DriverId = id;
        FullName = name;
        PhoneNumber = phone;
    }
}


// Composition: DeliveryAddress

public class DeliveryAddress
{
    public string City { get; set; }
    public string Country { get; set; }

    public DeliveryAddress(string city, string country)
    {
        City = city;
        Country = country;
    }
}


// =====================================================
// Q1 - Update Shipment Class
// Virtual Methods + Method Overloading
// =====================================================

public class Shipment
{
    public string TrackingCode { get; }
    public string Description { get; }
    public decimal Weight { get; private set; }
    public decimal DeliveryFee { get; }
    public DeliveryAddress Address { get; }

    public Shipment(
        string code,
        string description,
        decimal weight,
        decimal fee,
        string city,
        string country)
    {
        if (string.IsNullOrWhiteSpace(code))
            throw new ArgumentException("Tracking code is required");

        if (string.IsNullOrWhiteSpace(description))
            throw new ArgumentException("Description is required");

        if (fee < 0)
            throw new ArgumentException("Fee cannot be negative");

        TrackingCode = code;
        Description = description;
        DeliveryFee = fee;

        UpdateWeight(weight);

        // Composition
        Address = new DeliveryAddress(city, country);
    }

    // Virtual Property

    public virtual decimal EstimatedCost => DeliveryFee + Weight * 5;

    // Virtual Method

    public virtual void PrintShipment()
    {
        Console.WriteLine($"Tracking Code : {TrackingCode}");
        Console.WriteLine($"Description   : {Description}");
        Console.WriteLine($"Weight        : {Weight:0.##} KG");
        Console.WriteLine($"Delivery Fee  : {DeliveryFee:0.##} EGP");
    }

    protected void PrintCost()
    {
        Console.WriteLine($"Estimated Cost: {EstimatedCost:0.##} EGP");
    }

    // Overload 1

    public void UpdateWeight(decimal newWeight)
    {
        if (newWeight <= 0)
            throw new ArgumentException("Weight must be positive");

        Weight = newWeight;
    }

    // Overload 2

    public void UpdateWeight(decimal newWeight, decimal packingWeight)
    {
        if (packingWeight < 0)
            throw new ArgumentException("Packing weight cannot be negative");

        UpdateWeight(newWeight + packingWeight);
    }
}


// =====================================================
// Q2, Q3, Q4 - Constructor Chaining and Overriding
// StandardShipment
// =====================================================

public class StandardShipment : Shipment
{
    public StandardShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        string city,
        string country)
        : base(code, desc, weight, fee, city, country)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Standard Shipment\n");

        base.PrintShipment();

        PrintCost();
    }
}


// =====================================================
// Q2, Q3, Q4 - ExpressShipment
// =====================================================

public class ExpressShipment : Shipment
{
    public decimal ExtraFee { get; }

    public ExpressShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        string city,
        string country,
        decimal extraFee)
        : base(code, desc, weight, fee, city, country)
    {
        ExtraFee = extraFee;
    }

    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5 + ExtraFee;

    public override void PrintShipment()
    {
        Console.WriteLine("Express Shipment\n");

        base.PrintShipment();

        Console.WriteLine($"Extra Fee     : {ExtraFee:0.##} EGP");

        PrintCost();
    }
}


// =====================================================
// Q9 - Sealed Method
// InternationalShipment
// =====================================================

public class InternationalShipment : Shipment
{
    public decimal CustomsFee { get; }

    public InternationalShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        string city,
        string country,
        decimal customsFee)
        : base(code, desc, weight, fee, city, country)
    {
        CustomsFee = customsFee;
    }

    public override decimal EstimatedCost =>
        DeliveryFee + Weight * 5 + CustomsFee;

    public override void PrintShipment()
    {
        Console.WriteLine("International Shipment\n");

        base.PrintShipment();

        Console.WriteLine($"Destination Country : {Address.Country}");

        Console.WriteLine($"Customs Fee   : {CustomsFee:0.##} EGP");

        PrintCost();
    }

    // Virtual Method

    public virtual void GenerateCustomsReport()
    {
        Console.WriteLine($"Customs report for {TrackingCode}");
    }
}


// Priority International Shipment

public class PriorityInternationalShipment : InternationalShipment
{
    public PriorityInternationalShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        string city,
        string country,
        decimal customsFee)
        : base(code, desc, weight, fee, city, country)
    {
    }

    // Sealed Override

    public sealed override void GenerateCustomsReport()
    {
        Console.WriteLine($"PRIORITY customs report for {TrackingCode}");
    }
}


// =====================================================
// Q8 - Sealed Class
// =====================================================

public sealed class CompletedShipment : Shipment
{
    public CompletedShipment(
        string code,
        string desc,
        decimal weight,
        decimal fee,
        string city,
        string country)
        : base(code, desc, weight, fee, city, country)
    {
    }

    public override void PrintShipment()
    {
        Console.WriteLine("Completed Shipment\n");

        base.PrintShipment();

        PrintCost();
    }
}


// =====================================================
// Q6 - Update DeliveryCenter
// Array + Indexers + Add + Remove
// =====================================================

public class DeliveryCenter
{
    private readonly Shipment?[] shipments = new Shipment?[10];

    // Aggregation

    public Driver? Driver { get; set; }

    // Indexer using index

    public Shipment? this[int index] =>
        index >= 0 && index < shipments.Length
            ? shipments[index]
            : null;

    // Indexer using tracking code

    public Shipment? this[string code] =>
        Array.Find(shipments, s => s?.TrackingCode == code);

    // Add Shipment

    public bool AddShipment(Shipment shipment)
    {
        int free = Array.IndexOf(shipments, null);

        if (free == -1)
            return false;

        shipments[free] = shipment;

        return true;
    }

    // Remove Shipment

    public bool RemoveShipment(string code)
    {
        int i = Array.FindIndex(
            shipments,
            s => s?.TrackingCode == code);

        if (i == -1)
            return false;

        shipments[i] = null;

        return true;
    }

    // Print All Shipments

    public void PrintAllShipments()
    {
        foreach (var shipment in shipments)
        {
            if (shipment is null)
                continue;

            // Dynamic Binding

            shipment.PrintShipment();

            Console.WriteLine(
                "\n------------------------------------------\n");
        }
    }
}


// =====================================================
// Q7 - DeliveryHelper
// =====================================================

public static class DeliveryHelper
{
    public static void PrintShipmentDetails(Shipment shipment)
    {
        shipment.PrintShipment();
    }
}


// =====================================================
// Q10 - Main Method
// =====================================================

class Program
{
    const string Line = "==========================================";

    static void Main()
    {
        // a - Create Driver

        var driver = new Driver(
            1,
            "Ahmed Mohamed",
            "01000000000");


        // b - Create DeliveryCenter

        var center = new DeliveryCenter();


        // c - Assign Driver to DeliveryCenter

        center.Driver = driver;


        // d - Create StandardShipment

        var s1 = new StandardShipment(
            "SH001",
            "Laptop",
            3,
            80,
            "Cairo",
            "Egypt");


        // e - Create ExpressShipment

        var s2 = new ExpressShipment(
            "SH002",
            "Mobile Phone",
            2,
            60,
            "Giza",
            "Egypt",
            30);


        // f - Create InternationalShipment

        var s3 = new InternationalShipment(
            "SH003",
            "Television",
            8,
            120,
            "Berlin",
            "Germany",
            100);


        // g - Add Shipments to DeliveryCenter

        center.AddShipment(s1);
        center.AddShipment(s2);
        center.AddShipment(s3);


        // h - Print All Shipments

        Console.WriteLine($"{Line}\nDelivery Center\n{Line}\n");

        Console.WriteLine($"Driver : {center.Driver.FullName}\n");

        Console.WriteLine("------------------------------------------\n");

        center.PrintAllShipments();


        // i - Print Using DeliveryHelper

        Console.WriteLine(
            $"{Line}\nPrinting Using DeliveryHelper...\n");

        foreach (Shipment s in new Shipment[] { s1, s2, s3 })
        {
            DeliveryHelper.PrintShipmentDetails(s);

            string name = s.GetType().Name.Replace(
                "Shipment",
                " Shipment");

            Console.WriteLine($"{name} Printed Successfully.\n");
        }


        // j - Update Weight

        Console.WriteLine($"{Line}\nUpdating Weight...\n");

        Console.WriteLine($"Original Weight : {s1.Weight:0.##} KG");

        s1.UpdateWeight(5);

        Console.WriteLine($"Updated Weight : {s1.Weight:0.##} KG");

        s1.UpdateWeight(5, 0.5m);

        Console.WriteLine(
            $"Updated Weight After Packing : {s1.Weight:0.##} KG");


        // k - Print Using Shipment Array

        Console.WriteLine(
            $"{Line}\nPrinting Using Shipment[]...\n");

        Shipment[] mixed = { s1, s2, s3 };

        foreach (var s in mixed)
        {
            s.PrintShipment();

            Console.WriteLine();
        }


        // l - Sealed Demo

        Console.WriteLine($"{Line}\nSealed Demo\n");

        new CompletedShipment(
            "SH004",
            "Books",
            1,
            40,
            "Cairo",
            "Egypt").PrintShipment();

        new PriorityInternationalShipment(
            "SH005",
            "Camera",
            2,
            150,
            "Paris",
            "France",
            90).GenerateCustomsReport();
    }
}