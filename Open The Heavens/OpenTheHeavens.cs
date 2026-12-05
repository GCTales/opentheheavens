using BepInEx;
using BepInEx.Configuration;
using Mono.Cecil.Cil;
using MonoMod.Cil;
using R2API;
using R2API.Utils;
using RoR2;
using System;
using System.Runtime.CompilerServices;
using UnityEngine;
using UnityEngine.AddressableAssets;
using UnityEngine.Diagnostics;
using UnityEngine.Networking;
using System.Security;
using System.Security.Permissions;

[assembly: SecurityPermission(SecurityAction.RequestMinimum, SkipVerification = true)]

//Reminder: Don't call debug/info log methods outside of Debug. Warn/Error fine elsewhere
//Reminder: Try not to add methods to OpenTheHeavens. Most everything in this class should exclusively call methods of other classes

//r2profile: 01a22df5-1d0a-c961-6ea5-6ab6d87b3d23

/*
Next: Figure out this stupid prefab issue
Next: Test this w/o AND W/ Artifact of Command
Next: Figure out the life hand pickuppicker to grant 2/2/1 choices instead of 3/3/3
Next: Make Life hand give proper rewards: 0 -> 1/2w -> 1/2w + 1/2w ->1/2w + 1/2g -> 1/2w + 1/2g + 1h
Next: ProperSave support

Sometime: should have figured out SB-T music by this point, probs a separate mod
Sometime???: fix the concommand to see if the event in ConfigManager works

Later: Need to decide if Imperishables should be standalone or to develop it as part of this mod. prob standalone but i need that damn recycler rework here
Now apparently: Decided to make them part of this mod, they're not really big enough to release standalone

Notetaking: Could remove newt altars and lock behind Artifact of Discontinuity
Notetaking: Newt would be a pain in the ass to balance, esp. when trying to enforce red scarcity.
Notetaking: Would lock out Vields tho. Not a huge loss but it should probably go somewhere else too, like appending to void seeds.
Remark: don't run with that idea yet.
Remark: maybe do actually its not that deep
Remark: I KNEW THERE WAS A REASON I SAID NOT TO
*/

namespace Open_The_Heavens
{

    [BepInPlugin(PluginGUID, PluginName, PluginVersion)]
    [BepInDependency("com.rune580.riskofoptions")]
    public class OpenTheHeavens : BaseUnityPlugin
    {
        public const string PluginGUID = PluginAuthor + "." + PluginName;
        public const string PluginAuthor = "GreatCookieTales";
        public const string PluginName = "opentheheavens";
        public const string PluginVersion = "0.0.0";


        public void Awake()
        {
            Log.Init(Logger);
            ConfigManager.Init();
            HexTweaks.Init();
            RunTracker.Init();
            Debug.Init();
            if (BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("com.KingEnderBrine.ProperSave")) { ProperSaveCompat.Init(); } else { Log.Debug("Could not find ProperSave loaded"); }
        }


        public void Start()
        {
            Debug.Start();
            AssetManager.LoadAssets();
            HexTweaks.ReadConfig_Gameplay();
        }


        private void Update()
        {
            if (Input.GetKeyDown(KeyCode.F3)|| Input.GetKeyDown(KeyCode.F4))
            {
                if (Input.GetKeyDown(KeyCode.F4))
                {
                    RunTracker.instance.teamCleansedHexes = 0;
                    Log.Info("Reset Cleansed Hexes: " + RunTracker.instance.teamCleansedHexes);
                } else
                {
                    RunTracker.instance.teamCleansedHexes++;
                    Log.Info("Increased Cleansed Hexes " + RunTracker.instance.teamCleansedHexes);
                }
                Log.LogChat(Log.LogTypes.Debug, "Hexes Cleansed set to" + RunTracker.instance.teamCleansedHexes);
            }

        }

    }
}
