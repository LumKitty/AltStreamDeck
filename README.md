## AltStream support for Elgato stream deck

Early alpha. Current features:
- Set Game (and tags)
- Set Stream Title
- Send chat message
- Shoutout last raider

More features will be added once we have the basics down, by which I mean it's actually working for all users.
Please request features either on [GitHub](https://github.com/LumKitty/AltStreamDeck/issues) (preferred) or the [thread on the AltStream Discord](https://discord.com/channels/1542651792603611196/1579254814917922846) (might get lost in support chatter)

Installation:
1) Unzip it to %APPDATA%\Roaming\Elgato\StreamDeck\Plugins\uk.lum.altstreamdeck.sdPlugin
2) Start the Stream Deck app

Setup:
1) Generate a bot token at: https://altstream.online/YOURNAME/settings?tab=bot
2) Add a button, such as Send Chat
3) Paste in the Bot Token
4) (Optional) Paste in your streamer password 

FAQ:
### Why do you ask for my streamer account password?
Some AltStream API functions need a stream key to work, we retrieve this using username and password  
If you don't want to give your password (or your password fails) it will run in Bot-only mode and some features will not work (currently set game/title) but the rest will work just fine. **It is not required to give your streamer password**

### It doesn't start, or something is wrong
Please open an issue, or ping me in the thread on the AltStream discord.  
Ensure you include the following log files:  
%APPDATA%\Roaming\Elgato\StreamDeck\logs\uk.lum.altstreamdeck0.log  
%APPDATA%\Roaming\Elgato\StreamDeck\logs\StreamDeck.log  

## Libraries used:
[StreamDeck Client CSharp](https://github.com/TyrenDe/streamdeck-client-csharp) by [Shane DeSeranno](https://github.com/TyrenDe)
