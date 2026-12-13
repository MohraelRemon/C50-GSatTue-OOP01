using System;
using System.Collections.Generic;
using System.Text;

namespace oop1
{
    internal class InternationalShipment : Shipment
    {

        private string _destinationCountry = "Unknown";
        private decimal _customsFee;

        public string DestinationCountry
        {
            get => _destinationCountry;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    _destinationCountry = value;
                }
            }
        }

        public decimal CustomsFee
        {
            get => _customsFee;
            set
            {
                if (value >= 0m)
                {
                    _customsFee = value;
                }
            }
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5m) + CustomsFee;

        public InternationalShipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination,
            string destinationCountry,
            decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }
        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Country : {DestinationCountry}");
            Console.WriteLine($"Customes fee :{CustomsFee}");

        }
        public  virtual void  GenerateCustomsReport()
        {
            Console.WriteLine($"Customs report for international shipment {TrackingCode}.");
        }

    }
    }
