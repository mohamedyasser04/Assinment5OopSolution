using System;
using System.Collections.Generic;
using System.Text;

namespace Assinment5Oop.Models
{
    public abstract partial class Shipment
    {
        private string _trackingStatus = "In Transit";

        public string GetTrackingStatus()
        {
            return _trackingStatus;
        }

        public void UpdateTrackingStatus(string newStatus)
        {
            _trackingStatus = newStatus;
            OnTrackingStatusChanged(newStatus);
        }

        partial void OnTrackingStatusChanged(string newStatus);
    }
}
