<%@ WebHandler Language="C#" Class="SseHandler" %>

using System;
using System.Web;
using WEB_DLL;
public class SseHandler : IHttpHandler {
    
    public void ProcessRequest (HttpContext context) {
        try
        {
            var streamer = new SseStreamer();
            streamer.Stream(context);
        }
        catch(Exception ex)
        {
            Console.WriteLine("error occured in Process REquest function " + ex.Message + ".\n stack trace:" + ex.StackTrace);
        }
        
    }
 
    public bool IsReusable {
        get {
            return false;
        }
    }

}