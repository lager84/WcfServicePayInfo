using System;
using System.Collections.Generic;
using System.Collections.Specialized;
using System.IO;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Text;
using System.Threading.Tasks;
using System.Runtime.Serialization.Json;


namespace ClientPost
{
    class Program
    {
        [Serializable]
        class fls
        {
            public string LS { get; set; }
            
        }

        static void Main(string[] args)
        {
           // string uri = "http://localhost:54797/ServicePayInfo.svc/find/";
            // Проверка Find localhost:54797
           // string uri = "http://localhost:54797/ServicePayInfo.svc/create_pay/";

            //string uri = "http://localhost/WCFOutSide/ServicePayInfo.svc/find/";



            //string data = "{\"LS\":\"10005\"}";
            //WebClient webClient = new WebClient();
            //webClient.Headers["Content-type"] = "application/json";
            //webClient.Encoding = Encoding.UTF8;
            //webClient.Headers["Authorization"] = "paycity:p@ycitY2019";
            //string j = webClient.UploadString(uri, "POST", data);
            //string otvet;
            //otvet = j.ToString();
            //Console.WriteLine(otvet);
            //Console.ReadLine();


            //Проверка Create_Pay

            string uri = "http://localhost/WCFOutSide/ServicePayInfo.svc/create_pay/";

            string data = "{\"PAYDATE\":\"02.12.2019\",\"PAYTIME\":\"12:31\",\"SOURCE\":\"TestPAyInfo\",\"PAYSUMM\":\"100032\",\"PAYSUMMFEE\":\"100032\",\"LS\":\"11111\",\"FIO\":\"Иванов Иван Иванович\",\"CUSTOM\":\"\",\"FILENAME\":\"\",\"CHECKWORD\":\"8b0d9e822cf9755c027a68f6ec868fc0\" }";
            WebClient webClient = new WebClient();
            webClient.Headers["Content-type"] = "application/json";
            webClient.Encoding = Encoding.UTF8;
            webClient.Headers["Authorization"] = "paycity:p@ycitY2019";
            //  webClient.Credentials = new NetworkCredential("testuser", "testpassword");

            string j = webClient.UploadString(uri, "POST", data);
            string otvet;
            otvet = j.ToString();
            Console.WriteLine(otvet);
            Console.ReadLine();


        }


    }
}
