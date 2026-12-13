using System;
using System.Collections.Generic;
using System.Text;

namespace oop1
{
    internal class ExpressShipment:Shipment
    {
        private decimal _extraFee;

        public decimal ExtraFee
        {
            get => _extraFee;
            set
            {
                if (value >= 0m)
                {
                    _extraFee = value;
                }
            }
        }
        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + ExtraFee;
        public ExpressShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra fee :{ExtraFee}");
        }

    }
}
