using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olive_oil_sb.Pipelines
{
    internal class Pipeline
    {// jaafar 
        public Pipeline() { }
        public string name { get; set; }
        public string type { get; set; }
        public List <T> registredmachines {  get; set; } = new List<T>();
        public bool isEnabled { get; set; }
        public bool isAvailable { get; set; }

    }
}
