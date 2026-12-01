using System;
using System.Collections.Generic;
using System.Text;
using OOP_01;
namespace OOP_02
{
    public class ExpressShipment : Shipment
    {
        public decimal ExtraFee
        {
            get
            {
                return field;
            }
            set
            {
                if (value >= 0)
                    field = value;
                else
                    field = 0;
            }
        }


        override public decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment()
        {

        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
    
    public override void PrintShipment()
        {
            Console.WriteLine($"Express Shipment\n\nTracking Code: {TrackingCode}\nDescription: {Description}\nWeight: {Weight} KG\nDelivery Fee: {DeliveryFee} EGP\nExtra Fee: {ExtraFee} EGP\nEstimated Cost: {EstimatedCost} EGP\n"); 
        }

    }
}

