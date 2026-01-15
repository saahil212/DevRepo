using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading;
using System.Web; 
using SRNetLib;
using System.Data.SqlClient;  
//for using HTTPContext - added reference to syste.WEB in references 
namespace WEB_DLL
{
    public class SseStreamer
    {
        public void Stream(HttpContext context)
        { 
            context.Response.ContentType ="text/event-stream";
            context.Response.Cache.SetCacheability(HttpCacheability.NoCache);
            context.Response.Cache.SetNoStore(); 
            context.Response.BufferOutput =false ;
            //for (int i = 1; i <= 10; i++)
            //{
            //    if (!context.Response.IsClientConnected)
            //        break;

            //    string data = "data: Message " + i + " from server at " + DateTime.Now + "\n\n";
            //    byte[] bytes = Encoding.UTF8.GetBytes(data);

            //    context.Response.OutputStream.Write(bytes, 0, bytes.Length);
            //    context.Response.Flush();

            //    Thread.Sleep(1000);
            //}


            var processes = new[]
            {
                new { Name = "Validate Address Map", Proc = "SP4_AddrMap" },
                new { Name = "Create Hotel MAster", Proc = "SP4_HotelMSt" },
                new { Name = "Generate User Parameter", Proc = "SP4_UserParam " }
            };

            var conn = new SRNetLib.clsSConnectDB();
            SqlConnection con1 = new SqlConnection();
            con1 = conn.fnDBConnection(); 
            //conn.Open("YOUR_CONNECTION_STRING");

            foreach (var p in processes)    
            {
                if (!context.Response.IsClientConnected)
                    break;

                // 🔹 Running
                SendEvent(context, p.Name, "running");

                try
                {
                    //ExecuteStoredProcedure(conn, p.Proc);

                    // 🔹 Success
                    SendEvent(context, p.Name, "success");
                }
                catch (Exception ex)
                {
                    // 🔴 Failure
                    SendEvent(context, p.Name, "failed", ex.Message);

                    // ❌ HARD STOP – no more procedures
                    break;
                }

                Thread.Sleep(500); // optional pacing
            }

            con1.Close();  

        } // End of Strean procedure

        private void ExecuteStoredProcedure(SqlConnection conn, string procName)
        {
             
            using (SqlCommand cmd = new System.Data.SqlClient.SqlCommand(procName,conn))     
            {
                cmd.ExecuteNonQuery(); 
            };

            
        } // end of Execute Stored procedure


        private void SendEvent(HttpContext context, string process, string status, string error = null)
        {
            string json ="{\"process\":\""+process+"\"," +
                "\"status\":\""+status+ "\"" +
                (error != null ? ",\"error\":\""+error+"\"" : "") +
                "}";

            string sseData = "data:"+json+"\n\n";
            byte[] bytes = Encoding.UTF8.GetBytes(sseData);

            context.Response.OutputStream.Write(bytes, 0, bytes.Length);
            context.Response.Flush();
        
        }

    }
}
