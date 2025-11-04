using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olive_oil_sb.Machines
{
    internal class Washer
    {
        public string Model { get; set; } // model of the washer
        public int Power { get; set; } // power of washing machine
        public bool IsRunning { get; set; } // is it running or not

        public string GetWasherinfo()
        {
            StringBuilder sb3 = new StringBuilder();
            sb3.AppendLine("washer info is:");
            sb3.AppendLine("Model" + Model);
            sb3.AppendLine(" Power" + Power);
            sb3.AppendLine("Is Running" + IsRunning);
            return sb3.ToString();
        }
    }

}
