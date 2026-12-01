#region Theoretical Questions
#region Q1
//a) Class : Reference type - Stored in Heap - can apply Inheritance - Can be Null - Copies the reference
// Struct : Value type - Stored in Stack - Can't apply Inheritance - Can't be Null (Unless using nullable operator) - Copies the value

//b) As it supports OOP essential principles as Inheritance that make the code reusability and readability more easier and flexible
#endregion

#region Q2
//a) Parent Class : Shipment
//b) Child Class : ExpressShipment
//c) Inherited members : TrackingCode
//d) to be more reusable and mor readable
#endregion
#endregion

#region Practical 
using OOP_01;
using OOP_02;

 void PrintSeparator()
{
    Console.WriteLine("--------------------------------");
}

#region DeliveryCenter Initialization
int size = 3;
DeliveryCenter deliveryCenter = new DeliveryCenter(size);
Console.Write("Enter the center name: ");
deliveryCenter.Name = Console.ReadLine();
#endregion
PrintSeparator();
#region Shipments Initialization
StandardShipment standardShipment = new StandardShipment();
ExpressShipment expressShipment = new ExpressShipment();
InternationalShipment internationalShipment = new InternationalShipment(); 
#endregion
PrintSeparator();

#region Standard Shipmet
Console.Write("Enter Tracking Code: ");
standardShipment.SetTrackingCode(Console.ReadLine());
Console.Write("Enter Description: ");
standardShipment.Description = Console.ReadLine();
Console.Write("Enter Weight: ");
standardShipment.Weight = decimal.Parse(Console.ReadLine());
Console.Write("Enter Delivery Fee: ");
standardShipment.SetDeliveryFee(decimal.Parse(Console.ReadLine()));
#endregion
PrintSeparator();

#region Express Shipment
Console.Write("Enter Tracking Code: ");
expressShipment.SetTrackingCode(Console.ReadLine());
Console.Write("Enter Description: ");
expressShipment.Description = Console.ReadLine();
Console.Write("Enter Weight: ");
expressShipment.Weight = decimal.Parse(Console.ReadLine());
Console.Write("Enter Delivery Fee: ");
expressShipment.SetDeliveryFee(decimal.Parse(Console.ReadLine()));
Console.Write("Enter Extra Fee: ");
expressShipment.ExtraFee = decimal.Parse(Console.ReadLine());
#endregion
PrintSeparator();

#region International Shipment
Console.Write("Enter Tracking Code: ");
internationalShipment.SetTrackingCode(Console.ReadLine());
Console.Write("Enter Description: ");
internationalShipment.Description = Console.ReadLine();
Console.Write("Enter Weight: ");
internationalShipment.Weight = decimal.Parse(Console.ReadLine());
Console.Write("Enter Delivery Fee: ");
internationalShipment.SetDeliveryFee(decimal.Parse(Console.ReadLine()));
Console.Write("Enter Customs Fee: ");
internationalShipment.CustomsFee = decimal.Parse(Console.ReadLine());
Console.Write("Enter Destination Country: ");
internationalShipment.DestinationCountry = Console.ReadLine(); 
#endregion
PrintSeparator();

#region Print Shipments
deliveryCenter.Shipment = [standardShipment, expressShipment, internationalShipment];
foreach (var shipment in deliveryCenter.Shipment)
{
    shipment.PrintShipment();
    PrintSeparator();
}
#endregion
PrintSeparator();

#region Search by Trackind Code
Console.Write("Enter Tracking Code: ");
string trackingCode = Console.ReadLine();
if (deliveryCenter[trackingCode] is not null)
{
    Console.WriteLine($"Shipment: {deliveryCenter[trackingCode].TrackingCode} - {deliveryCenter[trackingCode].Description}");
}
else
    Console.WriteLine("Shipment Not Found");
#endregion
PrintSeparator();

#region Remove Shipment
Console.WriteLine("Enter Code of shipment you want to remove: ");
string removeCode = Console.ReadLine();
if (removeCode is null)
    Console.WriteLine("Please Enter a valid Code");
else
    deliveryCenter.RemoveShipment(removeCode);

PrintSeparator();

foreach (var shipment in deliveryCenter.Shipment)
{
    if (shipment is null)
    {
        Console.WriteLine("No Shipment");
        PrintSeparator();
    }
    else
    {
        shipment.PrintShipment();
        PrintSeparator();
    }
}
#endregion


#endregion