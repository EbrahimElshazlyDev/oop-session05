using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal sealed class CompletedShipment : Shipment
    {
        public CompletedShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination) : base(trakingcode, description, weight, deliveryfee, destination)
        {

        }
        public override decimal EstimatedCost => throw new NotImplementedException();

        public override Shipment CopyShipment()
        {
            throw new NotImplementedException();
        }

        public override Shipment DeepCopy()
        {
            throw new NotImplementedException();
        }

        public override bool Equals(object? obj)
        {
            return base.Equals(obj);
        }

        public override int GetHashCode()
        {
            return base.GetHashCode();
        }

        public override string TrackingStatus => throw new NotImplementedException();



        public override void printShipment()
        {
            throw new NotImplementedException();
        }

        public override string? ToString()
        {
            return base.ToString();
        }

        public override void UpdateDeliveryFee(decimal newFee)
        {
            base.UpdateDeliveryFee(newFee);
        }

        public override void UpdateWeight(decimal newWeight)
        {
            base.UpdateWeight(newWeight);
        }
    }
}
