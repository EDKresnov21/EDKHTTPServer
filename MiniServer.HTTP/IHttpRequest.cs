public interface IHttpRequest { 
    HttpRequestMethod RequestMethod { get; }
    string Path { get; }
}