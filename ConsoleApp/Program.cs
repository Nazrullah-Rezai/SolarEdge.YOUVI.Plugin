// See https://aka.ms/new-console-template for more information
using RestSharp;
using YOUVI.SDK.DevicePlugins.Connector;

class Program
{
    static async Task Main(string[] args)
    {
        ImportPlugin();
        Console.ReadKey();
    }
    public static async void ImportPlugin()
    {
        var client = new RestSharp.RestClient(); // create Http client 
        var request = new RestRequest("http://localhost:31223/api/v4/plugins", Method.Post);  // create Postrequest to youvi API
        request.AlwaysMultipartFormData = true; // For data upload
        request.AddFile("zippedPlugin", "C:\\Users\\NazrullahRezai\\Desktop\\Abschlussprojekt_2025\\SolarEdge.zip"); // EDIT path
        RestResponse response = await client.ExecuteAsync(request);
        Console.WriteLine(response.Content);
    }

}


//class Program
//{
//    static async Task Main(string[] args)
//    {
//        YouviConnection youviConnection = new YouviConnection(true);

//        youviConnection.AddPlugin<SolarEdge.YOUVI.Plugin.SolarEdgePlugin>(Guid.Parse("11373b2e-eb4c-4dc7-84da-65798cf94c5a"));

//        await youviConnection.KeepAlive();
//    }
//}
