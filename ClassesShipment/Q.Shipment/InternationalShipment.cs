using C_Assignmentoop3.ClassesShipment.Q.Shipment;
using OOPC_Assignment._4.ClassesShipment.Q.Shipment;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace  C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal class InternationalShipment : Shipment,ITrackable,IInsurable
    {
        #region Fields
        private string destinationCountry;
        private decimal customsFee; 
        #endregion

        #region ctor
        public InternationalShipment(string trakingcode, string description, decimal weight, decimal deliveryfee, DeliveryAddress destination, string destinationcountry, decimal cF) : base(trakingcode, description, weight, deliveryfee, destination)
        {

            DestinationCountry = destinationcountry;
            CustomsFee = cF;



        }
        #endregion

        #region prop
        
        public string DestinationCountry

        {
            get
            {
                return destinationCountry;
            }

            set
            {

                if (!string.IsNullOrWhiteSpace(value))
                {
                    destinationCountry = value;
                }
            }

        }
        public decimal CustomsFee

        {
            get
            {
                return customsFee;
            }
            set
            {
                customsFee = value >=0 ? value : customsFee;
            }

        }
        public override Shipment CopyShipment()
        {
            return new InternationalShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                Destination,
                DestinationCountry,
                CustomsFee
            );
        }


        public override Shipment DeepCopy()
        {
            DeliveryAddress newAddress = new DeliveryAddress(
                Destination.Number,
                Destination.Street,
                Destination.City
            );

            return new InternationalShipment(
                TrackingCode,
                Description,
                Weight,
                DeliveryFee,
                newAddress,
                DestinationCountry,
                CustomsFee
            );
        }
        #endregion

        #region Method
        public override decimal EstimatedCost
        {
            get
            {
                return DeliveryFee + (Weight * 5) + CustomsFee;
            }
        } 

       

        public decimal CalculateInsurance()
        {
            return EstimatedCost * 0.12m;
        }

        public virtual void GenerateCustomerReport()
        {
            Console.WriteLine("InternationalShipment customer Report");
        }

        public override void printShipment()
        
        {
            Console.WriteLine("International Shipment");
 
            Console.WriteLine($"Destination Country :{DestinationCountry}");
            Console.WriteLine($"Customs Fee :{CustomsFee}");
        }

        internal bool IsDelivered()
        {
            throw new NotImplementedException();
        }

        public override string TrackingStatus => "Delivered";



        #endregion
    }
}
