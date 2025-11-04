using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace olive_oil_sb.Machines
{
    internal class LeafBlower
    {
        public string Model { get; set; }
        public int Removeleaf { get; set; }
        public bool IsBlowing { get; set; }

        public string GetBlowinginfo()
        {
            StringBuilder sb1 = new StringBuilder();
            sb1.AppendLine("Leafblower info");
            sb1.AppendLine("Model" + Model);
            sb1.AppendLine("Remove leaf" + Removeleaf);
            sb1.AppendLine(" is blowing" + IsBlowing);
            return sb1.ToString();

        }
    }
}
