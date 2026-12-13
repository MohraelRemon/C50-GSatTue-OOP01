using System;
using System.Collections.Generic;
using System.Text;

namespace oop1
{
    internal class Shipment
    {
        private string _trackingCode;
        private string _description;
        private decimal _weight;
        private decimal _deliveryFee;

        
        public Shipment(string trackingCode)
            : this(trackingCode, "Unknown", 1m, 50m, default(DeliveryAddress))
        {
        }

    
        public Shipment(
            string trackingCode,
            string description,
            decimal weight,
            decimal deliveryFee,
            DeliveryAddress destination)
        {
            _trackingCode = !string.IsNullOrWhiteSpace(trackingCode) ? trackingCode : "UNKNOWN";
            _description = !string.IsNullOrWhiteSpace(description) ? description : "Unknown";
            _weight = weight > 0m ? weight : 1m;
            _deliveryFee = deliveryFee > 0m ? deliveryFee : 50m;
            Destination = destination;
        }

        public string TrackingCode
        {
            get => _trackingCode;
            private set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _trackingCode = value;
            }
        }

        public string Description
        {
            get => _description;
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                    _description = value;
            }
        }

        public decimal Weight
        {
            get => _weight;
            set
            {
                if (value > 0m)
                    _weight = value;
            }
        }
        
        public decimal DeliveryFee
        {
            get => _deliveryFee;
            private set
            {
                if (value > 0m)
                    _deliveryFee = value;
            }
        }

        public DeliveryAddress Destination { get; set; }

        public  virtual decimal EstimatedCost => DeliveryFee + (Weight * 5m);

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0m)
            {
                _deliveryFee = newFee;
            }
        }

        public virtual void PrintShipment()
        {
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight}");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee}");
            Console.WriteLine($"Destination   : {Destination?.GetFullAddress() ?? "No Address"}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
        }
        public void UpdateWeight (decimal newWeight)
        {
            if (newWeight > 0)
            {
                Weight   = newWeight;
            }
        }
        public void UpdateWeight( decimal newWeight , decimal packingWeight)
        {
            if (newWeight > 0m&& packingWeight >=0)
            {
                Weight =newWeight+ packingWeight;
            }
        }


    }
}
