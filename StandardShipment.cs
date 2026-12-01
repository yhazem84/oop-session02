using System;
using System.Collections.Generic;
using System.Text;

    using OOP_01;
namespace OOP_02
{
    public class StandardShipment : Shipment
    {
        public StandardShipment()
        {

        }
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            
        }

        public override void PrintShipment()
        {
            Console.WriteLine($"Standard Shipment\n\nTracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nEstimated Cost: {EstimatedCost} EGP\n");
        }

    }
}
