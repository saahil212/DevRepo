using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Threading;
using System.Text;      // for using "Encoding.UTF8.GetBytes(data);"

namespace SSEWebApp
{
    /// <summary>
    /// Summary description for SseHandler
    /// </summary>
    public class SseHandler : IHttpHandler
    {

        public void ProcessRequest(HttpContext context)
       {
            context.Response.ContentType = "text/event-stream";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore();
            context.Response.BufferOutput = false;

            for (int i = 1; i <= 10; i++)
            {
                string data = "data: Message " +i + " from server at " + DateTime.Now + " \n\n";
                byte[] bytes = Encoding.UTF8.GetBytes(data);

                context.Response.OutputStream.Write(bytes, 0, bytes.Length);
                context.Response.Flush();

                Thread.Sleep(1000);
            }
        }

        public bool IsReusable
        {
            get
            {
                return false;
            }
        }


        

    }
}