using System;
using System.Collections.Generic;
using System.Text;

namespace oop1
{
    internal class Driver
    {
        public int DriverId { get; set; }
        public string FullName { get; set; }
        public string PhoneNumber { get; set; }

        public Driver(int driverId, string fullName, string phoneNumber)
        {
            DriverId = driverId;
            FullName = !string.IsNullOrWhiteSpace(fullName) ? fullName : "Unknown Driver";
            PhoneNumber = !string.IsNullOrWhiteSpace(phoneNumber) ? phoneNumber : "N/A";
        }

        public override string ToString()
        {
            return $"Driver #{DriverId}: {FullName} ({PhoneNumber})";
        }
    }     
}
