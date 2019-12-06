using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Web;

namespace WcfServicePayInfo.Class
{
    [DataContract]
    public class Create_Pay
    {
        [DataMember(IsRequired = true, Order = 1)]
        public string PAYDATE { get; set; }
        [DataMember(IsRequired = true, Order = 2)]
        public string PAYTIME { get; set; }
        [DataMember(IsRequired = true, Order = 3)]
        public string SOURCE { get; set; }
        [DataMember(IsRequired = true, Order = 4)]
        public string PAYSUMM { get; set; }
        [DataMember(IsRequired = true, Order = 5)]
        public string PAYSUMMFEE { get; set; }
        [DataMember(IsRequired = true, Order = 6)]
        public string LS { get; set; }
        [DataMember(IsRequired = true, Order = 7)]
        public string FIO { get; set; }
        [DataMember(IsRequired = true, Order = 8)]
        public string CUSTOM { get; set; }
        [DataMember(IsRequired = true, Order = 9)]
        public string FILENAME { get; set; }
        [DataMember(IsRequired = false, Order = 10)]
        public bool STATUS { get; set; }
        [DataMember(IsRequired = true, Order = 11)]
        public string CHECKWORD { get; set; }
        [DataMember(IsRequired = false, Order = 12)]
        public string MESSEGEERROR{get;set;}
    }
}