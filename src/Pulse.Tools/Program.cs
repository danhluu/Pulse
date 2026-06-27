using System.Diagnostics;
using System.Net;
using System.Net.Sockets;
using System.Text;
using Google.Apis.Auth.OAuth2;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;
using Google.Apis.Gmail.v1;

namespace Pulse.Tools;

public static class Program
{
    public static async Task Main(string[] args)
    {
        Console.WriteLine("Pulse Gmail OAuth Helper");
        Console.WriteLine("========================");
        Console.WriteLine("This tool will help you get a refresh token for Gmail.");
        Console.WriteLine("You need a Google Cloud Project with OAuth Credentials.");
        Console.WriteLine();
        
        Console.Write("Enter Client ID: ");
        var clientId = Console.ReadLine()?.Trim();
        
        Console.Write("Enter Client Secret: ");
        var clientSecret = Console.ReadLine()?.Trim();
        
        if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret))
        {
            Console.WriteLine("Client ID and Secret are required.");
            return;
        }

        try
        {
            await RunOAuthFlowAsync(clientId, clientSecret);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"Error: {ex.Message}");
        }
    }

    private static async Task RunOAuthFlowAsync(string clientId, string clientSecret)
    {
        var redirectUri = "http://localhost:5080/api/connectors/gmail/callback";
        
        // Setup local listener for the callback
        using var listener = new HttpListener();
        listener.Prefixes.Add(redirectUri + "/");
        listener.Start();

        var secrets = new ClientSecrets
        {
            ClientId = clientId,
            ClientSecret = clientSecret
        };

        var flow = new GoogleAuthorizationCodeFlow(new GoogleAuthorizationCodeFlow.Initializer
        {
            ClientSecrets = secrets,
            Scopes = new[] { GmailService.Scope.GmailReadonly }
        });

        var codeRequest = flow.CreateAuthorizationCodeRequest(redirectUri);
        var authUrl = codeRequest.Build().ToString();

        Console.WriteLine("\nOpening browser for authorization...");
        Console.WriteLine($"If it doesn't open automatically, navigate to: \n{authUrl}\n");

        OpenBrowser(authUrl);

        Console.WriteLine("Waiting for authorization...");

        // Wait for the browser to redirect
        var context = await listener.GetContextAsync();
        
        // Extract the code
        var code = context.Request.QueryString["code"];
        var error = context.Request.QueryString["error"];

        if (!string.IsNullOrEmpty(error))
        {
            WriteResponse(context.Response, $"Authorization error: {error}");
            return;
        }

        if (string.IsNullOrEmpty(code))
        {
            WriteResponse(context.Response, "No authorization code found.");
            return;
        }

        WriteResponse(context.Response, "Authorization successful! You can close this window and return to the console.");
        
        // Exchange code for token
        Console.WriteLine("\nExchanging code for token...");
        var tokenResponse = await flow.ExchangeCodeForTokenAsync(
            "user", 
            code, 
            redirectUri, 
            CancellationToken.None);

        Console.WriteLine("\n=== SUCCESS ===");
        Console.WriteLine("Copy the following token to your appsettings.json:");
        Console.WriteLine();
        Console.WriteLine(tokenResponse.RefreshToken);
        Console.WriteLine();
        Console.WriteLine("Note: Keep this token secure!");
    }

    private static void OpenBrowser(string url)
    {
        try
        {
            Process.Start(new ProcessStartInfo(url) { UseShellExecute = true });
        }
        catch
        {
            // Browser might not open automatically on all platforms
        }
    }

    private static void WriteResponse(HttpListenerResponse response, string message)
    {
        var buffer = Encoding.UTF8.GetBytes($"<html><body><h3>{message}</h3></body></html>");
        response.ContentLength64 = buffer.Length;
        response.OutputStream.Write(buffer, 0, buffer.Length);
        response.OutputStream.Close();
    }
}
