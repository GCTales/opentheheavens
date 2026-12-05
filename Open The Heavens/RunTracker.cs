using System;
using System.Collections.Generic;
using System.Text;
using RoR2;

namespace Open_The_Heavens
{
    public  class RunTracker
    {
        private static RunTracker _instance;
        public static RunTracker instance
        {
            get {return _instance; } internal set {  _instance = value; }
        }
        private static readonly RunTracker nullinstance = new RunTracker(-1);
        private float _initialised = 1;
        public float initialised
        {
            get { return _initialised; }
            set { _initialised = value; }
        }

        private float _teamCleansedHexes;
        public float teamCleansedHexes
        {
            get { return _teamCleansedHexes; }
            set { _teamCleansedHexes = value; }
        }
       
        //public static int gildedIdolsTotal;
        //public static bool usedReincarnation;

        internal static float debugDiffCoeff = 0;

        internal static void Init()
        {
            instance = nullinstance;
            Run.onRunStartGlobal += CreateInstance;
            Run.onRunDestroyGlobal += DestroyInstance;
            debugDiffCoeff = 0;
        }
        internal static void DestroyInstance()
        {
            instance = nullinstance;
        }
        internal static void DestroyInstance(Run obj)
        {
            instance = nullinstance;
        }

        private static void CreateInstance(Run obj)
        {
            if(instance == nullinstance)
            {
                instance = new RunTracker();
            }
        }

        public RunTracker()
        {
            _initialised = 1;
            teamCleansedHexes = 0;
            //gildedIdolsTotal = 0;
        }
        private RunTracker(float state)
        {
            initialised = state;
        }
        public static implicit operator bool(RunTracker obj)
        {
            return obj._initialised == 1;
        }
    }
}
