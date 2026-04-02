using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.Text;
using System.Threading.Tasks;

namespace ConsoleApplication1
{
    class Program
    {
        static void Main(string[] args)
        {
            string hostName = Dns.GetHostName().ToUpper();
            Uri[] uri = new Uri[]
                {
                    //new Uri ("http://"+hostName+":8010/Service"),
                    new Uri ("net.tcp://"+hostName+":8011/Service")
                };
            ServiceHost WindowService_Host = new ServiceHost(typeof(Service.Service), uri);
            WindowService_Host.Open();
            Console.WriteLine("Host Open Sucessfully ...");
            Console.ReadLine();
            if (WindowService_Host != null)
            {
                WindowService_Host.Close();
            }
        }
    }
}
