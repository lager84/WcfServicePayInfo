using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Serialization;
using System.Security.Cryptography;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Text;
using WcfServicePayInfo.App_Data;
using WcfServicePayInfo.Class;

namespace WcfServicePayInfo
{
    // ПРИМЕЧАНИЕ. Команду "Переименовать" в меню "Рефакторинг" можно использовать для одновременного изменения имени класса "Service1" в коде, SVC-файле и файле конфигурации.
    // ПРИМЕЧАНИЕ. Чтобы запустить клиент проверки WCF для тестирования службы, выберите элементы Service1.svc или Service1.svc.cs в обозревателе решений и начните отладку.
    public class Service1 : IServicePayInfo
    {
        //Информация по ЛС
        public Fls find(Fls LS)
        {


            try
            {

                MATORIN_Q db = new MATORIN_Q();

                var address = db.usp_Get_Adddress_by_LS(LS.LS.ToString()).FirstOrDefault();

                if (address != null)
                {
                    return new Fls
                    {
                        LS = address.SCORE_ID,
                        ADDRESS = address.OBJECT_ADRESS,
                        ROOM = address.ROOM_NUMBER,
                        STATUS = true
                    };
                }                
                else
                {
                    return new Fls
                    {
                        STATUS = false,
                        MESSEGEERROR = "Лицевой счет не найден!"

                    };
                }
            }
            catch
            {

                return new Fls
                {
                    STATUS = false,
                    MESSEGEERROR = "Сервисная ошибка!"

                };

           }
        }

       
        //Добавление оплаты
        public Create_Pay create_pay(Create_Pay create_Pay)
        {
            try
            {
                TestDBEntities db = new TestDBEntities();
                DateTime tval;
                //Вычисляем контрольную сумму MD5

                Byte[] originalBytes;
                Byte[] encodedBytes;
                string j = create_Pay.PAYDATE + create_Pay.PAYTIME + create_Pay.SOURCE + create_Pay.PAYSUMM + create_Pay.PAYSUMMFEE + create_Pay.LS + create_Pay.FIO + create_Pay.CUSTOM + create_Pay.FILENAME;
                MD5 md5h = MD5.Create();
                originalBytes = ASCIIEncoding.Default.GetBytes(j);
                encodedBytes = md5h.ComputeHash(originalBytes);
                string cw = System.Text.RegularExpressions.Regex.Replace(BitConverter.ToString(encodedBytes), "-", "").ToLower();

                if (create_Pay.CHECKWORD != cw )//|| !DateTime.TryParse(create_Pay.PAYDATE + " " + create_Pay.PAYTIME, out tval) || (create_Pay.PAYDATE == null  ||  create_Pay.PAYTIME == null || create_Pay.SOURCE == null  || create_Pay.PAYSUMM == null  || create_Pay.PAYSUMMFEE == null  || create_Pay.LS == null  || create_Pay.FIO == null || create_Pay.CUSTOM == null || create_Pay.FILENAME==null))
                {
                    return new Create_Pay
                    {
                        STATUS = false,
                        CHECKWORD = cw,
                        MESSEGEERROR = "Неправильная контрольная сумма!"

                    };
                }
                else if(!DateTime.TryParse(create_Pay.PAYDATE + " " + create_Pay.PAYTIME, out tval))
                {
                    return new Create_Pay
                    {
                        STATUS = false,
                        CHECKWORD = cw,
                        MESSEGEERROR = "Неправильный формат Даты/Времени!"

                    };
                }
                else if(create_Pay.PAYDATE == null || create_Pay.PAYTIME == null || create_Pay.SOURCE == null || create_Pay.PAYSUMM == null || create_Pay.PAYSUMMFEE == null || create_Pay.LS == null || create_Pay.FIO == null || create_Pay.CUSTOM == null || create_Pay.FILENAME == null)
                {
                    return new Create_Pay
                    {
                        STATUS = false,
                        CHECKWORD = cw,
                        MESSEGEERROR = "Одно из обязательных полей не содержит значение!"

                    };

                }
                else
                {
                   

                    int paysum = create_Pay.PAYSUMM.Length - 2; // Проставить разделитель для сумм
                    int paysumfree = create_Pay.PAYSUMMFEE.Length - 2;

                    var cpay = db.usp_Insert_Pay_by_LS(create_Pay.PAYDATE, create_Pay.PAYTIME, create_Pay.SOURCE, create_Pay.PAYSUMM.Insert(paysum, ",") , create_Pay.PAYSUMMFEE.Insert(paysumfree,","), create_Pay.LS, create_Pay.FIO, create_Pay.CUSTOM, create_Pay.FILENAME).FirstOrDefault();
                    return new Create_Pay
                    {

                        PAYDATE = cpay.PayDate,
                        PAYTIME = cpay.PayTime,
                        SOURCE = cpay.Source,
                        PAYSUMM = cpay.PaySumm,
                        PAYSUMMFEE = cpay.PaySummFree,
                        LS = cpay.Ls,
                        FIO = cpay.FIO,
                        CUSTOM = cpay.Castom,
                        FILENAME = cpay.FileName,
                        STATUS = true,
                        CHECKWORD = cw
                        
                        
                    };
                }

            }
            catch
            {
                return new Create_Pay
                {
                    STATUS = false,
                    MESSEGEERROR = "Сервисная ошибка!"
                };
            }
        }
    }
}
