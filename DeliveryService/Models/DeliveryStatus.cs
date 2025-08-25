using System;
using System.Collections.Generic;

namespace DeliveryService.Models;

public partial class DeliveryStatus
{
    public int StatusId { get; set; }

    public string StatusName { get; set; } = null!;

    public virtual ICollection<DeliveryLog> DeliveryLogs { get; set; } = new List<DeliveryLog>();

    public virtual ICollection<Parcel> Parcels { get; set; } = new List<Parcel>();
}
