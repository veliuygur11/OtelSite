using System;
using System.Collections.Generic;
using EntityLayer.Abstract;

namespace EntityLayer.Concrate;

public partial class Rezervasyon : IDataBaseEntity
{
    public int RezervasyonId { get; set; }

    public DateOnly Giris { get; set; }

    public DateOnly Cıkıs { get; set; }

    public int Userid { get; set; }

    public int Odaid { get; set; }

    public int Aktif { get; set; }

    public virtual Odatipi Oda { get; set; } = null!;

    public virtual ICollection<Odeme> Odemes { get; set; } = new List<Odeme>();

    public virtual User User { get; set; } = null!;
}
