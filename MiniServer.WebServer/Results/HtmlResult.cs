using MiniServer.HTTP;
using System.Text;

public class HtmlResult : HttpResponse {
    public HtmlResult(string content, HttpResponseStatusCode responseStatusCode)
    : base(responseStatusCode) { 
        this.Headers.AddHeader(new HttpHeader(
            HttpHeader.ContentType, "text/html; charset=utf-8")); 
        this.Content = Encoding.UTF8.GetBytes(content); 
    }
}