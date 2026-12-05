using ProperSave;
using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using System.Text;

namespace Open_The_Heavens
{
    public class ProperSaveCompat
    {
        private const string SaveGUID = "OpenTheHeavensProperSaveData";

        //[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        internal static void Init()
        {
            Log.Debug("ProperSave Detected; you can ctrl-c-ctrl-v well done");
            ProperSave.SaveFile.OnGatherSaveData += SaveFile_OnGatherSaveData;
            ProperSave.Loading.OnLoadingStarted += Loading_OnLoadingStarted;
        }

        //[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static void Loading_OnLoadingStarted(SaveFile obj)
        {
            RunTracker loadedSave = ProperSave.Loading.CurrentSave.TryGetModdedData<RunTracker>(SaveGUID);
            if (loadedSave == null) { Log.LogChat(Log.LogTypes.Error, "Could not load Open The Heavens data from Proper Save. This may be due to Open The Heavens not being open when the run started"); Log.Error("Open The Heavens ProperSave compatibility failed. No Savedata found under key '" + SaveGUID + "'"); return; }
            RunTracker.instance = loadedSave;
            Log.Info("Loaded RunTracker: " + RunTracker.instance);
        }

        //[MethodImpl(MethodImplOptions.NoInlining | MethodImplOptions.NoOptimization)]
        private static void SaveFile_OnGatherSaveData(Dictionary<string, object> obj)
        {
            if(!(RunTracker.instance.initialised == 1)) { Log.Error("Failed to find a RunTracker instance for saving to ProperSave!"); return; }
            obj.Add(SaveGUID, RunTracker.instance);
            Log.Debug("Saved Open The Heavens");
        }
    }
}
