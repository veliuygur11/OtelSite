using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace EntityLayer.Concrate
{
    public class Rezervasyonviewmodel
    {
        public int rezervasyonid { get; set; }
        public DateOnly giris { get; set; }
        public DateOnly cıkıs { get; set; }
        public string username { get; set; }
        public int? tc { get; set; }
        public string odatipi { get; set; }

        public int aktif { get; set; }

    }
}
