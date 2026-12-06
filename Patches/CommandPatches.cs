using System.Collections.Generic;
using HacknetArchipelago.Managers;
using Pathfinder.Event.Gameplay;

using Hacknet;

namespace HacknetArchipelago.Patches
{
    internal class CommandPatches
    {
        private static readonly List<string> _destructiveCommands = ["scp", "replace", "upload", "mv", "up", "remline", "append"];

        public static void PreventModifyingPTCSaveData(CommandExecuteEvent cmdEvent)
        {
            var targetComp = cmdEvent.Os.connectedComp;
            string playerSave = cmdEvent.Os.defaultUser.name + ".pcsav";
            bool isDestructive = _destructiveCommands.Contains(cmdEvent.Args[0].ToLower());

            // If pointclicker randomization is disabled,
            // or this isn't a potentially dangerous command, not pointclicker,
            // or this isn't PlayerName.pcsav, do not cancel this command.
            if (ArchipelagoManager.SlotData.PointClickerMode == "vanilla") return;
            if (!isDestructive || targetComp.idName != "pointclicker") return;
            if (cmdEvent.Args[1] != playerSave && cmdEvent.Os.display.commandArgs[1] != playerSave && cmdEvent.Args[2] != playerSave) return;

            cmdEvent.Os.terminal.writeLine("Oops! You're not allowed to edit your own PointClicker save!");
            cmdEvent.Cancelled = true;
        }

        private static readonly List<string> excludedExes = [
            "KaguyaTrials.exe", "SecurityTracer.exe", "Sequencer.exe"
            ];

        public static void PreventDownloadingUncollectedExecutables(CommandExecuteEvent cmdEvent)
        {
            if (cmdEvent.Args.Length < 2 || cmdEvent.Args[0] != "scp") return;
            if (!cmdEvent.Args[1].EndsWith(".exe")) return;

            string executableName = cmdEvent.Args[1].Split('.')[0];
            bool hasExe = ArchipelagoItems.PlayerHasExecutable(executableName);

            if(!hasExe && !excludedExes.Contains(cmdEvent.Args[1]))
            {
                cmdEvent.Cancelled = true;
                cmdEvent.Os.write("You can't download that -- you haven't unlocked it yet!");
            }
        }

        public static void PreventArchipelagoExesFailsafe(CommandExecuteEvent cmdEvent)
        {
            Folder binFolder = cmdEvent.Os.thisComputer.files.root.searchForFolder("bin");
            int fileIndexOfExeProgram = ProgramRunner.GetFileIndexOfExeProgram(cmdEvent.Args[0], binFolder);
            if (fileIndexOfExeProgram >= 0 && fileIndexOfExeProgram != int.MaxValue) {
                string exeContent = binFolder.files[fileIndexOfExeProgram].data;
                var itemName = ArchipelagoItems.ArchipelagoDataToItemName(exeContent);
                if (itemName == null) return;
                if(!InventoryManager._localInventory.ContainsKey(itemName)) {
                    cmdEvent.Os.terminal.writeLine("You haven't unlocked this executable yet!");
                    cmdEvent.Cancelled = true;
                }
            }
        }
    }
}
