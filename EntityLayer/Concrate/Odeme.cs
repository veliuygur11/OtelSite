using EntityLayer.Abstract;
using System;
using System.Collections.Generic;

namespace EntityLayer.Concrate;

public partial class Odeme : IDataBaseEntity
{
    public int OdemeId { get; set; }

    public int Rezervasyonid { get; set; }

    public int Userid { get; set; }

    public string Odemesekli { get; set; } = null!;

    public virtual Rezervasyon Rezervasyon { get; set; } = null!;

    public virtual User User { get; set; } = null!;
}
