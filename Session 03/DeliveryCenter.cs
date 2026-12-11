using System;
using System.Collections.Generic;
using System.Text;

namespace Session_03
{
    internal class DeliveryCenter
    {
        private int shipmentCount;

        private Shipment[] shipments;

        public string CenterName { get; set; }

        public DeliveryCenter(string centername)
        {
            CenterName = centername;
            shipments = new Shipment[20];
            shipmentCount = 0;

        }

        // Integer Indexer
        public Shipment this[int index]
        {
            get
            {
                if (index >= 0 && index < shipmentCount)
                {
                    return shipments[index];
                }

                return null;
            }
            set
            {
                if (index >= 0 && index < shipmentCount)
                {
                    shipments[index] = value;
                }
            }
        }


        public Shipment this[string trackingCode]
        {
            get
            {
                for (int i = 0; i < shipmentCount; i++)
                {
                    if (shipments[i].TrackingCode == trackingCode)
                        return shipments[i];
                }

                return null;
            }
        }

        // AddShipment Method
        public bool AddShipment(Shipment shipment)
        {
            if (shipment == null || shipmentCount >= shipments.Length)
                return false;

            shipments[shipmentCount] = shipment;
            shipmentCount++;

            return true;
        }
        public bool RemoveShipment(string trackingCode)
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                if (shipments[i].TrackingCode == trackingCode)
                {
                    for (int j = i; j < shipmentCount - 1; j++)
                    {
                        shipments[j] = shipments[j + 1];
                    }

                    shipments[shipmentCount - 1] = null;
                    shipmentCount--;

                    return true;
                }
            }

            return false;
        }

        public void PrintAllShipments()
        {
            for (int i = 0; i < shipmentCount; i++)
            {
                shipments[i].PrintShipment();

                Console.WriteLine("--------------------");
            }
        }


        // driver property in the DeliveryCenter class
        public Driver Driver { get; set; }
    }
}
