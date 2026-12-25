using  C_Assignmentoop3.ClassesShipment.Q.Shipment;
using OOPC_Assignment._4.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal class StandardShipment : Shipment,ITrackable,IInsurable
    {
        public override Shipment CopyShipment()
        {
            return new StandardShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                Destination
            );
        }

        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(
                Destination.Number,
                Destination.Street,
                Destination.City
            );

            return new StandardShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                newAddress
            );
        }
        public StandardShipment(string trakingcode,string description, decimal weight, decimal deliveryfee,DeliveryAddress destination):base(trakingcode, description, weight, deliveryfee,destination)
        {
        
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5);
            }
        }

        public override string TrackingStatus => "In Transit";
        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.05m;
        }

        public override void printShipment()
        {
            Console.WriteLine("Standard Shipment");
            Console.WriteLine($"Tracking Code : {TrackingCode}");
            Console.WriteLine($"Description   : {Description}");
            Console.WriteLine($"Weight        : {Weight} kg");
            Console.WriteLine($"Delivery Fee  : {DeliveryFee} EGP");
            Console.WriteLine($"Destination   : {Destination.GetFullAddress()}");
            Console.WriteLine($"Estimated Cost: {EstimatedCost} EGP");
        }

        internal bool IsDelivered()
        {
            throw new NotImplementedException();
        }
    }
}

