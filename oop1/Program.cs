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
                center[i]?.PrintShipment();
            }

            Console.Write("\nEnter a tracking code to search: ");
            string searchTrackingCode = Console.ReadLine() ?? string.Empty;

            Shipment? foundShipment = center[searchTrackingCode];

            if (foundShipment != null && !string.IsNullOrWhiteSpace(foundShipment.TrackingCode))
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

            // 1 & 2. Create DeliveryCenter and read its name from the user
            Console.Write("\nEnter Delivery Center Name: ");
            string centerName = Console.ReadLine() ?? string.Empty;
            DeliveryCenter center1 = new DeliveryCenter(centerName);

            // 3 & 6. Create StandardShipment and read its data from the user
            Console.WriteLine("\n--- Enter Standard Shipment Details ---");
            StandardShipment standardShipment = ReadStandardShipment();

            // 4 & 6. Create ExpressShipment and read its data from the user
            Console.WriteLine("\n--- Enter Express Shipment Details ---");
            ExpressShipment expressShipment = ReadExpressShipment();

            // 5 & 6. Create InternationalShipment and read its data from the user
            Console.WriteLine("\n--- Enter International Shipment Details ---");
            InternationalShipment internationalShipment = ReadInternationalShipment();

            // 7. Add the shipments to the delivery center
            center1.AddShipment(standardShipment);
            center1.AddShipment(expressShipment);
            center1.AddShipment(internationalShipment);

            // 8. Print all shipments
            center1.PrintAllShipments();

            // 9. Search for a shipment using the existing tracking code indexer
            Console.Write("\nEnter tracking code to search: ");
            string searchCode = Console.ReadLine() ?? string.Empty;
            Shipment? foundShipment1 = center1[searchCode];

            if (foundShipment1 != null)
            {
                Console.WriteLine("\n=== Shipment Found ===");
                foundShipment1.PrintShipment();
            }
            else
            {
                Console.WriteLine("Shipment not found.");
            }

            // 10. Remove one shipment using its tracking code
            Console.Write("\nEnter tracking code to remove: ");
            string removeCode = Console.ReadLine() ?? string.Empty;
            bool isRemoved = center1.RemoveShipment(removeCode);
            Console.WriteLine(isRemoved ? "Shipment removed successfully." : "Shipment not found to remove.");

            // 11. Print the remaining shipments
            center1.PrintAllShipments();

            #region Assignment 03 - 10 Main() Checklist (a - l)
            Console.WriteLine("\n================ Assignment 03 Checklist Demo ================");

            // a. Create a Driver.
            Driver driver = new Driver(101, "Karim Hassan", "01098765432");

            // b. Create a DeliveryCenter.
            DeliveryCenter oop3Center = new DeliveryCenter("Mansoura Hub");

            // c. Assign the Driver to the DeliveryCenter.
            oop3Center.Driver = driver;
            Console.WriteLine($"Assigned {oop3Center.Driver} to {oop3Center.CenterName}");

            DeliveryAddress addrStandard = new DeliveryAddress("Mansoura", "Mashaya", 12);
            DeliveryAddress addrExpress = new DeliveryAddress("Cairo", "Tahrir", 8);
            DeliveryAddress addrInternational = new DeliveryAddress("Riyadh", "King Fahd Rd", 24);

            // d. Create one StandardShipment.
            StandardShipment stdDemo = new StandardShipment("STD-201", "Books Box", 2m, 50m, addrStandard);

            // e. Create one ExpressShipment.
            ExpressShipment expDemo = new ExpressShipment("EXP-202", "Smartwatch", 1m, 70m, addrExpress, 35m);

            // f. Create one InternationalShipment.
            InternationalShipment intlDemo = new InternationalShipment("INT-203", "Camera Lens", 1.5m, 100m, addrInternational, "Saudi Arabia", 140m);

            // g. Add all shipments to the DeliveryCenter.
            oop3Center.AddShipment(stdDemo);
            oop3Center.AddShipment(expDemo);
            oop3Center.AddShipment(intlDemo);

            // h. Print all shipments using PrintAllShipments().
            Console.WriteLine("\n--- h. PrintAllShipments() ---");
            oop3Center.PrintAllShipments();

            // i. Call DeliveryHelper.PrintShipmentDetails() for each shipment.
            Console.WriteLine("--- i. Delivery_Helper.PrintShipmentDetails() ---");
            DeliveryHelper.PrintShipmentDetails(stdDemo);
            Console.WriteLine("------------------------------");
            DeliveryHelper.PrintShipmentDetails(expDemo);
            Console.WriteLine("------------------------------");
            DeliveryHelper.PrintShipmentDetails(intlDemo);
            Console.WriteLine("------------------------------");

            // j. Demonstrate both versions of UpdateWeight().
            Console.WriteLine("--- j. UpdateWeight() Overloads ---");
            stdDemo.UpdateWeight(4m);
            Console.WriteLine($"Standard updated weight (single arg): {stdDemo.Weight}");

            expDemo.UpdateWeight(3m, 0.75m);
            Console.WriteLine($"Express updated weight (with packingWeight): {expDemo.Weight}");

            // k. Build a Shipment[] holding mixed types and print all of them in a loop.
            Console.WriteLine("\n--- k. Mixed Shipment[] Loop ---");
            PriorityInternationalShipment priorityIntlDemo = new PriorityInternationalShipment(
                "PRI-204", "Medical Sensor", 2m, 120m, addrInternational, "UAE", 180m);

            Shipment[] mixedShipments = { stdDemo, expDemo, intlDemo, priorityIntlDemo };
            foreach (Shipment item in mixedShipments)
            {
                item.PrintShipment();
                Console.WriteLine("------------------------------");
            }

            // l. Demonstrate the sealed class and sealed method (comments or code).
            Console.WriteLine("--- l. Sealed Class & Sealed Method ---");
            CompletedShipment completedDemo = new CompletedShipment(
                "CMP-205", "Signed Contract", 0.5m, 40m, addrStandard);
            completedDemo.PrintShipment();

            // Calling sealed override method in PriorityInternationalShipment:
            priorityIntlDemo.GenerateCustomsReport();

            // Notes:
            // - CompletedShipment is marked 'sealed', so no class can inherit from it.
            // - PriorityInternationalShipment.GenerateCustomsReport() is marked 'sealed override',
            //   so no subclass inheriting from PriorityInternationalShipment can override GenerateCustomsReport() again.
            #endregion
        }

        private static (string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress address) ReadCommonShipmentData()
        {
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
            return (trackingCode, description, weight, deliveryFee, address);
        }

        private static StandardShipment ReadStandardShipment()
        {
            var data = ReadCommonShipmentData();
            return new StandardShipment(
                data.trackingCode,
                data.description,
                data.weight,
                data.deliveryFee,
                data.address);
        }

        private static ExpressShipment ReadExpressShipment()
        {
            var data = ReadCommonShipmentData();

            Console.Write("Extra Fee: ");
            decimal extraFee = decimal.TryParse(Console.ReadLine(), out decimal ef) ? ef : 0m;

            return new ExpressShipment(
                data.trackingCode,
                data.description,
                data.weight,
                data.deliveryFee,
                data.address,
                extraFee);
        }

        private static InternationalShipment ReadInternationalShipment()
        {
            var data = ReadCommonShipmentData();

            Console.Write("Destination Country: ");
            string country = Console.ReadLine() ?? string.Empty;

            Console.Write("Customs Fee: ");
            decimal customsFee = decimal.TryParse(Console.ReadLine(), out decimal cf) ? cf : 0m;

            return new InternationalShipment(
                data.trackingCode,
                data.description,
                data.weight,
                data.deliveryFee,
                data.address,
                country,
                customsFee);
        }
        //
        #region Theoritical oop2
        // ==================== Question 1 ====================
        // a) What is the difference between a class and a struct?
        // - A class is a reference type stored on the heap (with a reference on the stack),
        //   supports inheritance and polymorphism, can have parameterless constructors and finalizers,
        //   and defaults to null.
        // - A struct is a value type stored inline (typically on the stack or inside a containing object),
        //   does not support inheritance (except implementing interfaces), and is copied by value
        //   on assignment or method call.

        // b) Why are classes more suitable than structs for large applications?
        // - Passing large structs by value copies all their fields, which hurts performance and memory.
        // - Classes pass only a reference, support inheritance hierarchies and polymorphism cleanly,
        //   and model complex entities and behaviors better in large codebases.

        // ==================== Question 2 ====================
        // Code in question:
        // public class Shipment { public string TrackingCode { get; set; } }
        // public class ExpressShipment : Shipment { public decimal ExtraFee { get; set; } }

        // a) Which class is the parent class?
        // - Shipment (the base class).

        // b) Which class is the child class?
        // - ExpressShipment (the derived class).

        // c) What members are inherited by ExpressShipment?
        // - The TrackingCode property (along with inherited System.Object members like ToString(), Equals(), etc.).

        // d) Why is inheritance better than duplicating the same code in multiple classes?
        // - It promotes code reusability, avoids duplicate logic, centralizes maintenance/bug fixes
        //   in one place, and enables polymorphism so derived types can be used through a base type.
        #endregion
        #region oop3 
        // ============================================================================
        // Part 01 — Theoretical Questions
        // ============================================================================

        // Q1 Overloading, Overriding, and Binding
        //
        // a) Difference between Method Overloading and Method Overriding:
        // - Method Overloading happens within the same class (or across inherited members with different signatures).
        //   Methods share the same name but have different parameter lists (different number, types, or order of parameters).
        //   It is resolved at compile time (static binding).
        // - Method Overriding happens between a base class and a derived class.
        //   A derived class provides a new implementation for a virtual or abstract method from the base class with the
        //   same name, same parameters, and a compatible return type, using the 'override' keyword.
        //   It is resolved at runtime (dynamic binding) when called through a base-class reference.
        //
        // b) Difference between Static Binding and Dynamic Binding:
        // - Static Binding (Early Binding): The compiler determines which method or member is invoked at compile time
        //   based on the declared type of the reference/variable and the argument types (e.g., overloaded methods,
        //   non-virtual methods, and static methods).
        // - Dynamic Binding (Late Binding): The CLR determines which overridden method implementation runs at runtime
        //   based on the actual runtime type of the object, even when referenced via a base class type (requires
        //   virtual/abstract + override in C#).

        // Q2 Sealed Classes and Methods
        //
        // a) Purpose of the 'sealed' keyword when applied to a class:
        // - It prevents any other class from inheriting from that class. It is used when a class's behavior is complete
        //   and should not be extended via inheritance.
        //
        // b) Difference between a sealed class and a sealed method:
        // - A sealed class blocks all inheritance from that class entirely.
        // - A sealed method ('sealed override') is applied to an overridden method inside a derived class to stop
        //   further overriding of that specific method in any future subclasses, while still allowing inheritance of the class.
        //
        // c) Can a sealed method be overridden? Why?
        // - No. Marking an override method as 'sealed' closes the override chain for that member, so any further
        //   derived class attempting to override it causes a compile-time error.
        #endregion
    }
}