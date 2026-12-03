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
        internal static void LoadAssets ()
        {
            iscHollowChest = Addressables.LoadAssetAsync<InteractableSpawnCard>("RoR2/DLC4/HollowChest/iscHollowChest.asset").WaitForCompletion();
            bdtHallowedCauldron_LowGrade = Addressables.LoadAssetAsync<BasicPickupDropTable>("RoR2/DLC4/bdtHallowedCauldron_LowGrade.asset").WaitForCompletion();
            bdtHallowedCauldron_MediumGrade = Addressables.LoadAssetAsync<BasicPickupDropTable>("RoR2/DLC4/bdtHallowedCauldron_MediumGrade.asset").WaitForCompletion();
            bdtHallowedCauldron_HighGrade = Addressables.LoadAssetAsync<BasicPickupDropTable>("RoR2/DLC4/bdtHallowedCauldron_HighGrade.asset").WaitForCompletion();
            diadmcpcHallowedCauldron_Life = Addressables.LoadAssetAsync<DrainItemsAndDropMultiChoicePotentialController>("RoR2/DLC4/HallowingShrineBase_Node_StageLeft_Life.prefab").WaitForCompletion();
            if(!diadmcpcHallowedCauldron_Life) { Log.Error("Failed to load DrainItemsAndDropMultiChoicePotentialController!"); }
        }
    }
}
