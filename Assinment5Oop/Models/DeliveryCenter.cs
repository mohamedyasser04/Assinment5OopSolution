using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment5Oop.Models
{
    public class DeliveryCenter
    {
        private Shipment[] shipments;
        public string CenterName { get; set; }

        public DeliveryCenter(string name)
        {
            CenterName = name;
            shipments = new Shipment[20];
        }

        public bool AddShipment(Shipment shipment)
        {
            for (int i = 0; i < shipments.Length; i++)
            {
                if (shipments[i] == null)
                {
                    shipments[i] = shipment;
                    return true;
                }
            }
            return false;
        }
    }
}