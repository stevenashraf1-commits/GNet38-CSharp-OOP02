using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_06
{
    internal class InternationalShipment:Shipment
    {
        private string? destinationCountry;
        private decimal customFee;
        public string DestinationCountry
        {
            get { return destinationCountry!; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }
        }
        public decimal CustomFee
        {
            get { return customFee; }
            set
            {
                if (value > 0)
                {
                    customFee = value;
                }
            }
        }

        public InternationalShipment(string trackingCode, string description, double weight, decimal deliveryFee, 
            DeliveryAddress destination,string destinationCountry,decimal customFee)
           : base(trackingCode, description, weight, deliveryFee, destination)
        {
            this.destinationCountry = destinationCountry;
            this.customFee = customFee;
        }
        public override decimal EstimatedCost
        {
            get { return DeliveryFee + ((decimal)Weight * 5) + CustomFee; }
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Destination Country: {DestinationCountry}");
            Console.WriteLine($"Customs Fee: {CustomFee}");
            Console.WriteLine($"International Total: {EstimatedCost}");
        }
    }
}
