using System;
using System.Collections.Generic;
using System.Text;
using RoR2;

namespace Open_The_Heavens
{
    public  class RunTracker
    {
        private float _teamCleansedHexes;
        public float teamCleansedHexes
        {
            get { return _teamCleansedHexes; }
            set { _teamCleansedHexes = value; }
        }
        public static RunTracker? instance;
        //public static int gildedIdolsTotal;
        //public static bool usedReincarnation;

        internal static float debugDiffCoeff = 0;

        internal static void Init()
        {
            Run.onRunStartGlobal += CreateInstance;
            Run.onRunDestroyGlobal += DestroyInstance;
            debugDiffCoeff = 0;
        }
        internal static void DestroyInstance()
        {
            instance = null;
        }
        internal static void DestroyInstance(Run obj)
        {
            instance = null;
        }

        private static void CreateInstance(Run obj)
        {
            if(!instance)
            {
                instance = new RunTracker();
            }
        }

        public RunTracker()
        {
            teamCleansedHexes = 0;
            //gildedIdolsTotal = 0;
        }
        public RunTracker(ProperSaveCompat.SaveData saveData)
        {
            teamCleansedHexes = saveData.teamCleansedHexes;
        }
        public static implicit operator bool(RunTracker obj)
        {
            return obj != null;
        }
    }
}
