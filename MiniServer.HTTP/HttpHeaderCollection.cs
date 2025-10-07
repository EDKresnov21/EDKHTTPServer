using System.Collections.Generic;
public class HttpHeaderCollection {
    private readonly Dictionary<string, HttpHeader> headers = new Dictionary<string, HttpHeader>();
    public void AddHeader(HttpHeader header) { this.headers[header.Name] = header; }
}