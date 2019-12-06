using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;
using WcfServicePayInfo.App_Data;

namespace WcfServicePayInfo.Class
{
    [DataContract]
    public class Fls
    {
        [DataMember(IsRequired = true, Order = 1)]
        public string LS
        {
            get;
            set;
        }

        [DataMember(IsRequired = false, Order = 2)]
        public string ADDRESS
        {
            get;
            set;
        }

        [DataMember(IsRequired = false, Order = 3)]
        public string ROOM

        {
            get;
            set;
        }

        [DataMember(IsRequired = false, Order = 4)]
        public bool STATUS
        {
            get;
            set;

        }

        [DataMember(IsRequired = false, Order = 5)]
        public string MESSEGEERROR

        {
            get;
            set;
        }
    }
   


}