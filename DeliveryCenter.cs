using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_01
{
    public class DeliveryCenter
    {
        private string _name;
        private Shipment[] _shipment;

        public string Name
        {
            get { return _name; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _name = value;
                else
                    _name = "Unknown";
            }
        }
        public Shipment[] Shipment
        {
            get { return _shipment; }
            set { _shipment = value; }
        }
        public Shipment this [int index]
        
        {
         get
            {
                if (index > 0 && index <= 20)
                    return _shipment[index];
                else
                    return default;
            }  
            set
            {
                if (index > 0 && index <= 10)
                    value = _shipment[index];
            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < _shipment.Length; i++)
                {
                    if (trackingCode == _shipment[i].TrackingCode)
                        return _shipment[i];
                }
                
                    return default;                   
            }
           
        }

        public bool AddShipment (Shipment shipment)
        {
            for (int i = 0; i < _shipment.Length; i++)
            {
                if (_shipment[i].Equals(default(Shipment)))
                    shipment = _shipment[i];
                return true;
            }
            return false;
        }
        public DeliveryCenter(int i)
        {
            if (i > 0 && i <= 20)
                _shipment = new Shipment[i];
            else
                Console.WriteLine("Invalid array size");
        }

        public bool RemoveShipment(string trackingCode)
        { 
        for (int i = 0; i< _shipment.Length; i++)
            {
                if (trackingCode == _shipment[i].TrackingCode)
                {
                    _shipment[i] = default;
                    Console.WriteLine("Shipment removed successfully");
                    return true;
                }
            }
            return false;
        }

        public void PrintAllShipments()
        { 
        foreach (var shipment in _shipment)
            {
                Console.WriteLine(shipment);
            }
        }
    }
}
