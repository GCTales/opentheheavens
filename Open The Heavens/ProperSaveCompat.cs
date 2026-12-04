using System;
using System.Collections.Generic;
using System.Text;
using ProperSave;

namespace Open_The_Heavens
{
    public class ProperSaveCompat
    {
        private const string SaveGUID = "OpenTheHeavensProperSaveData";
        public struct SaveData {
            public float teamCleansedHexes;
            //public int gildedIdolsTotal;
            //public bool usedReincarnation;
        }

        internal static void Init()
        {
            if (!BepInEx.Bootstrap.Chainloader.PluginInfos.ContainsKey("")) { return; }
            ProperSave.SaveFile.OnGatherSaveData += SaveFile_OnGatherSaveData;
            ProperSave.Loading.OnLoadingStarted += Loading_OnLoadingStarted;
        }

        private static void Loading_OnLoadingStarted(SaveFile obj)
        {
            SaveData loadedSave = ProperSave.Loading.CurrentSave.TryGetModdedData<SaveData>("SaveGUID");
            if(RunTracker.instance) { RunTracker.DestroyInstance(); }
            RunTracker.instance = new RunTracker(loadedSave);
        }

        private static void SaveFile_OnGatherSaveData(Dictionary<string, object> obj)
        {
            if(!RunTracker.instance) { Log.Error("Failed to find a RunTracker instance for saving to ProperSave!"); }
            SaveData newSave = new SaveData();
            newSave.teamCleansedHexes = RunTracker.instance.teamCleansedHexes;
            obj.Add(SaveGUID, newSave);
        }
    }
}
