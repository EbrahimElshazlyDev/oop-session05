using  C_Assignmentoop3.ClassesShipment.Q.Shipment;
using OOPC_Assignment._4.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;

namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{

    internal class ExpressShipment : Shipment,ITrackable,IInsurable
    {

        private decimal extraFee;

        public ExpressShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, decimal extraFee) :base(trakingcode, description, weight, deliveryfee, destination)
        {
            ExtraFee = extraFee;
        }

        public decimal ExtraFee
        {
            get
            {
                return extraFee;
            }

            set
            {
                extraFee = value >= 0 ? value : extraFee;

            }

        }

        

        public override void printShipment()
        {
            Console.WriteLine("Express Shipment");
             
            Console.WriteLine($"Etra Fee : {ExtraFee}");
        }

        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + ExtraFee;

            }
        }

        

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.08m;
        }

        public override Shipment CopyShipment()
        {
            return new ExpressShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                Destination,
                ExtraFee
            );
        }


        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(
                Destination.Number,
                Destination.Street,
                Destination.City
            );

            return new ExpressShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                newAddress,
                ExtraFee
            );
        }

        // Removed duplicate GetTrackingStatus() method to resolve CS0111
        // The following method is kept as the override implementation:
        public override string TrackingStatus => "Out For Delivery";
    }
}
