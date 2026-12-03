using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{

    public class DeliveryCenter
    {
        public string CenterName { get; set; }

        private Shipment?[] shipments;

        public DeliveryCenter(string centerName)
        {
            CenterName = centerName;
            shipments = new Shipment?[20];
        }

        // Integer Indexer
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < shipments.Length)
                    return shipments[index];

                return null;
            }

            set
            {
                if (index >= 0 && index < shipments.Length)
                    shipments[index] = value;
            }
        }

        // String Indexer
        public Shipment? this[string trackingCode]
        {
            get
            {
                foreach (Shipment? shipment in shipments)
                {
                    if (shipment != null &&
                        shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }

                return null;
            }
        }

        // Add Shipment
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null)
                return false;

            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;

                    Console.WriteLine(
                        "Shipment Added Successfully.");

                    return true;
                }
            }

            Console.WriteLine("Delivery Center is Full.");
            return false;
        }

        // Remove Shipment
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] != null &&
                    shipments[i]!.TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipments.Length - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipments.Length - 1] = null;

                    return true;
                }
            }

            return false;
        }

        // Print All Shipments
        public void PrintAllShipments()
        {
            Console.WriteLine("\n================================");
            Console.WriteLine($"Delivery Center: {CenterName}");
            Console.WriteLine("================================");

            bool found = false;

            foreach (Shipment? shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    found = true;
                }
            }

            if (!found)
                Console.WriteLine("No Shipments Found.");
        }
    }

}
