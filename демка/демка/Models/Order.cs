using System;
using System.Collections.Generic;

namespace OOO_Obuv.Models
{
    public class Order
    {
        public int OrderID { get; set; }
        public string OrderNumber { get; set; } = string.Empty;
        public DateTime OrderDate { get; set; }
        public DateTime? DeliveryDate { get; set; }
        public int PickupPointID { get; set; }
        public string PickupAddress { get; set; } = string.Empty;
        public string ClientName { get; set; } = string.Empty;
        public string ReceiptCode { get; set; } = string.Empty;
        public int StatusID { get; set; }
        public string StatusName { get; set; } = string.Empty;
        public List<OrderItem> OrderItems { get; set; } = new List<OrderItem>();
    }
}