public interface IHttpResponse { 
    byte[] Content { get; set; }
    HttpHeaderCollection Headers { get; }
    HttpResponseStatusCode StatusCode { get; }
    byte[] GetBytes(); // Assumed to generate the full response string as bytes
}