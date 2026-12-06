using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using Newtonsoft.Json.Linq;

namespace AltStreamDeck {
    internal static class Functions {

        internal static string LogFileName = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "AltStreamDeck.log");

        internal static void Log(string Message) {
            if (!String.IsNullOrEmpty(AltStream.BotToken)) { Message = Message.Replace(AltStream.BotToken, "**************"); }
            File.AppendAllText(LogFileName, Message+"\n");
            Console.WriteLine(Message);
            System.Diagnostics.Debug.WriteLine(Message);
        }
    }
}
