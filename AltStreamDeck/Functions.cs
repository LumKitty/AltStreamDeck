using AltStreamLib.EventSub.Chat.Models;
using AltStreamLib.Logging;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net;
using System.Runtime;
using System.Text;
using System.Threading.Tasks;

namespace AltStreamDeck {
    internal static class Functions {

        internal static AltStreamLib.Logging.Logger logger;
        internal static string LogFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AltStreamDeck.log");
        internal static readonly Image imgAltStreamLogo = Image.FromFile(Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Images", "AltStreamLogo.png"));

        internal static void Log(string Message) {
            if (!String.IsNullOrEmpty(AltStream.BotToken)) { Message = Message.Replace(AltStream.BotToken, "******BOT" + AltStream.BotToken.Length.ToString()+"******"); }
            if (!String.IsNullOrEmpty(AltStream.Password)) { Message = Message.Replace(AltStream.Password, "******STR" + AltStream.Password.Length.ToString()+"******"); }
            //File.AppendAllText(LogFileName, Message+"\n");
            Console.WriteLine(Message);
            System.Diagnostics.Debug.WriteLine(Message);
        }

        internal static void LogInit() {
            //File.WriteAllText(LogFileName, "AltStreamDeck started\n");
            logger = new AltStreamLib.Logging.Logger();
            logger.OnLog += Logger_OnLog;
        }

        internal static void Logger_OnLog(LogMessage obj) {
            if (obj.Message != "PING") { Log($"AltStreamLib: {obj.Message}"); }
        }

        internal async static void UpdateStatus(string Status) {
            JObject Settings = new JObject(
                new JProperty("BotToken", AltStreamDeck.AltStream.BotToken),
                new JProperty("StreamPwd", AltStreamDeck.AltStream.Password),
                new JProperty("ConnectionStatus", Status)
            );
            await AltStreamDeck.Program.connection.SetGlobalSettingsAsync(Settings);
        }

        internal static string HandleRelativePaths(string URL) {
            if (!String.IsNullOrEmpty(URL)) {
                if (URL.StartsWith("https://") || URL.StartsWith("http://")) {
                    return URL;
                } else {
                    return $"https://altstream.online{URL}";
                }
            } else {
                return "https://altstream.online/logo_ashe_big.gif";
            }
        }

        internal static Image DownloadImage(string URL) {
            Image img;
            try {
                WebRequest req = WebRequest.Create(HandleRelativePaths(URL));
                WebResponse response = req.GetResponse();
                Stream stream = response.GetResponseStream();
                img = Image.FromStream(stream);
            } catch {
                img = imgAltStreamLogo;
            }
            return img;
        }

        internal static void FillIncompleteAuthor(ref Author Author) {
            if (Author.Pronouns == null || Author.Image == null || Author.Color == null) {
                Log($"Looking up full info for {Author.ChannelName}");
                AltStreamLib.Api.Models.v2.User FullUser = AltStream.AltApiClient.GetUserInfoAsync(Author.ChannelName).GetAwaiter().GetResult();
                Author.DisplayName = FullUser.DisplayName;
                Author.Pronouns = FullUser.Pronouns;
                Author.Image = FullUser.Image;
                Author.Color = FullUser.Color;
                Author.Roles = FullUser.Roles;
            }
        }

    }
}
