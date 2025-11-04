using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olive_oil_sb.Machines
{
    internal class Hooper
    {
        public string Model { get; set; }
        public int Capacity { get; set; }
        public bool Hooping { get; set; }

        public string GetHooperinfo()
        {
            StringBuilder sb = new StringBuilder();
            sb.AppendLine(" Hooper status:");
            sb.AppendLine("Model" + Model);
            sb.AppendLine("Capacity" + Capacity);
            sb.AppendLine(" Hooping" + Hooping);
            return sb.ToString();
        }
    }
}
