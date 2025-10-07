using MiniServer.HTTP;
using System.Net.Sockets;
using System.Threading.Tasks;
using System;
using System.Text;

public class ConnectionHandler {
    private readonly Socket client;
    private readonly IServerRoutingTable serverRoutingTable;

    public ConnectionHandler(Socket client, IServerRoutingTable serverRoutingTable) {
        CoreValidator.ThrowIfNull(client, nameof(client));
        CoreValidator.ThrowIfNull(serverRoutingTable, nameof(serverRoutingTable)); 
        this.client = client; 
        this.serverRoutingTable = serverRoutingTable;
    }

    public async Task ProcessRequestAsync() {
        try {
            var httpRequest = await this.ReadRequestAsync();

            if (httpRequest != null) {
                Console.WriteLine($"Processing: {httpRequest.RequestMethod} {httpRequest.Path}...");
                var httpResponse = this.HandleRequest(httpRequest);
                await this.PrepareResponseAsync(httpResponse);
            }
        } catch (BadRequestException e) {
            await this.PrepareResponseAsync(new TextResult(e.ToString(), HttpResponseStatusCode.BadRequest));
        } catch (Exception e) {
            await this.PrepareResponseAsync(new TextResult(e.ToString(), HttpResponseStatusCode.InternalServerError));
        }
        
        this.client.Shutdown(SocketShutdown.Both);
        this.client.Dispose();
    }

    private async Task<IHttpRequest> ReadRequestAsync() {
        var result = new StringBuilder();
        var data = new ArraySegment<byte>(new byte[1024]);
        
        while (true) { 
            int numberOfBytesRead = await this.client.ReceiveAsync(data.Array, SocketFlags.None); 

            if (numberOfBytesRead == 0) { 
                break;
            }

            var bytesAsString = Encoding.UTF8.GetString(data.Array, 0, numberOfBytesRead);
            result.Append(bytesAsString);

            if (numberOfBytesRead < 1023) {
                break; 
            }
        }

        if (result.Length == 0) { 
            return null;
        }

        return new HttpRequest(result.ToString()); 
    }

    private IHttpResponse HandleRequest(IHttpRequest httpRequest) {
        if (this.serverRoutingTable.Contains(httpRequest.RequestMethod, httpRequest.Path)) { 
            return this.serverRoutingTable.Get(httpRequest.RequestMethod, httpRequest.Path).Invoke(httpRequest);
        }

        return new TextResult(
            content: $"Route with method {httpRequest.RequestMethod} and path \"{httpRequest.Path}\" not found.",
            HttpResponseStatusCode.NotFound
        ); 
    }

    private async Task PrepareResponseAsync(IHttpResponse httpResponse) {
        byte[] byteSegments = httpResponse.GetBytes(); 
        await this.client.SendAsync(byteSegments, SocketFlags.None); 
    }
}