using System;
using System.Collections.Generic;
using System.Text;

namespace oop1
{
    internal struct DeliveryCenter
    {
        private Shipment[] _shipments = new Shipment[10];
        private int _count = 0;


        public DeliveryCenter()
        {
            _shipments = new Shipment[10];
            _count = 0;
        }

        private Shipment[] EnsureArray()
        {
            if (_shipments == null)
            {
                _shipments = new Shipment[10];
            }
            return _shipments;
        }


        public Shipment this[int index]
        {
            get
            {
                Shipment[] items = EnsureArray();
                if (index < 0 || index >= _count)
                    return default;

                return items[index];
            }
            set
            {
                Shipment[] items = EnsureArray();
                if (index >= 0 && index < _count)
                {
                    items[index] = value;
                }
            }
        }

        public Shipment this[string trackingCode]
        {
            get
            {
                if (string.IsNullOrWhiteSpace(trackingCode))
                    return default;

                Shipment[] items = EnsureArray();
                for (int i = 0; i < _count; i++)
                {
                    if (items[i].TrackingCode == trackingCode)
                        return items[i];
                }

                return default;
            }
        }

        public bool AddShipment(Shipment shipment)
        {
            Shipment[] items = EnsureArray();
            if (_count >= items.Length)
                return false;

            items[_count] = shipment;
            _count++;
            return true;
        }
    }
}