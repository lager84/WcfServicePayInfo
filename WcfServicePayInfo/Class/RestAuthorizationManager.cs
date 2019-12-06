using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.ServiceModel;
using System.ServiceModel.Web;
using System.Web;
using WcfServicePayInfo.App_Data;

namespace WcfServicePayInfo.Class
{
    public class RestAuthorizationManager : ServiceAuthorizationManager
    {
        protected override bool CheckAccessCore(OperationContext operationContext)
        {            
            var authHeader = WebOperationContext.Current.IncomingRequest.Headers["Authorization"];
            if ((authHeader != null) && (authHeader != string.Empty))
            {
                //var svcCredentials = System.Text.ASCIIEncoding.ASCII
                //    .GetString(Convert.FromBase64String(authHeader.Substring(6)))
                //    .Split(':');

                var svcCredentials = 
                    authHeader.Split(':');

                MATORIN_Q db = new MATORIN_Q();



                var user = new
                {
                    Name = svcCredentials[0],
                    Password = svcCredentials[1]                   
                };

                var prov = db.ACCOUNTs.Where(c => c.LOGIN == user.Name).Select(c => c).FirstOrDefault();

                if (prov == null)
                    throw new WebFaultException(HttpStatusCode.Unauthorized);

                if ((user.Name == prov.LOGIN  && user.Password == prov.PASSWORD))
                {                    
                    return true;
                }
                else
                {                   
                    return false;
                }
            }
            else
            {               
                WebOperationContext.Current.OutgoingResponse.Headers.Add("WWW-Authenticate: Basic realm=\"MyWCFService\"");
               
                throw new WebFaultException(HttpStatusCode.Unauthorized);
            }
        }
    }
}