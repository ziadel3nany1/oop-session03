using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    class InternationalShipment : Shipment
    {
        private string destinationCountry;
        private decimal customsFee;
        public string DestinationCountry
        {
            get { return destinationCountry; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    destinationCountry = value;
            }
        }

        public decimal CustomsFee
        {
            get { return customsFee; }
            set
            {
                if (value > 0)
                    customsFee = value;
            }
        }
        
        public InternationalShipment(string trackingCode, string description, decimal weight, decimal delivaryFee, string destinationCountry, decimal customsFee, string city, string street, int buildingNumber)
            : base(trackingCode, description, weight, delivaryFee, city, street, buildingNumber)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public InternationalShipment(string trackingCode) : base(trackingCode)
        {
            destinationCountry = "Unknown";
            customsFee = 0;
        }
        public override decimal EstimatedCost()
        {
            return DelivaryFee + (Weight * 5) + CustomsFee;
        }
        public override void PrintShipmentDetails()
        {
            Console.WriteLine("International Shipment Detailes:");
            base.PrintShipmentDetails();
            Console.WriteLine($"Destination Country :{destinationCountry}");
            Console.WriteLine($"Customs Fee         :{customsFee} EGP");
        }
        public virtual string GenerateCustomsReport()
        {
            return $"Customs report for {TrackingCode}: " +
                   $"{DestinationCountry}, fee = {CustomsFee} EGP";
        }
    }
}
