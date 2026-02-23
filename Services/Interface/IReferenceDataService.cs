using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Services.Interface
{
    public interface IReferenceDataService
    {
        Dictionary<string, string> GetAirlineDictionary();
        Dictionary<string, string> GetCityDictionary();
    }
}
