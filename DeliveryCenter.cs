using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    internal class DeliveryCenter
    {
        public Driver driver { get; set; }
        private string centerName;
        public string CenterName
        {
            get
            {
                return centerName;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    centerName = value;
                }
            }
        }
        private Shipment[] shipments = new Shipment[20];
        public Shipment this[int index]
        {
            get
            {

                if (index >= 0 && index < shipments.Length)
                {
                    return shipments[index];
                }
                else return null;

            }
            set
            {
                if (index >= 0 && index < shipments.Length)
                {
                    shipments[index] = value;
                }

            }
        }
        public Shipment this[string trackingCode]
        {
            get
            {
                foreach (Shipment shipment in shipments)
                {
                    if (shipment != null && shipment.TrackingCode == trackingCode)
                    {
                        return shipment;
                    }
                }
                return null;
            }

        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
        public bool RemoveShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipment != null && shipments[i] == shipment)
                {
                    shipments[i] = null;
                    return true;
                }
            }
            return false;
        }
        public void PrintAllShipments()
        {
            foreach (Shipment shipment in shipments)
            {
                if (shipment != null)
                {
                    shipment.PrintShipment();
                    Console.WriteLine("------------------------");
                }
            }
        }
    }
}
