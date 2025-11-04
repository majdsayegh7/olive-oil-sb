using System;
using System.Collections.Generic;
using System.Diagnostics.Eventing.Reader;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using olive_oil_sb.Machines;
using olive_oil_sb.Pipelines;

namespace olive_oil_sb
{
    internal class Program

    {
        static void Main(string[] args)
        {

            Console.WriteLine("Are u a factory owner? (N/Y)");
            var isowner = Console.ReadLine();
            if (isowner == "Y")
            {

                Console.WriteLine(" Do u want to create a factory? (N/Y)");
                var createFactory=Console.ReadLine();
                if (createFactory == "Y")
                {
                    Console.WriteLine(" How many Pipeline do you want");
                    var numberofpipelines = Console.ReadLine();
                    Pipeline pipeline1 = new Pipelines
                   foreach(var pipeline in numberofpipelines) { 
                   

                    }
                }
                
            }
            else if (isowner == "N") {
            
            } else {
                Console.WriteLine(" Are we playing?!!!");
            }

            



        }

    }
}
