using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using EntityLayer.Abstract;
using DataAccessLayer.Abstract;
using System.Threading.Tasks;
using EntityLayer.Concrate;

namespace DataAccessLayer.Concrate
{
    public class UserDAL:Repo<User ,OtelDbContext>
    {

    }
}
