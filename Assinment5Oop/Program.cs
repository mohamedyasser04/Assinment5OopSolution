using Assinment5Oop.Models;

namespace Assinment5Oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region part 1 Q1 Object Copying
            //a) What happens when you assign one object variable to another object variable?
            /*
             When you assign one object variable to another, you are copying the reference (the memory address), not the actual data. 
               Both variables will point to the same object in memory (the Heap). 
             */

            //b) Does assigning one object to another create a new object? Explain.
            /*No. It does not create a new object. 
              It simply creates a new reference pointing to the existing object. 
               To create a new object with the same values, you must explicitly clone it or use a copy constructor.
             */

            //c) What is the difference between copying an object and copying its reference?
            /*Copying a reference just creates another variable pointing to the same memory location. 
               Copying an object creates a brand new instance in memory with its own independent data.
             */
            #endregion

            #region Q2 Shallow Copy vs Deep Copy
            //a) What is a Shallow Copy?
            /*A Shallow Copy creates a new object, but it copies the value types directly. 
               For reference types (like objects or lists inside the class), it only copies the references,
                meaning both the original and the copied object share the same nested objects.
             */
            //b) What is a Deep Copy?
            /*A Deep Copy creates a new object and recursively creates new copies of all reference types inside it. 
               The original object and the copied object are completely independent.
             */
            //c) What happens to reference-type members when a Shallow Copy is created?
            // The references are copied. Both the original and the copied object will point to the same memory locations for those reference-type members.

            //d) What happens to reference-type members when a Deep Copy is created?

            ///New instances of the reference-type members are created and copied.
            ///The original and the copied object will point to different memory locations, making them independent.

            //e) Give one situation where Deep Copy would be safer than Shallow Copy.

            //Deep Copy is safer when your class contains a list of items (like a list of packages inside a shipment),
            //and you want to modify the copied shipment's packages without accidentally modifying the original shipment's packages.
            #endregion

            #region Q3 Static Members
            //a) What is a static field, and how is it different from an instance field?
            /* A static field belongs to the class itself and is shared among all instances (objects). 
                 An instance field belongs to a specific object; each object gets its own separate copy.
             */

            //b) What is a static method? Can a static method directly access instance members?
            /* A static method belongs to the class, not to an object. No, it cannot directly access instance members 
                 (fields or methods) because it doesn't have a reference to a specific object (this).
             */

            //c) What is a static constructor, and when is it executed?
            /*A static constructor is used to initialize static fields. It is executed automatically only once, 
                before the first instance is created or any static member is referenced.
             */

            //d) What is a static class? Can you create an object from a static class?
            /*A static class is a class that can only contain static members and cannot be instantiated. 
               No, you cannot create an object (instance) from a static class. (e.g., Math class in C#).
             */
            #endregion

            #region Q4 Extension Methods
            //a) What is an Extension Method?

            /*An Extension Method is a special kind of static method that allows you to "add" new methods to
               an existing class (or struct) without modifying the original class, creating a derived class, or recompiling the original code.
            */

            //b) What keyword must be used in the first parameter of an extension method?

            //The this keyword.

            //c) Where must an extension method be declared?

            //It must be declared inside a static class, and the method itself must be static.

            //d) Can an extension method access private members of the class it extends?

            //No.It can only access the public (or internal, if in the same assembly) members of the extended class.
            #endregion

            #region Q5 Partial Classes and Partial Methods
            //a) What is a Partial Class?

            //A Partial Class is a feature that allows splitting the definition of a single class across multiple files.
            //At compile-time, the compiler combines all these parts into a single class.

            //b) Why would a developer split one class into multiple files?
            /* Team Collaboration: To allow multiple developers to work on the same class simultaneously without conflicting.
	         * Separating Auto-generated Code: To keep automatically generated code (like UI designer code in Visual Studio) separate from the developer's manual code.
             */

            //c) What is a Partial Method ?
            // A Partial Method is a method that has its declaration(signature) in one part of a partial class, and its optional implementation(body) in another part.

            //d) What happens if a declared partial method has no implementation?
            //If a partial method has no implementation, the compiler completely removes the method signature and any calls to it from the compiled code. No errors will occur.
            #endregion

            #region Part 02
            DeliveryUtilities.PrintSystemTitle();
            Console.WriteLine();

            Console.WriteLine("Creating Shipments...\n");

            DeliveryAddress addr = new DeliveryAddress("Cairo", "Tahrir", 15);

            StandardShipment std = new StandardShipment("SH001", "Laptop", 3, 80, addr);
            ExpressShipment exp = new ExpressShipment("SH002", "Mobile Phone", 2, 60, addr, 30);
            InternationalShipment intl = new InternationalShipment("SH003", "Television", 8, 120, addr, "Germany", 100);

            Console.WriteLine("Standard Shipment Created");
            Console.WriteLine("Express Shipment Created");
            Console.WriteLine("International Shipment Created\n");

            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Object Copying");
            DeliveryUtilities.PrintSeparator();

            Shipment originalStd = std;
            Shipment assignedStd = originalStd;

            Console.WriteLine($"Original Shipment : {originalStd.TrackingCode}");
            Console.WriteLine($"Assigned Shipment : {assignedStd.TrackingCode}\n");
            Console.WriteLine($"Same Object : {ReferenceEquals(originalStd, assignedStd)}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Shallow Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment shallowCopyStd = std.ShallowCopy();

            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopyStd.Destination.City}\n");

            Console.WriteLine("Changing copied shipment address...\n");
            shallowCopyStd.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {shallowCopyStd.Destination.City}\n");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(std.Destination, shallowCopyStd.Destination)}\n");

            std.Destination.City = "Cairo";

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Deep Copy");
            DeliveryUtilities.PrintSeparator();

            Shipment deepCopyStd = std.DeepCopy();

            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopyStd.Destination.City}\n");

            Console.WriteLine("Changing copied shipment address...\n");
            deepCopyStd.Destination.City = "Giza";

            Console.WriteLine($"Original Shipment Address : {std.Destination.City}");
            Console.WriteLine($"Copied Shipment Address   : {deepCopyStd.Destination.City}\n");

            Console.WriteLine($"Same DeliveryAddress Object : {ReferenceEquals(std.Destination, deepCopyStd.Destination)}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Extension Methods");
            DeliveryUtilities.PrintSeparator();

            std.UpdateTrackingStatus("In Transit");
            exp.UpdateTrackingStatus("Out For Delivery");
            intl.UpdateTrackingStatus("Delivered");

            Console.WriteLine(std.GetSummary());
            Console.WriteLine(exp.GetSummary());
            Console.WriteLine(intl.GetSummary() + "\n");

            Console.WriteLine($"SH001 Is Delivered : {std.IsDelivered()}");
            Console.WriteLine($"SH003 Is Delivered : {intl.IsDelivered()}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Tracking Status");
            DeliveryUtilities.PrintSeparator();

            std.UpdateTrackingStatus("Out For Delivery");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Static Utilities");
            DeliveryUtilities.PrintSeparator();

            Console.WriteLine("Delivery Center\n");
            Console.WriteLine($"Total Shipments Created : {Shipment.GetTotalShipmentsCreated()}\n");

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Partial Method");
            DeliveryUtilities.PrintSeparator();

            intl.UpdateTrackingStatus("Delivered");
            Console.WriteLine();

            DeliveryUtilities.PrintSeparator();
            Console.WriteLine("Assignment Completed");
            DeliveryUtilities.PrintSeparator();

            Console.ReadKey();
            #endregion
        }
    }
}