using System;
using System.Collections.Generic;

namespace DeliveryService.Models;

public partial class Parcel
{
    public int ParcelId { get; set; }

    public int OrderId { get; set; }

    public decimal Weight { get; set; }

    public decimal ShippingFee { get; set; }

    public int StatusId { get; set; }

    public int? AssignedTo { get; set; }

    public virtual User? AssignedToNavigation { get; set; }

    public virtual ICollection<DeliveryLog> DeliveryLogs { get; set; } = new List<DeliveryLog>();

    public virtual Order Order { get; set; } = null!;

    public virtual DeliveryStatus Status { get; set; } = null!;
}
