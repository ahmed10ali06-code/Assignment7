namespace Assignment7;

internal class Program
{
    static void Main(string[] args)
    {

        Driver driver = new Driver()
        {
            DriverID = 1,
            FullName = "Ahmed khaled",
            PhoneNumber = 54650456
        };

        Console.WriteLine("Enter Delivery Center Name: ");
        DeliveryCenter center = new DeliveryCenter();
        center.driver = driver;
        center.CenterName = Console.ReadLine();

        #region StandardShipment

        Console.WriteLine("StandardShipment: ");
        Console.WriteLine("Tracking code: ");
        string trackingCode = Console.ReadLine();

        Console.WriteLine("Description: ");
        string description = Console.ReadLine();

        Console.WriteLine("Weight: ");
        decimal weight = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Delivery fee: ");
        decimal fee = decimal.Parse(Console.ReadLine());

        Console.WriteLine("City: ");
        string city = Console.ReadLine();

        Console.WriteLine("Street: ");
        string street = Console.ReadLine();

        Console.WriteLine("Building number: ");
        int building = int.Parse(Console.ReadLine());

        DeliveryAddress deliveryAddress = new DeliveryAddress(city, street, building);
        StandardShipment shipment = new StandardShipment(trackingCode, description, weight, fee, deliveryAddress);
        #endregion
        Console.WriteLine("-------------------");

        #region ExpressShipment

        Console.WriteLine("ExpressShipment");
        Console.WriteLine("Tracking code: ");
        string trackingCode2 = Console.ReadLine();

        Console.WriteLine("Description: ");
        string description2 = Console.ReadLine();

        Console.WriteLine("Weight: ");
        decimal weight2 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Delivery fee: ");
        decimal fee2 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("City: ");
        string city2 = Console.ReadLine();

        Console.WriteLine("Street: ");
        string street2 = Console.ReadLine();

        Console.WriteLine("Building number: ");
        int building2 = int.Parse(Console.ReadLine());
        Console.WriteLine("Extra Fee: ");
        decimal ExFee = decimal.Parse(Console.ReadLine());


        DeliveryAddress deliveryAddress2 = new DeliveryAddress(city2, street2, building2);
        ExpressShipment expressShipment = new ExpressShipment(trackingCode2, description2, weight2, fee2, deliveryAddress2, ExFee);
        #endregion

        Console.WriteLine("-------------------");

        #region InternationalShipment

        Console.WriteLine("InternationalShipment");
        Console.WriteLine("Tracking code: ");
        string trackingCode3 = Console.ReadLine();

        Console.WriteLine("Description: ");
        string description3 = Console.ReadLine();

        Console.WriteLine("Weight: ");
        decimal weight3 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("Delivery fee: ");
        decimal fee3 = decimal.Parse(Console.ReadLine());

        Console.WriteLine("City: ");
        string city3 = Console.ReadLine();

        Console.WriteLine("Street: ");
        string street3 = Console.ReadLine();

        Console.WriteLine("Building number: ");
        int building3 = int.Parse(Console.ReadLine());
        Console.WriteLine("destinationCountry: ");
        string destinationCountry = Console.ReadLine();
        Console.WriteLine("customsFee: ");
        decimal customsFee = decimal.Parse(Console.ReadLine());

        DeliveryAddress deliveryAddress3 = new DeliveryAddress(city3, street3, building3);
        InternationalShipment international = new InternationalShipment(trackingCode3, description3, weight3, fee3, deliveryAddress3, destinationCountry, customsFee);
        #endregion
        Console.WriteLine($"---------{center.CenterName}-------------------");
        Console.WriteLine($"Driver Name: {driver.FullName}");
        #region add andm print 
        center.AddShipment(shipment);
        center.AddShipment(expressShipment);
        center.AddShipment(international);
        center.PrintAllShipments();
        #endregion


        Console.WriteLine("-------------------------------------");



        #region DeliveryHelper
        Console.WriteLine("Printing Using DeliveryHelper...");
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Standard Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(shipment);
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Express Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(expressShipment);
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("International Shipment Printed Successfully.");
        DeliveryHelper.PrintShipmentDetails(international);
        Console.WriteLine("-------------------------------------");
        Console.WriteLine("Done");
        #endregion
        Console.WriteLine("-------------------------------------");
        #region UPdateWeight
        Console.WriteLine($"Original Weight :{shipment.Weight} KG");
        shipment.updateWeight(50);
        Console.WriteLine($"Updated Weight :{shipment.Weight} KG");
        shipment.updateWeight(50, 30);
        Console.WriteLine($"Updated Weight After Packing :{shipment.Weight} KG");
        #endregion
        Console.WriteLine("-----------------------------");
        #region shipment mix
        Shipment[] shipmentMix = new Shipment[]
        {
            new StandardShipment("pho-10","phone", 25.30m ,50,
            new DeliveryAddress("tnani", "Giza", 15)),

            new ExpressShipment("Shr-350","T-Shirt", 350m, 30,
            new DeliveryAddress("Cairo","Tahrer",30), 30),

            new InternationalShipment("LAP-645","Lap-top", 1500.64m,60,
            new DeliveryAddress("Alex","El-Raml",60),"Cairo",60)

        };
        Console.WriteLine("Printing Using Shipment[]");
        foreach(Shipment s in shipmentMix)
        {
            s.PrintShipment();
            Console.WriteLine("---------------------");
        }
        #endregion

    }
    #region sealed Demonstrate comment

    //public class CannnotInherit: CompletedShipment
    //{
    //    //completeShipment is a sealed class nothing can inherit from it

    //}
    //public class cannotOverride : PriorityInternationalShipment
    //{
    //    public cannotOverride(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination, destinationCountry, customsFee)
    //    {
    //    }
    //    public override void GenerateCustomsReport()
    //    {
    //        //can't override a sealed method, even if the class inherited it can't be override
    //    }
    //}
    #endregion

    #region Theoretical Questions
    #region Q1
    //A)Method Overloading: write the same method with the same name and the same usage but the parametars are different in the typr or the number
    //Method Overriding: use the same method in a different classes by inhertins 
    //using the same method in a different classes by inheriting
    //----------------------------------------
    //B) Static Binding: resolve in copmile time, the compiler preform it, decided by reference type, the keyword is "new" or nothing, faster , we use it with method overloading,method hiding,static method, non-virual method
    //Dynamic Binding: resolve in run time, the CLR preform it, decided by the object, the keyword is "visual", slighly slower, we use it with method overriding

    #endregion
    #region Q2
    //A) when use sealed on class it will prevent other class it inherite it 
    //B) sealed class prevent other class from inheriting this calss
    //sealed method prevent furthur overriding, the child won't be able to override this method
    //C)no, sealed method can't be overriden because the keyword "sealed" prevent other to override it

    #endregion
    #endregion
}
