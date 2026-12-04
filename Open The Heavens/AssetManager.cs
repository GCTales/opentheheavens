using RoR2;
using System;
using System.Collections.Generic;
using System.Text;
using UnityEngine.AddressableAssets;

namespace Open_The_Heavens
{
    internal class AssetManager
    {
        internal static InteractableSpawnCard iscHollowChest;
        internal static BasicPickupDropTable bdtHallowedCauldron_LowGrade;
        internal static BasicPickupDropTable bdtHallowedCauldron_MediumGrade;
        internal static BasicPickupDropTable bdtHallowedCauldron_HighGrade;
        internal static DrainItemsAndDropMultiChoicePotentialController diadmcpcHallowedCauldron_Life;
        internal static HallowingShrineSplitNode hssnHallowingShrineBase_Node_StageLeft_Life;
        internal static void LoadAssets ()
        {
            iscHollowChest = Addressables.LoadAssetAsync<InteractableSpawnCard>("RoR2/DLC4/HollowChest/iscHollowChest.asset").WaitForCompletion();
            bdtHallowedCauldron_LowGrade = Addressables.LoadAssetAsync<BasicPickupDropTable>("RoR2/DLC4/bdtHallowedCauldron_LowGrade.asset").WaitForCompletion();
            bdtHallowedCauldron_MediumGrade = Addressables.LoadAssetAsync<BasicPickupDropTable>("RoR2/DLC4/bdtHallowedCauldron_MediumGrade.asset").WaitForCompletion();
            bdtHallowedCauldron_HighGrade = Addressables.LoadAssetAsync<BasicPickupDropTable>("RoR2/DLC4/bdtHallowedCauldron_HighGrade.asset").WaitForCompletion();
            Run.onRunStartGlobal += loadHallowedShrine;
        }

        private static void loadHallowedShrine(Run obj)
        {
            diadmcpcHallowedCauldron_Life = Addressables.LoadAssetAsync<DrainItemsAndDropMultiChoicePotentialController>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.HallowingShrineBase_Node_StageLeft_Life_prefab).WaitForCompletion();
            if (!diadmcpcHallowedCauldron_Life) { Log.Error("Failed to load DrainItemsAndDropMultiChoicePotentialController!"); }
            hssnHallowingShrineBase_Node_StageLeft_Life = Addressables.LoadAssetAsync<HallowingShrineSplitNode>(RoR2BepInExPack.GameAssetPathsBetter.RoR2_DLC4.HallowingShrineBase_Node_StageLeft_Life_prefab).WaitForCompletion();
            if (hssnHallowingShrineBase_Node_StageLeft_Life) { Log.Info("Successfully Loaded HallowingShrineSplitNode"); } else { Log.Error("Failed to load HallowingShrineSplitNode!"); }

        }
    }
}
