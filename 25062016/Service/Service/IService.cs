using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.Text;

namespace Service
{
    [ServiceContract]
    public interface IService
    {
        [OperationContract]
        void GetInfo(ref string strVolumeSerial, ref string strSystemName);
    }
}
