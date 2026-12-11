using Assinment5Oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment5Oop.Models
{
    public class StandardShipment : Shipment, ITrackable, IInsurable
    {
        public StandardShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination)
            : base(trackingCode, description, weight, deliveryFee, destination) { }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5);

        public override void PrintShipment()
        {
            Console.WriteLine($"Standard Shipment: {TrackingCode}");
        }

        public decimal CalculateInsurance() => EstimatedCost * 0.05m;

        public override Shipment DeepCopy()
        {
            StandardShipment clone = (StandardShipment)this.MemberwiseClone();
            clone.Destination = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return clone;
        }
    }
}