using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;


namespace C_Assignmentoop3.ClassesShipment.Q.Shipment
{
    internal struct DeliveryAddress
    {
        public string city;
        public string street;
        public int number;
        private int v1;
        private string v2;
        private string v3;

        public DeliveryAddress(string City, string Street, int Number)

        {
            city = City;
            street = Street;
            number = Number;
        }

        public DeliveryAddress(int v1, string v2, string v3) : this()
        {
            this.v1 = v1;
            this.v2 = v2;
            this.v3 = v3;
        }

        public string Number { get; internal set; }
        public string Street { get; internal set; }
        public int City { get; internal set; }

        public string GetFullAddress()
        {
            return $"{number} {street}, {city}";
        }

    }

}
