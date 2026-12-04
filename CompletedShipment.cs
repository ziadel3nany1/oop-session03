using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trackingCode) : base(trackingCode)
        {
        }
        public CompletedShipment(string trackingCode, string description, decimal weight, decimal delivaryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, delivaryFee, city, street, buildingNumber)
        {
        }
        public override void PrintShipmentDetails()
        {
            Console.WriteLine("Completed Shipment Detailes:");
            base.PrintShipmentDetails();
        }
    }
}
