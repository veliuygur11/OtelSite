using System;
using System.Collections.Generic;

namespace DataAccessLayer.Models;

public partial class User
{
    public int Userid { get; set; }

    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public int Tc { get; set; }

    public virtual ICollection<Odeme> Odemes { get; set; } = new List<Odeme>();

    public virtual ICollection<Rezervasyon> Rezervasyons { get; set; } = new List<Rezervasyon>();
}
