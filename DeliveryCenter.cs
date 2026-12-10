using System;
using System.Collections.Generic;
using System.Text;

namespace AssignmentC_06
{
    internal class DeliveryCenter
    {
        public string? CenterName { get; set; }
        private Shipment?[] shipments = new Shipment?[20];
        private int count = 0;

        public DeliveryCenter(string centername)
        {
            CenterName = centername;
        }
        public Shipment? this[int index]
        {
            get
            {
                if (index >= 0 && index < count)
                    return shipments[index];

                return null;
            }
            set
            {
                if (index >= 0 && index < count && value != null)
                    shipments[index] = value;
            }
        }

        public Shipment? this[string trackingCode]
        {
            get
            {
                for(int i = 0; i < count; i++)
                {
                    if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                    {
                        return shipments[i];
                    }
                }

                return null;
            }
        }
        public bool AddShipment(Shipment shipment)
        {
            if(count >=20 || shipment==null)
            {
                return false;
            }
            shipments[count] = shipment;
            count++;
            return true;
        }
        public bool RemoveShipment(String trackingCode)
        {
            for(int i=0;i< count; i++)
            {
                if (shipments[i] != null && shipments[i]!.TrackingCode == trackingCode)
                {
                    for(int j = 0; j < count; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }
                    shipments[count - 1] = null;
                    count--;
                    return true;
                }
            }
            return false;
        }
        public void DisplayShipments()
        {
            Console.WriteLine($"\nDelivery Center: {CenterName}");

            if (count == 0)
            {
                Console.WriteLine("No shipments available.");
                return;
            }

            for (int i = 0; i < count; i++)
            {
                shipments[i]!.PrintShipment();
            }
        }

    }
}
