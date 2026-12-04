namespace oop_session03
{
    class Program
    {
        

         public static void Main()
            {
            #region Theoretical Questions

            #region Question 1 (a)
            // a.What is the difference between Method Overloading and Method Overriding?
            //Overloading is a feature that allows a class to have multiple methods with the same name but different parameters
            // It is resolved at compile time.
            //Overriding is a feature that allows a subclass to provide a specific implementation of a method that is already defined in its superclass.
            //It is resolved at runtime.
            #endregion

            #region Question 1 (b)
            //b.What is the difference between Static Binding and Dynamic Binding?
            //Static binding is a process of linking a method call to the method definition at compile time.
            //Dynamic binding is a process of linking a method call to the method definition at runtime.
            #endregion

            #region Question 2 (a)
            //a.What is the purpose of the sealed keyword when applied to a class?
            //The sealed keyword is used to prevent a class from being inherited.
            //When a class is marked as sealed, it cannot be used as a base class for any other class.
            #endregion

            #region Question 2 (b)
            //b.What is the difference between a sealed class and a sealed method?
            //A sealed class is a class that cannot be inherited
            //while a sealed method is a method that cannot be overridden in a derived class.
            #endregion

            #region Question 2 (c)
            //c.Can a sealed method be overridden? Why?
            //No, a sealed method cannot be overridden because it is marked as final and cannot be changed in any derived class.
            #endregion

            #endregion

            #region Practical Question
            Driver driver = new Driver(1,"Ziad" ,"01122233355");
                
            DeliveryCenter center = new DeliveryCenter(20);
            string centerName = "Delivery Center";
            center.Name = centerName;
            center.Driver = driver;

            StandardShipment standard = new StandardShipment("STD111", "Computer", 25, 50, "Giza", "Eldoky", 111);
            center.AddShipment(standard);
            ExpressShipment express = new ExpressShipment("STD222", "Laptop", 15, 20, 10, "Cairo", "Abbas", 222);
            center.AddShipment(express);
            InternationalShipment international = new InternationalShipment("STD333", "Phone", 5, 10, "USA",100, "New York", "Manhaten", 333);
            center.AddShipment(international);
            center.PrintShipments();

            Shipment shipmentByIndex = center[1];
            Shipment shipmentByCode = center["STD222"];

            Console.WriteLine("\n===============================================");
            Console.WriteLine(" Printing using DeliveryHelper ... \n");
            DeliveryHelper.PrintShipmentDetails(standard);
            Console.WriteLine("\n-----------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(express);
            Console.WriteLine("\n-----------------------------------------------");
            DeliveryHelper.PrintShipmentDetails(international);
            Console.WriteLine("===============================================\n");
            Console.WriteLine("Updating Weight... ");
            Console.WriteLine($"Original Weight : {standard.Weight} KG");
            standard.UpdateWeight(30);
            Console.WriteLine($"Updated Weight : {standard.Weight} KG");
            standard.UpdateWeight(35, 10);
            Console.WriteLine($"Updated Weight After Packing : {standard.Weight} KG");

            Shipment[] shipments = { standard, express, international };

            Console.WriteLine("\n==========================================");
            Console.WriteLine("Printing Using Shipment[]...\n");

            foreach (Shipment shipment in shipments)
            {
                Console.WriteLine();
                shipment.PrintShipmentDetails();
                Console.WriteLine();
            }
            Console.WriteLine("==========================================");

            CompletedShipment completed = new CompletedShipment("STD444", "Tablet", 10, 50, "Cairo", "Tahrir", 444);
            PriorityInternationalShipment priority = new PriorityInternationalShipment("STD555", "Camera", 5, 20, "UK", 200, "London", "Baker", 555);

            Console.WriteLine(priority.GenerateCustomsReport());



            #endregion
        }
        
    }
}

