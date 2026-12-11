using System;
using System.Collections.Generic;
using System.Text;

namespace Session_03
{
    internal class ExpressShipment : Shipment
    {
        private decimal Extrafee;

        public decimal ExtraFee
        {
            get { return Extrafee; }
            set
            {
                Extrafee = value >= 0 ? value : Extrafee;
            }
        }

        public override decimal EstimatedCost
        {
            get { return DeliveryFee + (Weight * 5) + ExtraFee; }
        }

        public ExpressShipment(string trackingCode, string description, decimal weight, decimal deliveryFee, DeliveryAddress destination, decimal extraFee)
            : base(trackingCode, description, weight, deliveryFee, destination)
        {
            ExtraFee = extraFee;
        }

        public override void PrintShipment()
        {
            base.PrintShipment();
            Console.WriteLine($"Extra Fee: {ExtraFee}");
        }

    }
}
