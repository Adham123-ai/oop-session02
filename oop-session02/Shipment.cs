using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{
    public class Shipment
    {
        private string trackingCode;
        private string description;
        private decimal weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    trackingCode = value;
            }
        }

        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }

        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public DeliveryAddress Destination
        {
            get { return destination; }
            set { destination = value; }
        }

        // Constructor Overloading
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m,
                new DeliveryAddress("", "", 0))
        {
        }

        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            this.trackingCode = "";
            this.description = "Unknown";
            this.weight = 1m;
            this.deliveryFee = 50m;
            this.destination = destination;

            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
        }

        public virtual decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                DeliveryFee = newFee;
        }

        protected virtual string ShipmentType
        {
            get { return "Shipment"; }
        }

        protected virtual void PrintAdditionalDetails()
        {
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"\n{ShipmentType}");
            Console.WriteLine("----------------------------------------");

            Console.WriteLine($"Tracking Code  : {TrackingCode}");
            Console.WriteLine($"Description    : {Description}");
            Console.WriteLine($"Weight         : {Weight} KG");
            Console.WriteLine($"Delivery Fee   : {DeliveryFee} EGP");

            PrintAdditionalDetails();

            Console.WriteLine($"Estimated Cost : {EstimatedCost} EGP");
            Console.WriteLine("----------------------------------------");
        }
    }
}