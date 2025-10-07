public class HttpRequest : IHttpRequest {
    public HttpRequestMethod RequestMethod { get; private set; } = HttpRequestMethod.Get;
    public string Path { get; private set; } = "/";
    
    // In a real server, this parses the raw request string. For this demo, we assume valid input.
    public HttpRequest(string requestString) { /* Simple parsing logic goes here */ } 
}