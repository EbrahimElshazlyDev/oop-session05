using  C_Assignmentoop3.ClassesShipment.Q.Shipment;
using OOPC_Assignment._4.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal abstract partial class Shipment:ITrackable
    {
        #region Attribuites

        private string trakingcode;
        private string description;
        private decimal weight;
        private decimal deliveryfee;
        #endregion

        #region Ctor
        public static int TotalShipmentsCreated = 0;
        public Shipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination)
        {
            TrackingCode = trakingcode;
            Description = description;
            Weight = weight;
            DeliveryFee = deliveryfee;
            Destination = destination;
            TotalShipmentsCreated++;
        }

        static Shipment()
        {
            TotalShipmentsCreated = 0; ;
            Console.WriteLine("Shipment System Initialized");
        }
        #endregion

        #region prop

        
        public abstract decimal EstimatedCost { get; }

        public string TrackingCode
        {
            get { return trakingcode; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {

                    trakingcode = value;
                }
            }
        }
        public string Description
        {
            get { return description; }
            set
            {
                if (!string.IsNullOrWhiteSpace(value))
                {
                    description = value;
                }
            }
        }
        public decimal Weight
        {
            get { return weight; }
            set
            {
                weight = value > 0 ? value : weight;
            }
        }
        public  decimal DeliveryFee
        {
            get { return deliveryfee; }
            set
            {
                deliveryfee = value > 0 ? value : deliveryfee;
            }
        }
        public DeliveryAddress Destination { get; set; } 
        #endregion

        #region Methods
       

        public virtual void UpdateDeliveryFee(decimal newFee)
        {
            if (newFee > 0)
                deliveryfee = newFee;
        }

        public virtual void UpdateWeight(decimal newWeight)
        {
            if (newWeight > 0)
                weight = newWeight;
        }

        public void UpdateWeight(decimal newWeight, decimal extrapackingweight)
        {
            if (newWeight > 0 && extrapackingweight >= 0)
                weight = newWeight + extrapackingweight;
        }



        public abstract void printShipment();
        public abstract Shipment CopyShipment();

        public Shipment ShallowCopy()
        {
            return (Shipment)MemberwiseClone();
        }

        public abstract Shipment DeepCopy();

        public static int GetTotalShipmentsCreated()

        {
            return TotalShipmentsCreated;
        }



        public abstract string TrackingStatus { get; }

        partial void OnTrackingStatusChanged(string newStatus);
        #endregion

    }
}
