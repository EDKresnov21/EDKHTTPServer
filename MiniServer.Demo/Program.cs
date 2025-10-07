using MiniServer.HTTP;
using System;

public class Program {
    public static void Main(string[] args) {
        IServerRoutingTable serverRoutingTable = new ServerRoutingTable();

        serverRoutingTable.Add(
            HttpRequestMethod.Get,
            path: "/", 
            func: request => new HomeController().Index(request)
        );

        Server server = new Server(port: 8000, serverRoutingTable);
        server.Run();
    }
}