using AltStreamLib.Api;
using AltStreamLib.Api.Models.v2;
using AltStreamLib.EventSub;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using static AltStreamDeck.Functions;

namespace AltStreamDeck {
    internal static class AltStream {
        internal static EventSubClient AltEventClient;
        internal static ApiClient AltApiClient;
        internal static string ChannelName = "";
        internal static string BotToken = "";
        internal static string Password = "";
        internal static bool Connected = false;

        internal static string LastRaider = "";

        internal static async void Connect(string _BotToken) {
            try {
                Log("Connecting to altstream");
                BotToken = _BotToken;
                if (AltApiClient != null) { AltApiClient.Dispose(); }
                if (AltEventClient != null) { AltEventClient.Dispose(); }
                
                AltApiClient = new ApiClient(BotToken);
                
                Bearer bearer = await AltApiClient.GetTokenBearerAsync(BotToken);
                ChannelName = bearer.Channel;
                if (!String.IsNullOrEmpty(Password)) {
                    Log($"Password found, upgrading authentication {Password.Length}");
                    string Result = await AltApiClient.AuthenticateAsync(ChannelName, Password);
                    Log(Result.Length.ToString());
                    await AltApiClient.GetStreamKeyAsync();
                }

                Log($"Connected as {Newtonsoft.Json.JsonConvert.SerializeObject(AltApiClient.Session.ToString())}");

                Log($"Connecting to {ChannelName}");
                AltEventClient = new EventSubClient(ChannelName, BotToken);

                AltEventClient.OnConnected += AltEventClient_OnConnected;
                AltEventClient.OnDisconnected += AltEventClient_OnDisconnected;
                AltEventClient.OnTimeout += AltEventClient_OnTimeout;
                AltEventClient.OnRaidReceived += AltEventClient_OnRaidReceived;
                AltEventClient.OnMessageReceived += AltEventClient_OnMessageReceived;
                Log("Connected");
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        private static void AltEventClient_OnMessageReceived(AltStreamLib.EventSub.Chat.Models.Data obj) {
            
        }

        private static void AltEventClient_OnRaidReceived(AltStreamLib.EventSub.Chat.Models.Data obj) {
            try {
                Log(Newtonsoft.Json.JsonConvert.SerializeObject(obj));
                LastRaider = obj.Raid.From.ChannelName;
                Log($"Raided by {LastRaider}");
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        private static void AltEventClient_OnTimeout() {
            Log("Timed out from AltStream, reconnecting");
        }

        private static void AltEventClient_OnDisconnected() {
            Log("Disconnected from AltStream");
            Connected = false;
        }

        private static void AltEventClient_OnConnected() {
            Log("Connected to AltStream");
            Connected = true;
        }

        internal static async void SendChatMessage(string Message) {
            try {
                await AltApiClient.SendChatMessageAsync(ChannelName, Message); // AltAPI depends on System.Memory.dll and Beat Sabe
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

    }
}
