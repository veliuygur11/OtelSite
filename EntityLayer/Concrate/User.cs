using System;
using System.Collections.Generic;
using EntityLayer.Abstract;

namespace EntityLayer.Concrate;

public partial class User : IDataBaseEntity
{
    public int Userid { get; set; }

    public string Name { get; set; } = null!;

    public string Surname { get; set; } = null!;

    public int Tc { get; set; }

    public virtual ICollection<Odeme> Odemes { get; set; } = new List<Odeme>();

    public virtual ICollection<Rezervasyon> Rezervasyons { get; set; } = new List<Rezervasyon>();
}
