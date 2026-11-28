using System;
using System.Collections.Generic;
using System.Text;

namespace OOP_1.Struct
{
    internal struct Shipment
    {
        private string trackingCode;
        private string ?description;
        private double weight;
        private decimal deliveryFee;
        private DeliveryAddress destination;


        #region Constructors
        public Shipment(string trackingCode)
        {
            TrackingCode = trackingCode;
            Description = "Unknown";
            Weight = 1;
            DeliveryFee = 50;
            Destination = default;
        }

        public Shipment(string trackingCode, string description, double weight, decimal deliveryFee, DeliveryAddress destination) : this()
        {
            TrackingCode = trackingCode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryFee;
            this.destination = destination;
        }
        #endregion


        #region Properties
        public DeliveryAddress Destination { get; set; }
        public string TrackingCode { get; }
        public string? Description
        {
            get { return description; }
            set
            {
                if (string.IsNullOrWhiteSpace(value))
                    Console.WriteLine("Invalid Destination");
                else
                    description = value;
            }
        }

        public double Weight
        {
            get { return weight; }
            set
            {
                if (value > 0)
                    weight = value;
            }
        }

        public decimal DeliveryFee
        {
            get { return deliveryFee; }
            private set
            {
                if (value > 0)
                    deliveryFee = value;
            }
        }

        public decimal EstimatedCost
        {
            get
            {
                return (DeliveryFee + ((decimal)Weight * 5));
            }
        }

        public void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
            {
                DeliveryFee = newFee;
            }
        } 
        #endregion

        public void PrintShipment()
        {
            Console.WriteLine($"Tracking Code: {TrackingCode}");
            Console.WriteLine($"Description: {Description}");
            Console.WriteLine($"Weight: {weight}");
            Console.WriteLine($"Delivery Fee: {DeliveryFee}");
            Console.WriteLine($"Destination: {destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost}");
         
        }

    }
}
