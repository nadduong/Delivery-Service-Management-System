using System;
using System.Collections.Generic;

namespace DeliveryService.Models;

public partial class DeliveryLog
{
    public int LogId { get; set; }

    public int ParcelId { get; set; }

    public int StatusId { get; set; }

    public DateTime? UpdatedAt { get; set; }

    public int UpdatedBy { get; set; }

    public virtual Parcel Parcel { get; set; } = null!;

    public virtual DeliveryStatus Status { get; set; } = null!;

    public virtual User UpdatedByNavigation { get; set; } = null!;
}
