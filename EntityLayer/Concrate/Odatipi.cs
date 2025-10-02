using EntityLayer.Abstract;
using System;
using System.Collections.Generic;

namespace EntityLayer.Concrate;

public partial class Odatipi : IDataBaseEntity
{
    public int OdatipiId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Odalar> Odalars { get; set; } = new List<Odalar>();

    public virtual ICollection<Rezervasyon> Rezervasyons { get; set; } = new List<Rezervasyon>();
}
