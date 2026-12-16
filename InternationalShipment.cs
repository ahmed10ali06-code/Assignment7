using System;
using System.Collections.Generic;
using System.Text;

namespace Assignment7
{
    internal class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get
            {
                return destinationCountry;
            }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }

        }
        public decimal CustomsFee
        {
            get
            {
                return customsFee;
            }
            set
            {
                if (value >= 0)
                {
                    customsFee = value;
                }
            }

        }
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee,
            DeliveryAddress destination, string destinationCountry, decimal customsFee) : base(trackingCode, description, weight, deliveryFee, destination)
        {
            CustomsFee = customsFee;
            DestinationCountry = destinationCountry;
        }
        public override decimal EstimatedCost => base.EstimatedCost + CustomsFee;
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine(destinationCountry);
            Console.WriteLine(customsFee);
        }
        public virtual void GenerateCustomsReport()
        {

        }
    }
}
