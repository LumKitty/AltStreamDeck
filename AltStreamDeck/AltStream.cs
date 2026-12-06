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
        internal static bool Connected = false;

        internal static async void Connect(string _BotToken) {
            try {
                BotToken = _BotToken;
                if (AltApiClient != null) { AltApiClient.Dispose(); }
                if (AltEventClient != null) { AltEventClient.Dispose(); }
                AltApiClient = new ApiClient(BotToken);
                
                Bearer bearer = await AltApiClient.GetTokenBearerAsync(BotToken);
                ChannelName = bearer.Channel;
                AltEventClient = new EventSubClient(ChannelName, BotToken);

                AltEventClient.OnConnected += AltEventClient_OnConnected;
                AltEventClient.OnDisconnected += AltEventClient_OnDisconnected;
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        private static void AltEventClient_OnDisconnected() {
            Connected = false;
        }

        private static void AltEventClient_OnConnected() {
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
