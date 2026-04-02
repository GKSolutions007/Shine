namespace WindowsService
{
    #region using
    using System;
    using System.Net;
    using System.ServiceModel;
    using System.ServiceProcess;
    #endregion
    /// <summary>
    /// Host the service for that System Name(LAN)
    /// </summary>
    public partial class GKSService : ServiceBase
    {
        ServiceHost WindowService_Host;
        public GKSService()
        {
            InitializeComponent();
        }
        protected override void OnStart(string[] args)
        {
            string hostName =Dns.GetHostName ().ToUpper();
            Uri[] uri = new Uri[]
                {
                    new Uri ("http://"+hostName+":8001/Service"),
                    new Uri ("net.tcp://"+hostName+":8002/Service")
                };
            WindowService_Host = new ServiceHost(typeof(Service.Service),uri);
            WindowService_Host.Open();
        }
        protected override void OnStop()
        {
            if(WindowService_Host !=null )
            WindowService_Host.Close();
        }
    }
}
