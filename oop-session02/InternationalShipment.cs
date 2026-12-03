using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{

    public class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;

        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
                else
                    throw new ArgumentException(
                        "DestinationCountry cannot be empty.");
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value >= 0)
                    customsFee = value;
                else
                    throw new ArgumentException(
                        "CustomsFee cannot be negative.");
            }
        }

        public InternationalShipment(string trackingCode, string description,decimal weight, decimal deliveryFee,  DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee) : base( trackingCode, description, weight,deliveryFee,destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        }

        protected override string ShipmentType
        {
            get { return "International Shipment"; }
        }

        protected override void PrintAdditionalDetails()
        {
            Console.WriteLine(
                $"Destination Country: {DestinationCountry}");

            Console.WriteLine($"Customs Fee    : {CustomsFee} EGP");
        }
    }

}
