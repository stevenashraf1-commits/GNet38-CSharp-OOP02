using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_06
{
    internal class Shipment
    {
        
        private string? description;
        private double weight;
        private decimal deliveryFee;

        public string? TrackingCode
        {
            get;
        }
        public string Description
        {
            get { return description!; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public double Weight
        {
            get { return weight; }
            set
            {
                if (value >= 0)
                {
                    weight = value;
                }
            }
        }
        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            set
            {
                if (value >= 0)
                {
                    deliveryFee = value;
                }
            }
        }
        public DeliveryAddress Destination { get; set; }

        public virtual decimal EstimatedCost
        {
            get { return deliveryFee * ((decimal)weight * 5); }
        }
        public Shipment(string trackingCode)
       : this(
           trackingCode,
           "Unknown",
           1,
           50,
           new DeliveryAddress("Unknown", "Unknown", 0))
        {
        }
        public Shipment( string trackingCode,string description,double weight,decimal deliveryFee,DeliveryAddress destination)
        {
            trackingCode = string.IsNullOrWhiteSpace(trackingCode) ? "Unknown" : trackingCode;
            this.description = "unknown";
            this.weight = 1;
            this.deliveryFee = 50;

            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;

            Destination = destination;
        }
        public void UpdatedFee(decimal newFee)
        {
            if (newFee > 0)
            {
                deliveryFee = newFee;
            }
        }
        public virtual void PrintShipment()
        {
            Console.WriteLine("----------------------------");
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {Weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
    }
}

