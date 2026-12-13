using System;

namespace oop1
{
    internal static class DeliveryHelper
    {
        public static void PrintShipmentDetails(Shipment shipment)
        {
            if (shipment == null)
            {
                Console.WriteLine("Shipment is null.");
                return;
            }

            shipment.PrintShipment();
        }
    }
}