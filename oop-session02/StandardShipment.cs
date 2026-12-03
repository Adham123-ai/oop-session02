using System;
using System.Collections.Generic;
using System.Text;

namespace oop_session02
{

    public class StandardShipment : Shipment
    {
        public StandardShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
            : base(
                trackingCode,
                description,
                weight,
                deliveryFee,
                destination)
        {
        }

        protected override string ShipmentType
        {
            get { return "Standard Shipment"; }
        }
    }
}
