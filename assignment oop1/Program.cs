using System;
namespace assignment_oop1
{




    public struct DeliveryAddress
{
    public string City;
    public string Street;
    public int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return BuildingNumber + " " + Street + ", " + City;
    }
}

class Program
{
    static void Main(string[] args)
    {
        DeliveryAddress address1 = new DeliveryAddress(
            "Cairo", "Tahrir Street", 15);

        DeliveryAddress address2 = address1;

        address2.City = "Giza";
        address2.Street = "Pyramids Street";
        address2.BuildingNumber = 20;

        Console.WriteLine("Original Address:");
        Console.WriteLine(address1.GetFullAddress());

        Console.WriteLine("Copied Address:");
        Console.WriteLine(address2.GetFullAddress());
    }
}
}
