using Assinment5Oop.Interfaces;
using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment5Oop.Models
{
    public class InternationalShipment : Shipment, ITrackable, IInsurable
    {
        public string DestinationCountry { get; set; }
        public decimal CustomsFee { get; set; }

        public InternationalShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, string destinationCountry, decimal customsFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            DestinationCountry = destinationCountry;
            CustomsFee = customsFee;
        }

        public override decimal EstimatedCost => DeliveryFee + (Weight * 5) + CustomsFee;

        public override void PrintShipment()
        {
            Console.WriteLine($"International Shipment: {TrackingCode}");
        }

        public decimal CalculateInsurance() => EstimatedCost * 0.12m;

        public override Shipment DeepCopy()
        {
            InternationalShipment clone = (InternationalShipment)this.MemberwiseClone();
            clone.Destination = new DeliveryAddress(this.Destination.City, this.Destination.Street, this.Destination.BuildingNumber);
            return clone;
        }
    }
}