using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{ 

public struct DeliveryAddress
{
    private string City;
    private string Street;
    private int BuildingNumber;

    public DeliveryAddress(string city, string street, int buildingNumber)
    {
        City = city;
        Street = street;
        BuildingNumber = buildingNumber;
    }

    public string GetFullAddress()
    {
        return $"{BuildingNumber}, {Street}, {City}";
    }
} 
}
