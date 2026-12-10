using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_06
{
    internal class StandardShipment:Shipment
    {
        public StandardShipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
        }
    }
}
