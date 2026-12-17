
using System;
using System.IO;
using System.Net;
using System.Configuration;

public class APILogin
{
    public string AuthenticateGSP()
    {
        string url = ConfigurationManager.AppSettings["GSPAppUrl"];
        string appId = ConfigurationManager.AppSettings["GSPAppId"];
        string appSecret = ConfigurationManager.AppSettings["GSPAppSecret"];

        try
        {
            if (string.IsNullOrEmpty(url))
                return "Error: GSPAppUrl is missing in web.config.";

            // Enable TLS 1.2
            ServicePointManager.SecurityProtocol = (SecurityProtocolType)3072;

            ServicePointManager.Expect100Continue = false;

            HttpWebRequest request = (HttpWebRequest)WebRequest.Create(url);

            request.Method = "POST";
            request.ContentLength = 0;
            request.Accept = "application/json";
            request.Timeout = 30000;
            request.ReadWriteTimeout = 30000;

            request.Headers.Add("gspappid", appId);
            request.Headers.Add("gspappsecret", appSecret);

            using (HttpWebResponse response = (HttpWebResponse)request.GetResponse())
            {
                using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                {
                    return reader.ReadToEnd();
                }
            }
        }
        catch (WebException ex)
        {
            string error = "Connection Error: " + ex.Message;

            if (ex.Response != null)
            {
                using (HttpWebResponse response = (HttpWebResponse)ex.Response)
                {
                    using (StreamReader reader = new StreamReader(response.GetResponseStream()))
                    {
                        error += " | HTTP Status: " + (int)response.StatusCode + " | Response: " + reader.ReadToEnd();
                    }
                }
            }

            return error;
        }
        catch (Exception ex)
        {
            return "Error: " + ex.Message;
        }
    }
}
