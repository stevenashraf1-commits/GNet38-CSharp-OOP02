using System;

namespace AssignmentC_06
{
    class Program
    {
        static string ReadString(string message)
        {
            string value;

            do
            {
                Console.Write(message);
                value = Console.ReadLine() ?? "";

                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Invalid input. Try again.");

            } while (string.IsNullOrWhiteSpace(value));

            return value;
        }

        static decimal ReadDecimal(string message, decimal minimum)
        {
            decimal value;

            while (true)
            {
                Console.Write(message);

                if (decimal.TryParse(Console.ReadLine(), out value)
                    && value >= minimum)
                {
                    return value;
                }

                Console.WriteLine("Invalid number. Try again.");
            }
        }

        static int ReadInt(string message)
        {
            int value;

            while (true)
            {
                Console.Write(message);

                if (int.TryParse(Console.ReadLine(), out value))
                    return value;

                Console.WriteLine("Invalid number. Try again.");
            }
        }

        static DeliveryAddress ReadAddress()
        {
            Console.WriteLine("\nEnter Destination Address:");

            string city = ReadString("City: ");
            string street = ReadString("Street: ");
            int building = ReadInt("Building Number: ");

            return new DeliveryAddress(city, street, building);
        }

        static void Main(string[] args)
        {
            // 1. Create a DeliveryCenter
            // 2. Read the center name

            Console.Write("Enter Delivery Center Name: ");
            string centerName = ReadString("");

            DeliveryCenter center = new DeliveryCenter(centerName);

            // 3. Create StandardShipment
            Console.WriteLine("\n=== Standard Shipment ===");

            string tracking1 = ReadString("Tracking Code: ");
            string description1 = ReadString("Description: ");
            decimal weight1 = ReadDecimal("Weight: ", 0.01m);
            decimal fee1 = ReadDecimal("Delivery Fee: ", 0.01m);
            DeliveryAddress address1 = ReadAddress();

            StandardShipment standard = new StandardShipment(
                tracking1,
                description1,
                (double)weight1,
                fee1,
                address1
            );

            // 4. Create ExpressShipment
            Console.WriteLine("\n=== Express Shipment ===");

            string tracking2 = ReadString("Tracking Code: ");
            string description2 = ReadString("Description: ");
            decimal weight2 = ReadDecimal("Weight: ", 0.01m);
            decimal fee2 = ReadDecimal("Delivery Fee: ", 0.01m);
            DeliveryAddress address2 = ReadAddress();
            decimal extraFee = ReadDecimal("Extra Fee: ", 0);

            ExpressShipment express = new ExpressShipment(
                tracking2,
                description2,
                (double)weight2,
                fee2,
                address2,
                extraFee
            );

            // 5. Create InternationalShipment
            Console.WriteLine("\n=== International Shipment ===");

            string tracking3 = ReadString("Tracking Code: ");
            string description3 = ReadString("Description: ");
            decimal weight3 = ReadDecimal("Weight: ", 0.01m);
            decimal fee3 = ReadDecimal("Delivery Fee: ", 0.01m);
            DeliveryAddress address3 = ReadAddress();
            string country = ReadString("Destination Country: ");
            decimal customsFee = ReadDecimal("Customs Fee: ", 0);

            InternationalShipment international =
                new InternationalShipment(
                    tracking3,
                    description3,
                    (double)weight3,
                    fee3,
                    address3,
                    country,
                    customsFee
                );

            // 6. All shipment data has been read above.

            // 7. Add shipments to DeliveryCenter

            Console.WriteLine("\n=== Adding Shipments ===");

            if (center.AddShipment(standard))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(express))
                Console.WriteLine("Shipment Added Successfully.");

            if (center.AddShipment(international))
                Console.WriteLine("Shipment Added Successfully.");

            // 8. Print all shipments

            Console.WriteLine("\n================================");
            Console.WriteLine("Delivery Center: " + center.CenterName);
            Console.WriteLine("================================");

            center.DisplayShipments() ;

            // 9. Search using tracking code indexer

            Console.WriteLine("\n=== Search Shipment ===");

            string searchCode = ReadString(
                "Enter Tracking Code to Search: ");

            Shipment? found = center[searchCode];

            if (found != null)
            {
                Console.WriteLine("\nShipment Found:");
                found.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment Not Found.");
            }

            // 10. Remove shipment using tracking code

            Console.WriteLine("\n=== Remove Shipment ===");

            string removeCode = ReadString(
                "Enter Tracking Code to Remove: ");

            bool removed = center.RemoveShipment(removeCode);

            if (removed)
                Console.WriteLine("Shipment Removed Successfully.");
            else
                Console.WriteLine("Shipment Not Found.");

            // 11. Print remaining shipments

            Console.WriteLine("\n================================");
            Console.WriteLine("Remaining Shipments");
            Console.WriteLine("================================");

            center.DisplayShipments();

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}

