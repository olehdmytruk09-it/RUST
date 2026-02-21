using Oxide.Core;
using Oxide.Game.Rust;  
using System.Collections.Generic;  

namespace ClanWars  
{  
    public class ClanWarsPlugin : RustPlugin  
    {  
        private Dictionary<string, List<string>> clans = new Dictionary<string, List<string>>();  

        [Command("clan.register")]
        private void RegisterClan(IPlayer player, string clanName)  
        {  
            if (string.IsNullOrEmpty(clanName))  
            {  
                player.SendError("Clan name cannot be empty!");  
                return;  
            }  
            
            if (clans.ContainsKey(clanName))  
            {  
                player.SendError("Clan already registered!");  
                return;  
            }  
            
            clans[clanName] = new List<string>();  
            player.SendSuccess($"Clan '{clanName}' registered successfully!");  
        }  
        
        [Command("clan.assignitem")]
        private void AssignProtectedItem(IPlayer player, string clanName, string item)  
        {  
            if (!clans.ContainsKey(clanName))  
            {  
                player.SendError("Clan not found!");  
                return;  
            }  
            
            // Logic to assign protected item to the clan goes here.
            // Example placeholder:  
            player.SendSuccess($"Item '{item}' assigned to clan '{clanName}' as protected.");  
        }  
    }  
}