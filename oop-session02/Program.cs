
using System;
using System.Numerics;
using static System.Net.Mime.MediaTypeNames;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop_session02
{
    internal class Program
    {
        #region Q1
        // a) What is the difference between a class and a struct?
        // A class is a reference type, while a struct is a value type.
        //Classes are stored as references, while structs are copied by value.
        //Classes support inheritance, while structs do not support class inheritance.
        /// /Why are classes more suitable than structs for large applications?


        ///Classes are more suitable because they support inheritance,
        ///  polymorphism, and reference sharing.They also make it easier to organize and maintain complex application
        #endregion
        #region Q2

        //a) Which class is the parent class?

        //Shipment

        //b) Which class is the child class?

        //ExpressShipment

        //c) What members are inherited by ExpressShipment?

        //The TrackingCode property is inherited from the Shipment class.

        //d) Why is inheritance better than duplicating the same code in multiple classes?

        //Inheritance promotes code reusability, reduces code duplication, and makes the application easier to maintain.
        #endregion
        


        // Read String
        static string ReadString(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine() ?? "";
            }
            while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        // Read Positive Decimal
        static decimal ReadPositiveDecimal(string message)
        {
            decimal value;

            do
            {
                Console.Write(message);

                if (!decimal.TryParse(Console.ReadLine(), out value))
                    value = 0;

            } while (value <= 0);

            return value;
        }

        // Read Non Negative Decimal
        static decimal ReadNonNegativeDecimal(string message)
        {
            decimal value;

            do
            {
                Console.Write(message);

                if (!decimal.TryParse(Console.ReadLine(), out value))
                    value = -1;

            } while (value < 0);

            return value;
        }

        // Read Address
        static DeliveryAddress ReadAddress()
        {
            string city = ReadString("Enter City: ");
            string street = ReadString("Enter Street: ");

            int buildingNumber;

            do
            {
                Console.Write("Enter Building Number: ");

                if (!int.TryParse(Console.ReadLine(), out buildingNumber))
                    buildingNumber = 0;

            } while (buildingNumber <= 0);

            return new DeliveryAddress(
                city,
                street,
                buildingNumber);
        }

        // Main Method
        static void Main(string[] args)
        {
            // Create Delivery Center
            string centerName = ReadString(
                "Enter Delivery Center Name: ");

            DeliveryCenter center =
                new DeliveryCenter(centerName);

            // Standard Shipment
            Console.WriteLine("\n=== Standard Shipment ===");

            string standardCode = ReadString("Enter Tracking Code: ");
            string standardDescription = ReadString("Enter Description: ");
            decimal standardWeight = ReadPositiveDecimal("Enter Weight: ");
            decimal standardFee = ReadPositiveDecimal("Enter Delivery Fee: ");
            DeliveryAddress standardAddress = ReadAddress();

            StandardShipment standard = new StandardShipment(
                standardCode,
                standardDescription,
                standardWeight,
                standardFee,
                standardAddress);

            // Express Shipment
            Console.WriteLine("\n=== Express Shipment ===");

            string expressCode = ReadString("Enter Tracking Code: ");
            string expressDescription = ReadString("Enter Description: ");
            decimal expressWeight = ReadPositiveDecimal("Enter Weight: ");
            decimal expressFee = ReadPositiveDecimal("Enter Delivery Fee: ");
            DeliveryAddress expressAddress = ReadAddress();
            decimal extraFee = ReadNonNegativeDecimal("Enter Extra Fee: ");

            ExpressShipment express = new ExpressShipment(
                expressCode,
                expressDescription,
                expressWeight,
                expressFee,
                expressAddress,
                extraFee);

            // International Shipment
            Console.WriteLine("\n=== International Shipment ===");

            string internationalCode = ReadString("Enter Tracking Code: ");
            string internationalDescription = ReadString("Enter Description: ");
            decimal internationalWeight = ReadPositiveDecimal("Enter Weight: ");
            decimal internationalFee = ReadPositiveDecimal("Enter Delivery Fee: ");
            DeliveryAddress internationalAddress = ReadAddress();

            string country = ReadString("Enter Destination Country: ");
            decimal customsFee = ReadNonNegativeDecimal("Enter Customs Fee: ");

            InternationalShipment international =
                new InternationalShipment(
                    internationalCode,
                    internationalDescription,
                    internationalWeight,
                    internationalFee,
                    internationalAddress,
                    country,
                    customsFee);

            // Add Shipments
            center.AddShipment(standard);
            center.AddShipment(express);
            center.AddShipment(international);

            // Print All Shipments
            center.PrintAllShipments();

            // Search Shipment
            Console.WriteLine("\n=== Search Shipment ===");

            string searchCode = ReadString(
                "Enter Tracking Code to Search: ");

            Shipment? searchedShipment = center[searchCode];

            if (searchedShipment != null)
            {
                Console.WriteLine("Shipment Found:");
                searchedShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // Remove Shipment
            Console.WriteLine("\n=== Remove Shipment ===");

            string removeCode = ReadString(
                "Enter Tracking Code to Remove: ");

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            // Print Remaining Shipments
            Console.WriteLine("\n=== Remaining Shipments ===");

            center.PrintAllShipments();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}
