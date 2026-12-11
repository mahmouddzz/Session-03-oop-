namespace Session_03
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Theoretical Questions


            //Q1.A) Method Overloading: Defining multiple methods with the same name but different parameters (number, type, or order) in the same class.
            //Method Overriding: Redefining a method from the parent class in the child class with a different implementation, using virtual in the parent class and override in the child class.

            //Q1.B) static binding called while compile time and dynamic binding called while run time.

            //-------------------------------------------------------------------------------------------------------------



            //Q2.A) sealed class is a class that cannot be inherited by any other class.
            //Q2.B) A class that cannot be inherited by another class. A method that cannot be overridden by further derived classes.
            //Q2.C) No , because the sealed keyword prevents further derived classes from overriding that method.

            #endregion


            // create a driver

            Driver driver = new Driver
            {
                DriverId = 1,
                FullName = "Mahmoud Ali",
                PhoneNumber = "01157736301"

            };

            // create a delivery center

            DeliveryCenter deliveryCenter = new DeliveryCenter("Cairo Delivery Center");

            // assign the driver to the delivery center

            deliveryCenter.Driver = driver;

            // create one standard shipment

            DeliveryAddress address = new DeliveryAddress("Cairo", "Nasr Street", 10);

            StandardShipment standardShipment = new StandardShipment(
                "ST001",
                "Standard Package",
                5,
                50,
                address
            );

            // create one express shipment

            DeliveryAddress expressAddress = new DeliveryAddress("Giza", "Pyramids Street", 20);

            ExpressShipment expressShipment = new ExpressShipment(
                "EX001",
                "Express Package",
                10,
                100,
                expressAddress,
                30

            );


            // create one international shipment


            DeliveryAddress internationalAddress = new DeliveryAddress("London", "Oxford Street", 15);

            InternationalShipment internationalShipment = new InternationalShipment(
                "IN001",
                "International Package",
                15,
                200,
                internationalAddress,
                "United Kingdom",
                75
            );

            // add shipments to the delivery center


            deliveryCenter.AddShipment(standardShipment);
            deliveryCenter.AddShipment(expressShipment);
            deliveryCenter.AddShipment(internationalShipment);

            // print all shipments
            deliveryCenter.PrintAllShipments();

            // print shipment details using DeliveryHelper

            DeliveryHelper.PrintShipmentDetails(standardShipment);

            DeliveryHelper.PrintShipmentDetails(expressShipment);

            DeliveryHelper.PrintShipmentDetails(internationalShipment);



            // Demonstrate both versions of UpdateWeight()

            // First version
            standardShipment.UpdateWeight(8);

            // Second version
            expressShipment.UpdateWeight(10, 2);

            // Print updated weights
            Console.WriteLine($"Standard Shipment Weight: {standardShipment.Weight}");
            Console.WriteLine($"Express Shipment Weight: {expressShipment.Weight}");



            // Create Shipment array with mixed types

            Shipment[] shipments =
            {
                 standardShipment,
                 expressShipment,
                 internationalShipment
            };

            // Print all shipments using loop

            foreach (Shipment shipment in shipments)
            {
                shipment.PrintShipment();
                Console.WriteLine("--------------------");
            }

            // Sealed Class Example

            CompletedShipment completedShipment = new CompletedShipment(
                "CO001",
                "Completed Package",
                5,
                50,
                address
            );

        }
    }
}
