public class HttpResponseStatusCode {
    public static readonly HttpResponseStatusCode Ok = new HttpResponseStatusCode(200);
    public static readonly HttpResponseStatusCode SeeOther = new HttpResponseStatusCode(303);
    public static readonly HttpResponseStatusCode NotFound = new HttpResponseStatusCode(404);
    public static readonly HttpResponseStatusCode BadRequest = new HttpResponseStatusCode(400);
    public static readonly HttpResponseStatusCode InternalServerError = new HttpResponseStatusCode(500);

    public int Value { get; private set; }
    private HttpResponseStatusCode(int value) { this.Value = value; }
}