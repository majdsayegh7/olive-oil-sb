using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olive_oil_sb.Machines
{
    internal class Crusher
    {
        public string Model { get; set; }
        public int Power { get; set; }
        public bool IsRunning { get; set; }

        public string GetCrusherinfo()
        {
            StringBuilder sb2 = new StringBuilder();
            sb2.AppendLine(" Get Crusher info");
            sb2.AppendLine("Model" + Model);
            sb2.AppendLine("The power is " + Power);
            sb2.AppendLine(" is Running" + IsRunning);
            return sb2.ToString();
        }
    }

}
