using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{

    public class ExpressShipment : Shipment
    {
        private decimal extraFee;

        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value >= 0)
                    extraFee = value;
                else
                    throw new ArgumentException(
                        "ExtraFee cannot be negative.");
            }
        }

        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;
            }
        }

        protected override string ShipmentType
        {
            get { return "Express Shipment"; }
        }

        protected override void PrintAdditionalDetails()
        {
            Console.WriteLine($"Extra Fee      : {ExtraFee} EGP");
        }
    }
}