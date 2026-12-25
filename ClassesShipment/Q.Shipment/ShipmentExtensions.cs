using C_Assignmentoop3.ClassesShipment.Q.Shipment;

namespace OOPC_Assignment._5ClassesShipment.Q.Shipment
{
    internal static class ShipmentExtensions
    {
        public static string GetSummary(this StandardShipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.GetType().Name.Replace("Shipment", "")} | {shipment.Weight} KG | ";
        }

        //public static bool IsDelivered(this StandardShipment shipment)
        //{
        //    return shipment.GetTrackingStatus() == "Delivered";
        //}
    }
}