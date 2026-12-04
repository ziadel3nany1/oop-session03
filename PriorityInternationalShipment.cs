using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    class PriorityInternationalShipment :InternationalShipment
    {
        public PriorityInternationalShipment(string trackingCode) : base(trackingCode)
        {
        }
        public PriorityInternationalShipment(string trackingCode, string description, decimal weight, decimal delivaryFee,string country,decimal customerFee, string city, string street, int buildingNumber )
            : base(trackingCode, description, weight, delivaryFee, country,customerFee, city, street, buildingNumber)
        {
        }
        public sealed override string GenerateCustomsReport()
        {
            return $"PRIORITY CUSTOMS REPORT - {base.GenerateCustomsReport()}";
        }
    }
}
