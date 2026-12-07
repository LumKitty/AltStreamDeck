using AltStreamLib.EventSub.Chat.Models;
using CommandLine;
using CommandLine.Text;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using streamdeck_client_csharp;
using streamdeck_client_csharp.Events;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Runtime;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using static AltStreamDeck.Functions;
using static AltStreamDeck.AltStream;
using System.IO;

// Feature request discussion: https://discord.com/channels/1542651792603611196/1542651793731752058/1577757459034931383

namespace TestPlugin {
    class Program {
        static ManualResetEvent connectEvent = new ManualResetEvent(false);
        static ManualResetEvent disconnectEvent = new ManualResetEvent(false);
        //static Dictionary<string, JObject> settings = new Dictionary<string, JObject>();
        static JObject globalSettings = new JObject();

        static StreamDeckConnection connection;

        public class Options {
            [Option("port", Required = true, HelpText = "The websocket port to connect to", SetName = "port")]
            public int Port { get; set; }

            [Option("pluginUUID", Required = true, HelpText = "The UUID of the plugin")]
            public string PluginUUID { get; set; }

            [Option("registerEvent", Required = true, HelpText = "The event triggered when the plugin is registered?")]
            public string RegisterEvent { get; set; }

            [Option("info", Required = true, HelpText = "Extra JSON launch data")]
            public string Info { get; set; }
        }

