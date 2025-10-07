public class HttpHeader {
    public const string ContentType = "Content-Type";
    public const string Location = "Location";
    public string Name { get; private set; }
    public string Value { get; private set; }
    public HttpHeader(string name, string value) { this.Name = name; this.Value = value; }
}