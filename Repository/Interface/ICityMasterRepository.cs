using Domain.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Repository.Interface
{
    public interface ICityMasterRepository
    {
     /// <summary>
     /// get all data at once from city master table
     /// </summary>
     /// <returns></returns>
        IEnumerable<CityMaster> GetAllCities();
    }
}
