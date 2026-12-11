using Assinment5Oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment5Oop.Models
{
    public class ExpressShipment : Shipment, ITrackable, IInsurable
    {
        public decimal ExtraFee { get; set; }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + ExtraFee;

        public override void PrintShipment()
        {
            Console.WriteLine($"Express Shipment: {TrackingCode}");
        }

        public decimal CalculateInsurance() => EstimatedCost * 0.08m;

        public override Shipment DeepCopy()
        {
            ExpressShipment clone = (ExpressShipment)this.MemberwiseClone();
            clone.Destination = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return clone;
        }
    }
}