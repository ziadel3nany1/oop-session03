using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    class Shipment
    {
        private string trackingCode;
        private string description;
        protected decimal weight;
        protected decimal delivaryFee;
        private DeliveryAddress destination;

        public string TrackingCode
        {
            get { return trackingCode; }
        }
        public string Description
        {
            get { return description; }

            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    description = value;
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }
        public decimal DelivaryFee
        {
            get { return delivaryFee; }
            private set
            {
                if (value > 0)
                    delivaryFee = value;
            }
        }
        public DeliveryAddress Destination
        {
            get { return destination; }
            set
            {
                destination = value;
            }
        }
        public virtual decimal EstimatedCost()
        {
            return delivaryFee + (weight*5);
        }

        public Shipment(string trackingCode)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            description = " Unknown";
            weight = 1;
            delivaryFee = 50;
            destination = new DeliveryAddress();
        }
        public Shipment(string trackingCode, string description, decimal weight, decimal delivaryFee, string city, string street, int bnumber)
        {
            if (!string.IsNullOrWhiteSpace(trackingCode))
            {
                this.trackingCode = trackingCode;
            }
            if (!string.IsNullOrWhiteSpace(description))
            {
                this.description = description;
            }
            if (weight > 0)
            {
                this.weight = weight;
            }
            if (delivaryFee > 0)
            {
                this.delivaryFee = delivaryFee;
            }
            destination = new DeliveryAddress(city, street, bnumber);
        }
        public decimal UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                delivaryFee = newFee;
            }
            return delivaryFee;
        }

        public virtual void PrintShipmentDetails()
        {
            Console.WriteLine($"Tracking Code    : {trackingCode}");
            Console.WriteLine($"Description      : {description}");
            Console.WriteLine($"Weight           : {weight} kg");
            Console.WriteLine($"Delivery Fee     : {delivaryFee} EGP");
            Console.WriteLine($"Estimated Cost   : {EstimatedCost()} EGP");
            Console.WriteLine($"Destination      : {destination.GetFullAddress()}");
        }

        public void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
            {
                weight = newWeight;
            }
        }
        public void UpdateWeight(decimal newWeight,decimal extraPackingWeight)
        {
            if (newWeight > 0 && extraPackingWeight > 0)
            {
                weight = newWeight + extraPackingWeight ;
            }
        }

    }
}

