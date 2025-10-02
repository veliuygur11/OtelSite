using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public partial class Odatipi
{
    public int OdatipiId { get; set; }

    public string Name { get; set; } = null!;

    public virtual ICollection<Rezervasyon> Rezervasyons { get; set; } = new List<Rezervasyon>();
}
