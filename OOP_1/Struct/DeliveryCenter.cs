using System;
using System.Collections.Generic;
using System.Text;
using System.Threading.Channels;

namespace OOP_1.Struct
{
    internal struct DeliveryCenter
    {
        private Shipment[] shipment;
        public DeliveryCenter()
        {
            shipment = new Shipment[10];
        }



        #region indexers
        public Shipment this[int index]
        {

            get
            {
                if (index < shipment.Length && index >= 0)
                    return shipment[index];
                else
                    return default;

            }
            set
            {
                if (index < shipment.Length && index >= 0)
                    shipment[index] = value;
            }
        }


        public Shipment this[string trackingCode]
        {

            get
            {
                if (!string.IsNullOrWhiteSpace(trackingCode))
                {
                    for (int i = 0; i < shipment.Length; i++)
                    {
                        if (shipment[i].TrackingCode == trackingCode)
                            return shipment[i];
                    }
                }
                else
                {
                    return default;
                }

                return default;

            }
        }
        #endregion

        #region addShipment Method
        int index = 0;
        public bool AddShipment(Shipment shipments)
        {

            if (index >= shipment.Length)
                return false;

            shipment[index] = shipments;
            index++;
            return true;
        }

        #endregion

    }
}
