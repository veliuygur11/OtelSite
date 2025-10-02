using System;
using System.Collections.Generic;
using EntityLayer.Abstract;

namespace EntityLayer.Concrate;

public partial class Odalar:IDataBaseEntity
{
    public int OdaId { get; set; }

    public int Odatipid { get; set; }

    public int Numara { get; set; }

    public int Uygunluk { get; set; }

    public virtual Odatipi Odatip { get; set; } = null!;
}
