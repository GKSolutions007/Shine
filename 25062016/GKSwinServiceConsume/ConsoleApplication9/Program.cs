using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Text;
using System.Threading.Tasks;

namespace GKSwinserviceConsume
{
    class Program
    {
        static void Main(string[] args)
        {
            string strVolumeSerial = null, strSystemName = null;
            WindowServices.ServiceClient client = new WindowServices.ServiceClient("NetTcpBinding_IService", "net.tcp://gks006:8002/Service");
            client.GetInfo(ref strVolumeSerial, ref strSystemName);
            Console.WriteLine("{0},{1}", strVolumeSerial, strSystemName);
            Console.ReadLine();
        }
    }
}
