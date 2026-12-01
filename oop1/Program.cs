using System.ComponentModel.DataAnnotations;
using System.Numerics;
using static System.Runtime.InteropServices.JavaScript.JSType;

namespace oop1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoritical questions
            //Q1.A
            //Because DeliveryAddress is a struct (a value type), copying it into another variable creates a separate copy of its data.

            // Modifying the copy does not affect the original variable; the original keeps its own values.
            //Q1.B 
            //            ecause Customer is a class (a reference type), copying it into another variable copies the reference pointing to the same object on the heap rather than creating a separate copy of the object.

            //Modifying the object through one variable is visible through the other variable as well because both reference the same underlying object
            //Q2.a :Exposed internal state(public fields): Exposing Description, Weight, and DeliveryFee directly as public fields allows external code to read and overwrite internal data freely without control or hiding implementation details.
            //Q2.b:Controlled access and information hiding: Keep backing fields private (e.g., _description, _weight, _deliveryFee) and expose controlled public properties (with private setters where external direct modification should be restricted).

//            Enforced validation in one place: Validate incoming values inside property setters(such as ensuring positive weights/ fees and non-empty descriptions), rejecting invalid inputs or keeping the previous valid state.

//Cleaner extensibility: Properties allow adding computed values or updating internal validation/calculation logic in a single place without breaking external callers.
            #endregion

            DeliveryCenter center = new DeliveryCenter();

            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"\n--- Enter Shipment #{i + 1} Details ---");

                Console.Write("Tracking Code: ");
                string trackingCode = Console.ReadLine() ?? string.Empty;

                Console.Write("Description: ");
                string description = Console.ReadLine() ?? string.Empty;

                Console.Write("Weight: ");
                decimal weight = decimal.TryParse(Console.ReadLine(), out decimal w) ? w : 1m;

                Console.Write("Delivery Fee: ");
                decimal deliveryFee = decimal.TryParse(Console.ReadLine(), out decimal fee) ? fee : 50m;

                Console.Write("City: ");
                string city = Console.ReadLine() ?? string.Empty;

                Console.Write("Street: ");
                string street = Console.ReadLine() ?? string.Empty;

                Console.Write("Building Number: ");
                int buildingNumber = int.TryParse(Console.ReadLine(), out int bNum) ? bNum : 0;

                DeliveryAddress address = new DeliveryAddress(city, street, buildingNumber);
                Shipment shipment = new Shipment(trackingCode, description, weight, deliveryFee, address);

                bool added = center.AddShipment(shipment);
                Console.WriteLine(added ? "Shipment added successfully." : "Delivery center is full.");
            }

            Console.WriteLine("\n=== All Stored Shipments (Integer Indexer) ===");
            for (int i = 0; i < 3; i++)
            {
                Console.WriteLine($"--- Shipment at index {i} ---");
                center[i].PrintShipment();
            }

            Console.Write("\nEnter a tracking code to search: ");
            string searchTrackingCode = Console.ReadLine() ?? string.Empty;

            Shipment foundShipment = center[searchTrackingCode];

            if (!string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
            {
                Console.WriteLine("\n=== Shipment Found ===");
                foundShipment.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found");
            }

            Console.WriteLine("\n=== DeliveryAddress Struct Copy Behavior ===");
            DeliveryAddress originalAddress = new DeliveryAddress("Mansoura", "El-Gomhoria St", 15);
            DeliveryAddress copiedAddress = originalAddress;

            copiedAddress.City = "Cairo";
            copiedAddress.BuildingNumber = 99;

            Console.WriteLine($"Original Address : {originalAddress.GetFullAddress()}");
            Console.WriteLine($"Copied Address   : {copiedAddress.GetFullAddress()}");
            

        }
    }
}
