using BusinessLayer.Abstract;
using DataAccessLayer.Concrate;
using EntityLayer.Concrate;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BusinessLayer.Concrate
{
    public class RezervasyonBL : BaseBL<RezervasyonDAL>
    {
        RezervasyonDAL rezervasyon = new RezervasyonDAL();
       
    }
}
