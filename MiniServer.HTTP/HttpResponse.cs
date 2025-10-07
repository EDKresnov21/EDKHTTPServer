using System.Text;
public class HttpResponse : IHttpResponse {
    public HttpHeaderCollection Headers { get; private set; } = new HttpHeaderCollection();
    public byte[] Content { get; set; }
    public HttpResponseStatusCode StatusCode { get; private set; }

    public HttpResponse(HttpResponseStatusCode responseStatusCode) {
        this.StatusCode = responseStatusCode;
    }
    
    // Simplistic GetBytes implementation for the demo (needs full response line/headers/body implementation in a real server)
    public byte[] GetBytes() { return Encoding.UTF8.GetBytes("HTTP/1.1 " + this.StatusCode.Value + " OK\r\n\r\n" + (this.Content != null ? Encoding.UTF8.GetString(this.Content) : "")); }
}