        // StreamDeck launches the plugin with these details
        // -port [number] -pluginUUID [GUID] -registerEvent [string?] -info [json]
        static void Main(string[] args) {
            // Uncomment this line of code to allow for debugging
            // while (!System.Diagnostics.Debugger.IsAttached) { System.Threading.Thread.Sleep(100); }

            // The command line args parser expects all args to use `--`, so, let's append
            try { 
                File.WriteAllText(LogFileName, "AltStreamDeck started");
                foreach (string arg in args) {
                    Log(arg);
                }

                for (int count = 0; count < args.Length; count++) {
                    if (args[count].StartsWith("-") && !args[count].StartsWith("--")) {
                        args[count] = $"-{args[count]}";
                    }
                }

                Parser parser = new Parser((with) => {
                    with.EnableDashDash = true;
                    with.CaseInsensitiveEnumValues = true;
                    with.CaseSensitive = false;
                    with.IgnoreUnknownArguments = true;
                    with.HelpWriter = Console.Error;
                });

                ParserResult<Options> options = parser.ParseArguments<Options>(args);
                options.WithParsed<Options>(o => RunPlugin(o));
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        static void RunPlugin(Options options) {

            connection = new StreamDeckConnection(options.Port, options.PluginUUID, options.RegisterEvent);

            connection.OnConnected += Connection_OnConnected;
            connection.OnDisconnected += Connection_OnDisconnected;
            connection.OnApplicationDidLaunch += Connection_OnApplicationDidLaunch;
            connection.OnApplicationDidTerminate += (sender, args) => { Log($"App Terminate: {args.Event.Payload.Application}"); Log($"App Terminate: {args.Event.Payload.Application}"); };

            connection.OnKeyDown += Connection_OnKeyDown;
            connection.OnDidReceiveSettings += Connection_OnDidReceiveSettings;
            connection.OnDidReceiveGlobalSettings += Connection_OnDidReceiveGlobalSettings;

            connection.OnWillDisappear += (sender, args) => {
                /*
                lock (settings) {
                    if (settings.ContainsKey(args.Event.Context)) {
                        settings.Remove(args.Event.Context);
                    }
                }
                */
            };

            // Start the connection

            Log("Connecting to streamdeck");
            connection.Run();

            Log("Waiting for something to happen");
            if (connectEvent.WaitOne(TimeSpan.FromSeconds(10))) {
                // We connected, loop every second until we disconnect
                Log("Connected to streamdeck");
                while (!disconnectEvent.WaitOne(TimeSpan.FromMilliseconds(1000))) {
                    // do fuck all
                }
            }
            Log("Reached end of program (should never see this)");
        }

        private static void Connection_OnConnected(object sender, EventArgs e) {
            connectEvent.Set();
            connection.GetGlobalSettingsAsync();
        }

        private static void Connection_OnDidReceiveGlobalSettings(object sender, StreamDeckEventReceivedEventArgs<DidReceiveGlobalSettingsEvent> e) {
            lock (globalSettings) {
                globalSettings = e.Event.Payload.Settings;
                if (globalSettings == null) {
                    globalSettings = new JObject();
                }
                if (globalSettings.ContainsKey("StreamPwd")) {
                    AltStreamDeck.AltStream.Password = globalSettings["StreamPwd"].ToString();
                }
                if (globalSettings["BotToken"].ToString() != AltStreamDeck.AltStream.BotToken) {
                    AltStreamDeck.AltStream.Connect(globalSettings["BotToken"].ToString());
                }
            }
            Log(Newtonsoft.Json.JsonConvert.SerializeObject(e));
        }

        private static void Connection_OnDisconnected(object sender, EventArgs e) {
            Log("Received disconnect event");
            Log(Newtonsoft.Json.JsonConvert.SerializeObject(e));
            disconnectEvent.Set();
        }

        private static async void Connection_OnDidReceiveSettings(object sender, StreamDeckEventReceivedEventArgs<DidReceiveSettingsEvent> e) {
            try {
                /*
                switch (e.Event.Action) {
                    case "uk.lum.altstreamdeck.setgame":
                        Log(Newtonsoft.Json.JsonConvert.SerializeObject(e.Event.Payload));
                        JToken GetGame = "";
                        if (e.Event.Payload.Settings.TryGetValue("GetGame", out GetGame)) {
                            if (GetGame.ToString() == "1") {
                                Log("(Set Game) Getting current game");
                                AltStreamLib.Api.Models.Live.Game CurrentGame = await AltApiClient.GetCurrentGame("LumKitty");
                                e.Event.Payload.Settings["GameID"] = 69;
                                e.Event.Payload.Settings["GetGame"] = "0";
                                Log($"(Set Game) Setting game to {CurrentGame.Id} ({CurrentGame.Name})");
                                await connection.SetSettingsAsync(e.Event.Payload.Settings, e.Event.Context);
                                Log($"(Set Game) Done");
                            }
                        }
                        break;
                }
                */
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        private static async void Connection_OnKeyDown(object sender, StreamDeckEventReceivedEventArgs<KeyDownEvent> e) {
            try {
                Log(Newtonsoft.Json.JsonConvert.SerializeObject(e));
                Log("Checking action value");
                switch (e.Event.Action) {
                    case "uk.lum.altstreamdeck.sendchat":
                        Log("(Send Chat) Parsing payload");
                        Log(Newtonsoft.Json.JsonConvert.SerializeObject(e.Event.Payload));
                        Log("Sending message");
                        AltStreamDeck.AltStream.SendChatMessage(e.Event.Payload.Settings["ChatMessage"].ToString());
                        break;
                    case "uk.lum.altstreamdeck.setgame":
                        
                        Log(Newtonsoft.Json.JsonConvert.SerializeObject(e.Event.Payload));
                        string StreamTitle = "";
                        string GameID      = "";
                        int intGameID;

                        JToken Temp;
                        if (e.Event.Payload.Settings.TryGetValue("StreamTitle",out Temp)) { StreamTitle = Temp.ToString(); }
                        if (e.Event.Payload.Settings.TryGetValue("GameID",     out Temp)) { GameID      = Temp.ToString(); }
                        
                        if (!String.IsNullOrEmpty(StreamTitle)) {
                            Log($"Setting stream title to {StreamTitle}");
                            bool Result = await AltApiClient.ChangeStreamTitleAsync(StreamTitle);
                            Log(Result.ToString());
                        }
                        if (!String.IsNullOrEmpty(GameID) && int.TryParse(GameID, out intGameID)) {
                            bool Adult = false;
                            bool AI = false;
                            bool AITools = false;

                            bool.TryParse(e.Event.Payload.Settings["Adult"].ToString(),   out Adult);
                            bool.TryParse(e.Event.Payload.Settings["AI"].ToString(),      out AI);
                            bool.TryParse(e.Event.Payload.Settings["AITools"].ToString(), out AITools);

                            Log($"Setting Game to {intGameID} (Adult:{Adult}, AI:{AI}, Tools {AITools})");
                            AltStreamLib.Api.Models.Auth.RequestResponse Result = await AltApiClient.ChangeStreamGameAsync(intGameID, Adult, AI, null, AITools);
                            Log(Newtonsoft.Json.JsonConvert.SerializeObject(Result));
                        }
                        Log("Done");
                        break;
                    case "uk.lum.altstreamdeck.shoutoutraider":
                        if (!String.IsNullOrEmpty(LastRaider)) {
                            Log($"Shouting out: {LastRaider}");
                            await AltApiClient.SendShoutoutAsync(ChannelName, LastRaider);
                        } else {
                            Log("No-one has raided yet");
                        }
                        break;
                }
            } catch (Exception Ex) {
                Log("ERROR: " + Ex.ToString());
            }
        }

        private static void Connection_OnApplicationDidLaunch(object sender, StreamDeckEventReceivedEventArgs<ApplicationDidLaunchEvent> e) {
            
        }
    }
}
