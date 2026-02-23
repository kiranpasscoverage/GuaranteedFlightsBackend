using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Domain.Model
{
    public class AppConfiguration
    {

            public Guid Id { get; set; }
            public string Section { get; set; }
            public string Key { get; set; }
            public string Value { get; set; }
            public bool IsActive { get; set; }
       
    }


}
