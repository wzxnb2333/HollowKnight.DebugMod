using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using HutongGames.PlayMaker;
using UnityEngine;

namespace DebugMod
{
    //Stored in separate class due to the amount of unique functionality
    internal static class ColoSaveState
    {
        private struct ColoArena
        {
            internal readonly string Arena;
            internal readonly bool Spikes;
            internal readonly string Respawn;

            internal ColoArena(string arena, bool spikes, string respawn)
            {
                Arena = arena;
                Spikes = spikes;
                Respawn = respawn;
            }
        }

        private struct ColoTransition
        {
            internal readonly FsmState State;
            internal readonly string EventName;

            internal ColoTransition(FsmState state, string eventName)
            {
                State = state;
                EventName = eventName;
            }
        }

        #region Arena Dictionaries

        static Dictionary<string, ColoArena> BronzeArenas = new Dictionary<string, ColoArena>()
        {
            {"Wave 4", new ColoArena("Arena 1", false, "Respawn 1")},
            //-----------------Arena 2------------------
            {"Wave 7", new ColoArena("Arena 2", false, "Respawn 1")},
            {"Respawn 1", new ColoArena("Arena 2", false, "Respawn 1")},
            {"Arena 3", new ColoArena("Arena 2", false, "Respawn 1")},
            {"Wave 8", new ColoArena("Arena 3", false, "Respawn 1")},
            {"Arena 4", new ColoArena("Arena 3", true, "Respawn 1")},
            {"Wave 9", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Wave 10", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Reset 2", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Arena 6", new ColoArena("Reset 2", true, "Respawn 1")},
            {"Wave 11", new ColoArena("Arena 6", true, "Respawn 1")},
            {"Wave 12", new ColoArena("Arena 6", true, "Respawn 1")},
            {"Wave 13", new ColoArena("Arena 6", true, "Respawn 1")},
            {"Arena 7", new ColoArena("Arena 6", true, "Respawn 1")},
            {"Wave 14", new ColoArena("Arena 7", true, "Respawn 1")},
            {"Pause 1", new ColoArena("Arena 7", true, "Respawn 1")},
            {"Wave 15", new ColoArena("Arena 7", true, "Respawn 1")},
            {"Pause 2", new ColoArena("Arena 7", true, "Respawn 1")},
            //-----------------Reset 3------------------
            //-----------------Arena 8------------------
            {"Wave 23", new ColoArena("Arena 8", true, "Respawn 1")},
            {"Wave 24", new ColoArena("Arena 8", true, "Respawn 1")},
            {"Wave 25", new ColoArena("Arena 8", true, "Respawn 1")},
            {"Gruz Arena", new ColoArena("Arena 8", true, "Respawn 1")},
            {"Wave 26", new ColoArena("Gruz Arena", true, "Respawn 1")},
            {"Wave 27", new ColoArena("Gruz Arena", true, "Respawn 1")},
            {"Wave 28", new ColoArena("Gruz Arena", true, "Respawn 1")},

        };

        static Dictionary<string, ColoArena> SilverArenas = new Dictionary<string, ColoArena>()
        {
            {"Wave 4", new ColoArena("Arena 1", false, "Respawn 1")},
            {"Respawn 1", new ColoArena("Arena 1", false, "Respawn 1")},
            {"Spikes", new ColoArena("Arena 1", false, "Respawn 1")},
            {"Wave 5", new ColoArena("Arena 1", true, "Respawn 1")},
            {"Arena 2", new ColoArena("Arena 1", true, "Respawn 1")},
            {"Wave 6", new ColoArena("Arena 2", true, "Respawn 1")},
            {"Wave 7", new ColoArena("Arena 2", true, "Respawn 1")},
            {"Arena 3", new ColoArena("Arena 2", true, "Respawn 2")},
            {"Wave 8", new ColoArena("Arena 3", true, "Respawn 1")},
            {"Wave 9", new ColoArena("Arena 3", true, "Respawn 1")},
            {"Wave 10", new ColoArena("Arena 3", true, "Respawn 1")},
            {"Wave 11", new ColoArena("Arena 3", true, "Respawn 1")},
            {"Arena 4", new ColoArena("Arena 3", true, "Respawn 1")},
            {"Wave 12", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Wave 13", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Wave 14", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Wave 15", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Reset 1", new ColoArena("Arena 4", true, "Respawn 1")},
            {"Wave 16", new ColoArena("Reset 1", true, "Respawn 1")},
            //--------------Hopper Arena----------------
            {"Wave 30", new ColoArena("Hopper Arena", false, "Respawn 1")},
            {"Wave 31", new ColoArena("Hopper Arena", false, "Respawn 1")},
            {"Hoppering", new ColoArena("Hopper Arena", true, "Respawn 1")},
            {"Hopper Check", new ColoArena("Hopper Arena", true, "Respawn 1")},
            {"Wave 32", new ColoArena("Hopper Arena", false, "Respawn 1")},
            {"Arena 8", new ColoArena("Hopper Arena", true, "Respawn 1")},
            {"Wave 33", new ColoArena("Arena 8", false, "Respawn 1")},
            {"Cheer 1", new ColoArena("Arena 8", true, "Respawn 1")},
            {"Arena 5", new ColoArena("Arena 8", true, "Respawn 1")},
            {"Wave 20", new ColoArena("Arena 5", false, "Respawn 1")},
            {"Cheer", new ColoArena("Arena 5", true, "Respawn 1")},
            {"Arena 6", new ColoArena("Arena 5", true, "Respawn 1")},
            {"Wave 21", new ColoArena("Arena 6", false, "Respawn 1")},
            //-----------------Reset 2------------------
            //-----------------Arena 7------------------
            {"Wave 25", new ColoArena("Arena 7", false, "Respawn 1")},
            {"Wave 26", new ColoArena("Arena 7", false, "Respawn 1")},
            {"Respawn 2", new ColoArena("Arena 7", false, "Respawn 1")},
            {"Spikes 2", new ColoArena("Arena 7", false, "Respawn 2")},
            {"Wave 27", new ColoArena("Arena 7", true, "Respawn 2")},
            {"Wave 28", new ColoArena("Arena 7", true, "Respawn 2")},
            {"Wave 29", new ColoArena("Arena 7", true, "Respawn 2")},
            //-----------------Reset 3------------------
            //-----------------Arena 9------------------
            {"Respawn 3", new ColoArena("Arena 9", true, "Respawn 2")},
            {"Wave 34", new ColoArena("Arena 9", true, "Respawn 3")},
            {"Wave 35", new ColoArena("Arena 9", true, "Respawn 3")},
            //-----------------Reset 4------------------
            //--------------Arena 9 Obble---------------
            {"Wave 26 Obble", new ColoArena("Arena 9 Obble", false, "Respawn 3")},
            {"Wave 27 Obble", new ColoArena("Arena 9 Obble", false, "Respawn 3")},
            {"Respawn 2 Obble", new ColoArena("Arena 9 Obble", false, "Respawn 3")},
            {"Spikes Up Obble", new ColoArena("Arena 9 Obble", false, "Respawn 2 Obble")},
            {"Wave 28 Obble", new ColoArena("Arena 9 Obble", true, "Respawn 2 Obble")},
            //--------------Reset 4 Obble---------------
            //-----------Arena 9 Final Obble------------
            {"Wave 30 Obble", new ColoArena("Arena Final Obble", false, "Respawn 2 Obble")},

        };

        static Dictionary<string, ColoArena> GoldArenas = new Dictionary<string, ColoArena>()
        {
            //Arena 1
            {"Wave 5", new ColoArena("Arena 1", false, "Respawn 1")},
            {"Ceiling", new ColoArena("Arena 1", false, "Respawn 1")},
            //Arena 1, Ceiling 1
            {"Wave 6", new ColoArena("Ceiling 1", true, "Respawn 1")},
            {"Wave 7", new ColoArena("Ceiling 1", true, "Respawn 1")},
            {"Reset 1", new ColoArena("Ceiling 1", true, "Respawn 1")},
            //Reset 1 (just set Ceiling 1)
            {"GC 6", new ColoArena("Reset 1", false, "Respawn 1")},
            {"Wave 8", new ColoArena("Reset 1", false, "Respawn 1")},
            //Reset 2, first loodles

            //Arena ColHopper
            {"Wave 10", new ColoArena("Arena ColHopper", true, "Respawn 1")},
            //Reset 3, last loodles

            //Arena Totem
            {"Wave 12", new ColoArena("Arena Totem", true, "Respawn 1")},
            {"Wave 13", new ColoArena("Arena Totem", true, "Respawn 1")},
            {"Wave 14", new ColoArena("Arena Totem", true, "Respawn 1")},
            {"Wave 15", new ColoArena("Arena Totem", true, "Respawn 1")},
            {"Garpedes 1", new ColoArena("Arena Totem", true, "Respawn 1")},
            {"Wave 16", new ColoArena("Arena Totem", true, "Respawn 1")},
            //Reset 4

            //Arena Mage
            {"Wave 25", new ColoArena("Arena Mage", true, "Respawn 1")},
            {"w26 Pause", new ColoArena("Arena Mage", true, "Respawn 1")},
            {"Wave 26", new ColoArena("Arena Mage", true, "Respawn 1")},
            {"w27 Pause", new ColoArena("Arena Mage", true, "Respawn 1")},
            {"Wave 27", new ColoArena("Arena Mage", true, "Respawn 1")},
            {"w28 Pause", new ColoArena("Arena Mage", true, "Respawn 1")},
            {"Wave 28", new ColoArena("Arena Mage", true, "Respawn 1")},
            //Reset 5

            //Wave 30 Arena (fix this later, current implementation would need more hardcoding

            //Walls In
            {"Garpedes 2", new ColoArena("Walls In", false, "Respawn 1")},
            {"Garpedes 3", new ColoArena("Walls In", false, "Respawn 1")},
            {"GC Pause 1", new ColoArena("Walls In", false, "Respawn 1")},
            {"GC 7", new ColoArena("Walls In", false, "Respawn 1")},
            //Spike Pit
            {"Respawn 2", new ColoArena("Spike Pit", false, "Respawn 1")},
            {"Spikes 2", new ColoArena("Spike Pit", false, "Respawn 2")},
            //Spike Pit, Spikes 2
            {"GC 3", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 34", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 35", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 36", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 37", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 38", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 39", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Wave 40", new ColoArena("Spike Pit", true, "Respawn 2")},
            {"Arena Barrage", new ColoArena("Spike Pit", true, "Respawn 2")},
            //Spikes 2, Arena Barrage
            {"Wave 41", new ColoArena("Arena Barrage", true, "Respawn 2")},
            //Reset 6


        };

        #endregion

        public static string[] coloScenes =
        {
            //Colos (0-2)
            "room_colosseum_bronze",
            "room_colosseum_silver",
            "room_colosseum_gold"
            //Panths ()
        };

        public static string[] ignoreWaves =
        {
            null,
            "Init",
            "Idle",
        };


        public static string SaveColoScene(string curScene)
        {
            switch (curScene)
            {
                case "room_colosseum_bronze": //0
                    return GrabCurrentWave("Bronze");

                case "room_colosseum_silver": //1
                    return GrabCurrentWave("Silver");

                case "room_colosseum_gold": //2
                    return GrabCurrentWave("Gold");
                default:
                    DebugMod.instance.LogError("Saved Scene has no Special Definition");
                    break;
            }
            return null;
        }
        public static void LoadColoScene(string curScene, string wave)
        {
            string startWave;
            bool isColoScene = coloScenes.Contains(curScene);
            if (isColoScene && (!ignoreWaves.Contains(wave)))
            {
                startWave = wave;
            }
            else { startWave = null; }
            switch (curScene)
            {
                case "room_colosseum_bronze": //0
                    ChangeColoWave("Bronze", startWave);
                    break;

                case "room_colosseum_silver": //1
                    ChangeColoWave("Silver", startWave);
                    break;

                case "room_colosseum_gold": //2
                    ChangeColoWave("Gold", startWave);
                    break;


                default:
                    DebugMod.instance.LogError("Saved Scene has no Special Definition");
                    break;
            }
        }
        private static string GrabCurrentWave(string coloLevel)
        {
            try
            {
                GameObject waveController = GameObject.Find("Colosseum Manager");
                PlayMakerFSM waveFSM = waveController.LocateMyFSM("Battle Control");
                string wave = waveFSM.ActiveStateName;
                Console.AddLine("Saving Colo " + coloLevel + ", " + wave);
                if (!ignoreWaves.Contains(wave)) return wave;
                
            }
            catch (Exception e)
            {
                Console.AddLine("Failed to grab colo wave: \n" + e);
            }
            return null;
        }
        private static void ChangeColoWave(string coloLevel, string startWave)
        {
            if (ignoreWaves.Contains(startWave)) return;
            GameObject waveController = GameObject.Find("Colosseum Manager");
            PlayMakerFSM fsm = waveController.LocateMyFSM("Battle Control");
            FsmState idle = fsm.FsmStates.First(t => t.Name == "Idle");
            FsmState newWave = fsm.FsmStates.First(t => t.Name == startWave);
            ColoTransition transition = new ColoTransition(idle, "WAVES START");

            switch (coloLevel)
            {
                case ("Bronze"):
                    transition = BroadcastBronzeColoArena(startWave, newWave, idle, fsm);
                    break;
                case ("Silver"):
                    transition = BroadcastSilverColoArena(startWave, newWave, idle, fsm);
                    break;
                case ("Gold"):
                    transition = BroadcastGoldColoArena(startWave, newWave, idle, fsm);
                    break;
                default:
                    DebugMod.instance.LogError("No Colo Level Found @ ChangeColoWave");
                    break;
            }
            transition.State.Transitions.First(tr => tr.EventName == transition.EventName).ToState = newWave.Name;
            Console.AddLine("Changing " + coloLevel + " to start at " + startWave);
            
        }

        #region Arena Broadcasts

        private static ColoTransition BroadcastBronzeColoArena(string startWave, FsmState newWave, FsmState idle, PlayMakerFSM fsm)
        {
            if (BronzeArenas.ContainsKey(startWave))
            {;
                string arenaName = BronzeArenas[startWave].Arena;
                FsmState currentArena = idle;
                FsmState reset2 = fsm.FsmStates.First(t => t.Name == "Reset 2");
                FsmState arena1 = fsm.FsmStates.First(t => t.Name == "Arena 1");
                FsmState arena2 = fsm.FsmStates.First(t => t.Name == "Arena 2");
                FsmState arena3 = fsm.FsmStates.First(t => t.Name == "Arena 3");
                FsmState arena4 = fsm.FsmStates.First(t => t.Name == "Arena 4");
                FsmState arena6 = fsm.FsmStates.First(t => t.Name == "Arena 6");
                FsmState arena7 = fsm.FsmStates.First(t => t.Name == "Arena 7");
                FsmState arena8 = fsm.FsmStates.First(t => t.Name == "Arena 8");
                FsmState gruzArena = fsm.FsmStates.First(t => t.Name == "Gruz Arena");
                FsmState respawn = fsm.FsmStates.First(t => t.Name == BronzeArenas[startWave].Respawn);
                bool doSpikes = BronzeArenas[startWave].Spikes;
                switch (arenaName)
                {
                    //Arena 1 Default
                    case ("Arena 1"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        currentArena = arena1;
                        break;

                    //Reset 1
                    case ("Arena 2"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena2.Name;
                        currentArena = arena2;
                        break;
                    case ("Arena 3"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = respawn.Name;
                        respawn.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        currentArena = arena3;
                        break;
                    case ("Arena 4"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = respawn.Name;
                        respawn.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        arena3.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena4.Name;
                        currentArena = arena4;
                        break;
                    case ("Reset 2"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = respawn.Name;
                        respawn.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        arena3.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena4.Name;
                        arena4.Transitions.First(tr => tr.EventName == "FINISHED").ToState = reset2.Name;
                        currentArena = reset2;
                        break;
                    case ("Arena 6"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = respawn.Name;
                        respawn.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        arena3.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena4.Name;
                        arena4.Transitions.First(tr => tr.EventName == "FINISHED").ToState = reset2.Name;
                        reset2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena6.Name;
                        currentArena = arena6;
                        break;

                    case ("Arena 7"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = respawn.Name;
                        respawn.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        arena3.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena4.Name;
                        arena4.Transitions.First(tr => tr.EventName == "FINISHED").ToState = reset2.Name;
                        reset2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena6.Name;
                        arena6.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena7.Name;
                        currentArena = arena7;

                        break;

                    //Reset 3
                    case ("Arena 8"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena8.Name;
                        currentArena = arena8;
                        break;

                    //Reset 4
                    case ("Gruz Arena"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena8.Name;
                        arena8.Transitions.First(tr => tr.EventName == "FINISHED").ToState = gruzArena.Name;
                        currentArena = gruzArena;
                        break;
                }
                return new ColoTransition(currentArena, "FINISHED");
            }
            return new ColoTransition(idle, "WAVES START");
        }
        private static ColoTransition BroadcastSilverColoArena(string startWave, FsmState newWave, FsmState idle, PlayMakerFSM fsm)
        {
            if (SilverArenas.ContainsKey(startWave))
            {
                string arenaName = SilverArenas[startWave].Arena;
                FsmState currentArena;
                FsmState arena1 = fsm.FsmStates.First(t => t.Name == "Arena 1");
                FsmState arena2 = fsm.FsmStates.First(t => t.Name == "Arena 2");
                FsmState arena3 = fsm.FsmStates.First(t => t.Name == "Arena 3");
                FsmState arena4 = fsm.FsmStates.First(t => t.Name == "Arena 4");
                FsmState reset1 = fsm.FsmStates.First(t => t.Name == "Reset 1");
                FsmState hopperArena = fsm.FsmStates.First(t => t.Name == "Hopper Arena");
                FsmState arena8 = fsm.FsmStates.First(t => t.Name == "Arena 8");
                FsmState arena5 = fsm.FsmStates.First(t => t.Name == "Arena 5");
                FsmState arena6 = fsm.FsmStates.First(t => t.Name == "Arena 6");
                FsmState arena7 = fsm.FsmStates.First(t => t.Name == "Arena 7");
                FsmState arena9 = fsm.FsmStates.First(t => t.Name == "Arena 9");
                FsmState arena9Obble = fsm.FsmStates.First(t => t.Name == "Arena 9 Obble");
                FsmState arenaFinalObble = fsm.FsmStates.First(t => t.Name == "Arena Final Obble");
                FsmState respawn = fsm.FsmStates.First(t => t.Name == SilverArenas[startWave].Respawn);
                FsmState spikes = fsm.FsmStates.First(t => t.Name == "Spikes");
                bool doSpikes = SilverArenas[startWave].Spikes;
                switch (arenaName)
                {
                    //Arena 1 Default
                    case ("Arena 1"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        currentArena = arena1;
                        break;
                    case ("Arena 2"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        arena1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        currentArena = arena2;
                        break;
                    case ("Arena 3"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        arena1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        currentArena = arena3;
                        break;
                    case ("Arena 4"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        arena1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        arena3.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena4.Name;
                        currentArena = arena4;
                        break;
                    case ("Reset 1"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        arena1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena2.Name;
                        arena2.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena3.Name;
                        arena3.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena4.Name;
                        arena4.Transitions.First(tr => tr.EventName == "FINISHED").ToState = reset1.Name;
                        currentArena = reset1;
                        break;

                    //Reset 1
                    case ("Hopper Arena"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = hopperArena.Name;
                        currentArena = hopperArena;
                        break;
                    case ("Arena 8"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = hopperArena.Name;
                        hopperArena.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena8.Name;
                        currentArena = arena8;
                        break;
                    case ("Arena 5"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = hopperArena.Name;
                        hopperArena.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena8.Name;
                        arena8.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena5.Name;
                        currentArena = arena5;
                        break;
                    case ("Arena 6"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = hopperArena.Name;
                        hopperArena.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena8.Name;
                        arena8.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena5.Name;
                        arena5.Transitions.First(tr => tr.EventName == "FINISHED").ToState = arena6.Name;
                        currentArena = arena6;
                        break;

                    //Reset 2
                    case ("Arena 7"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena7.Name;
                        currentArena = arena7;
                        break;

                    //Reset 3
                    case ("Arena 9"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena9.Name;
                        currentArena = arena9;
                        break;

                    //Reset 4
                    case ("Arena 9 Obble"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena9Obble.Name;
                        currentArena = arena9Obble;
                        break;

                    //Reset 4 Obble
                    case ("Arena Final Obble"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arenaFinalObble.Name;
                        currentArena = arenaFinalObble;
                        break;
                    default:
                        currentArena = arena1;
                        DebugMod.instance.LogError("No Arena Found @ Colo 2 Arena Broadcaster");
                        break;
                }
                currentArena.Transitions.First(tr => tr.EventName == "FINISHED").ToState = respawn.Name;
                    if (doSpikes)
                    {
                            respawn.Transitions.First(tr => tr.EventName == "FINISHED").ToState = spikes.Name;
                            return new ColoTransition(spikes, "FINISHED");
                    }
                    else return new ColoTransition(respawn, "FINISHED");
            }
            return new ColoTransition(idle, "WAVES START");
        }
        private static ColoTransition BroadcastGoldColoArena(string startWave, FsmState newWave, FsmState idle, PlayMakerFSM fsm)
        {
            if (GoldArenas.ContainsKey(startWave))
            {
                string arenaName = GoldArenas[startWave].Arena;
                FsmState currentArena = idle;
                FsmState arena1 = fsm.FsmStates.First(t => t.Name == "Arena 1");
                FsmState ceiling1 = fsm.FsmStates.First(t => t.Name == "Ceiling 1");
                FsmState reset1 = fsm.FsmStates.First(t => t.Name == "Reset 1");
                FsmState arenaColHopper = fsm.FsmStates.First(t => t.Name == "Arena ColHopper");
                FsmState arenaTotem = fsm.FsmStates.First(t => t.Name == "Arena Totem");
                FsmState arenaMage = fsm.FsmStates.First(t => t.Name == "Arena Mage");
                FsmState wallsIn = fsm.FsmStates.First(t => t.Name == "Walls In");
                FsmState spikePit = fsm.FsmStates.First(t => t.Name == "Spike Pit");
                FsmState arenaBarrage = fsm.FsmStates.First(t => t.Name == "Arena Barrage");
                FsmState respawn = fsm.FsmStates.First(t => t.Name == GoldArenas[startWave].Respawn);
                bool doSpikes = GoldArenas[startWave].Spikes;
                switch (arenaName)
                {
                    //Arena 1 Default
                    case ("Arena 1"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        currentArena = arena1;
                        break;
                    case ("Ceiling 1"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        arena1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = ceiling1.Name;
                        currentArena = ceiling1;

                        break;
                    case ("Reset 1"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arena1.Name;
                        arena1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = ceiling1.Name;
                        ceiling1.Transitions.First(tr => tr.EventName == "FINISHED").ToState = reset1.Name;
                        currentArena = reset1;
                        break;
                    case ("Arena ColHopper"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arenaColHopper.Name;
                        currentArena = arenaColHopper;
                        break;
                    case ("Arena Totem"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arenaTotem.Name;
                        currentArena = arenaTotem;
                        break;
                    case ("Arena Mage"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arenaMage.Name;
                        currentArena = arenaMage;
                        break;
                    case ("Walls In"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = wallsIn.Name;
                        currentArena = wallsIn;
                        break;
                    case ("Spike Pit"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = spikePit.Name;
                        currentArena = spikePit;
                        break;
                    case ("Arena Barrage"):
                        idle.Transitions.First(tr => tr.EventName == "WAVES START").ToState = arenaBarrage.Name;
                        currentArena = arenaBarrage;
                        break;
                    default:
                        currentArena = arena1;
                        DebugMod.instance.LogError("No Arena Found @ Colo 3 Arena Broadcaster");
                        break;
                }
                currentArena.Transitions.First(tr => tr.EventName == "FINISHED").ToState = respawn.Name;
                if (doSpikes)
                {
                    GameManager.instance.StartCoroutine(SpikeSetterCoro(startWave, fsm));
                }
                return new ColoTransition(respawn, "FINISHED");
            }
            return new ColoTransition(idle, "WAVES START");
        }

        private static IEnumerator SpikeSetterCoro(string wave, PlayMakerFSM coloFsm)
        {
            yield return new WaitUntil(() => coloFsm.ActiveStateName == wave);
            GameObject spikeObj = GameObject.Find("GO UP Message");
            PlayMakerFSM spikeFsm = spikeObj.LocateMyFSM("Control");
            spikeFsm.SendEvent("EXPAND");
            PlayMakerFSM.BroadcastEvent("EXPAND");
        }
        

        #endregion
    }
}
