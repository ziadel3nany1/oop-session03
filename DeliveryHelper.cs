using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace oop_session03
{
    static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
                return;

            shipment.PrintShipmentDetails();
            string shipmentType = shipment.GetType().Name.Replace("Shipment", " Shipment");
            Console.WriteLine($"{shipmentType} Printed Successfully.");
        }
    }
}
