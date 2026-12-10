using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_06
{
    internal class ExpressShipment:Shipment
    {
        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                {
                    extraFee = value;
                }
            }
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingcode,string description, double weight ,decimal deliveryFee, DeliveryAddress destination,decimal extraFee)
       : base(trackingcode, description, weight, deliveryFee, destination)
        {
            this.extraFee = extraFee;

        }

    }
}
