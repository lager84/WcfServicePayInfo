using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WcfServicePayInfo.Class;

namespace WcfServicePayInfo
{



    // ПРИМЕЧАНИЕ. Команду "Переименовать" в меню "Рефакторинг" можно использовать для одновременного изменения имени интерфейса "IService1" в коде и файле конфигурации.
    [ServiceContract]



    public interface IServicePayInfo
    {



        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "find/", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        Fls find(Fls lc_fkey);

        [OperationContract]
        [WebInvoke(Method = "POST", UriTemplate = "create_pay/", RequestFormat = WebMessageFormat.Json, ResponseFormat = WebMessageFormat.Json)]
        Create_Pay create_pay(Create_Pay crete_Pay);





    }

    





}
