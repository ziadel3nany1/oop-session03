using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    class ExpressShipment : Shipment
    {

        private decimal extraFee;
        public decimal ExtraFee
        {
            get { return extraFee; }
            set
            {
                if (value > 0)
                    extraFee = value;
            }
        }
        public ExpressShipment(string trackingCode) : base(trackingCode)
        {
            extraFee = 1;
        }
        public ExpressShipment(string trackingCode, string description, decimal weight, decimal delivaryFee, decimal extrafee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, delivaryFee, city, street, buildingNumber)
        {
            ExtraFee = extrafee;

        }
        public override decimal EstimatedCost()
        {
            return DelivaryFee + (Weight * 5) + ExtraFee;
        }
        public override void PrintShipmentDetails()
        {
            Console.WriteLine("Express Shipment Detailes:");
            base.PrintShipmentDetails();
            Console.WriteLine($"Extra Fee           :{extraFee} EGP");
        }
    }
    
}
