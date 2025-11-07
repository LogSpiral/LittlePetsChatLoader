using System.IO;
using Terraria;
using Terraria.Localization;
using Terraria.ModLoader;
using TouhouPets.Common.ModSupports.ModPetRegisterSystem;

namespace LittlePetsChatLoader;

// Please read https://github.com/tModLoader/tModLoader/wiki/Basic-tModLoader-Modding-Guide#mod-skeleton-contents for more information about the various files in a mod.
public class LittlePetsChatLoader : Mod
{
    public static int GetPetIDViaName(string name)
    {
        foreach (var pet in ModTouhouPetLoader.TouhouPets)
        {
            if (pet.Name == name)
                return pet.UniqueIDExtended;
        }
        return -1;
    }
    public override void PostSetupContent()
    {
        var root = $"{Main.SavePath}\\Mods\\{nameof(LittlePetsChatLoader)}";
        Directory.CreateDirectory(root);
        foreach (var pack in Directory.GetDirectories(root))
        {
            var dialogue = $"{pack}\\RegularDialogues";
            var chatroom = $"{pack}\\ChatRoomDialogues";
            Directory.CreateDirectory(dialogue);
            Directory.CreateDirectory(chatroom);

            int counter = 0;
            foreach (var dialogueFile in Directory.GetFiles(dialogue))
            {
                foreach (var line in File.ReadAllLines(dialogueFile)) 
                {
                    var contents = line.Split('|');
                    int length = contents.Length;
                    if (length < 2) continue;
                    string petName = contents[0];
                    int id = GetPetIDViaName(petName);
                    if (id < 0) continue;
                    string dialogueText = contents[1];
                    int weight = 1;
                    if (length > 2 && int.TryParse(contents[2], out int w))
                        weight = w;
                    var singleChat = Language.GetOrRegister($"Mods.{nameof(LittlePetsChatLoader)}.Dialogue.{counter}", () => dialogueText);
                    TouhouPets.TouhouPets.CrossModSupport.PetDialog(this, id, singleChat, null, weight);
                    counter++;
                }

            }

            foreach (var chatRoomFile in Directory.GetFiles(chatroom))
            {

            }
        }
    }
}