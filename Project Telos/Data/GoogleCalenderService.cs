using Google.Apis.Auth.OAuth2;
using Google.Apis.Calendar.v3;
using Google.Apis.Services;
using Google.Apis.Util.Store;
using Project_Telos.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using Microsoft.Maui.Authentication;
using Google.Apis.Auth.OAuth2.Flows;
using Google.Apis.Auth.OAuth2.Responses;

namespace Project_Telos.Data
{
    internal class GoogleCalendarService
    {
        private static string[] Scopes = { CalendarService.Scope.Calendar };
        private const string ApplicationName = "Project Telos";
        private const string ClientSecretFileName = "client_secret_1088447803150-ker7psuf7uebuof7esugl71kg4f613ge.apps.googleusercontent.com.json";
        private const string TokenStoreFolder = "ProjectTelos.TokenStore";

        public async Task<CalendarService> AuthenticateAsync(string redirectUri = "com.companyname.projecttelos:/oauth2redirect")
        {
            try
            {
                using var stream = await FileSystem.OpenAppPackageFileAsync(ClientSecretFileName);

                // Ensure writable token folder on device
                var tokenPath = Path.Combine(FileSystem.AppDataDirectory, TokenStoreFolder);
                Directory.CreateDirectory(tokenPath);

                var clientSecrets = GoogleClientSecrets.FromStream(stream).Secrets;

                // Create flow with a FileDataStore so tokens persist
                var initializer = new GoogleAuthorizationCodeFlow.Initializer
                {
                    ClientSecrets = clientSecrets,
                    Scopes = Scopes,
                    DataStore = new FileDataStore(tokenPath, true)
                };

                var flow = new GoogleAuthorizationCodeFlow(initializer);

                // Build the authorization URL
                var authRequest = flow.CreateAuthorizationCodeRequest(redirectUri);
                var authUri = new Uri(authRequest.Build().AbsoluteUri);

                // Open system browser via MAUI WebAuthenticator and capture the redirect containing the code
                var webResult = await WebAuthenticator.Default.AuthenticateAsync(authUri, new Uri(redirectUri));
                if (!webResult.Properties.TryGetValue("code", out var code) || string.IsNullOrEmpty(code))
                {
                    throw new InvalidOperationException("OAuth flow did not return an authorization code.");
                }

                // Exchange the authorization code for tokens and create a UserCredential
                TokenResponse token = await flow.ExchangeCodeForTokenAsync("user", code, redirectUri, CancellationToken.None);
                var credential = new UserCredential(flow, "user", token);

                return new CalendarService(new BaseClientService.Initializer()
                {
                    HttpClientInitializer = credential,
                    ApplicationName = ApplicationName,
                });
            }
            catch (Exception ex)
            {
                System.Diagnostics.Debug.WriteLine($"Google auth failed (full): {ex}");
                throw new InvalidOperationException(
                    $"Google authentication failed. Ensure the client secret file '{ClientSecretFileName}' is packaged in Resources\\Raw and that you registered and use a mobile redirect URI. Full error: {ex.Message}",
                    ex);
            }
        }

        public async Task<List<CalenderItem>> GetUpcomingEventsAsync(int maxResults = 50)
        {
            var result = new List<CalenderItem>();

            // Example: pass the same redirect URI you registered in Google Console
            var service = await AuthenticateAsync();

            var request = service.Events.List("primary");
            // use the DateTimeOffset-based property to avoid obsolete API
            request.TimeMinDateTimeOffset = DateTimeOffset.UtcNow;
            request.ShowDeleted = false;
            request.SingleEvents = true;
            request.OrderBy = EventsResource.ListRequest.OrderByEnum.StartTime;
            request.MaxResults = maxResults;

            var events = await request.ExecuteAsync();
            if (events?.Items == null) return result;

            foreach (var ev in events.Items)
            {
                // Avoid the obsolete DateTime property by parsing raw values.
                var startRaw = ev.Start?.DateTimeRaw ?? ev.Start?.Date;
                var endRaw = ev.End?.DateTimeRaw ?? ev.End?.Date;

                DateTime start = DateTime.MinValue;
                DateTime end = DateTime.MinValue;

                if (!string.IsNullOrEmpty(startRaw) && DateTimeOffset.TryParse(startRaw, out var sDto))
                    start = sDto.LocalDateTime;

                if (!string.IsNullOrEmpty(endRaw) && DateTimeOffset.TryParse(endRaw, out var eDto))
                    end = eDto.LocalDateTime;

                result.Add(new CalenderItem
                {
                    EventId = ev.Id,
                    Title = ev.Summary ?? string.Empty,
                    Start = start,
                    End = end,
                    Location = ev.Location,
                    Description = ev.Description,
                    IsAllDay = ev.Start?.Date != null
                });
            }

            return result;
        }
    }
}
