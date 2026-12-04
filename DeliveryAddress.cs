using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    public struct DeliveryAddress
    {

        private string city;
        private string street;
        private int buildingNumber;

        public DeliveryAddress()
        {
            city = "Unknown";
            street = "Unknown";
            buildingNumber = 0;
        }
        public DeliveryAddress(string city, string street, int buildingNumber)
        {
            if (!string.IsNullOrEmpty(city))
                this.city = city;
            if (!string.IsNullOrEmpty(street))
                this.street = street;
            if (buildingNumber > 0)
                this.buildingNumber = buildingNumber;
        }
        public string GetFullAddress()
        {
            return $"{buildingNumber} {street} street, {city}";
        }


    }
}