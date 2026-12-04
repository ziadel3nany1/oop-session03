using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    class StandardShipment : Shipment
    {
        public StandardShipment(string trackingCode) : base(trackingCode)
        {
        }
        public StandardShipment(string trackingCode, string description, decimal weight, decimal delivaryFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, delivaryFee, city, street, buildingNumber)
        {
        }
        public override void PrintShipmentDetails()
        {
            Console.WriteLine("Standard Shipment Detailes:");
            base.PrintShipmentDetails();
        }
    }
}
