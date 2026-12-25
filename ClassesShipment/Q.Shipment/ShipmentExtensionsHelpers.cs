namespace OOPC_Assignment._5ClassesShipment.Q.Shipment
{
    internal static class ShipmentExtensionsHelpers
    {

        public static string GetSummary(this Shipment shipment)
        {
            return $"{shipment.TrackingCode} | {shipment.GetType().Name.Replace("Shipment", "")} | {shipment.Weight} KG | {shipment.GetTrackingStatus()}";
        }
    }
}