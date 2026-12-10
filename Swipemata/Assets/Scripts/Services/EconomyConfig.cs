
using UnityEngine;

namespace Swipemata
{
    [CreateAssetMenu(
        fileName = "EconomyConfig",
        menuName = "Swipemata/Economy Config")]
    public class EconomyConfig : ScriptableObject
    {
        public int WinReward;
        public int StartingCoins;
        public int UpgradeBasePrice;
        public float UpgradePriceGrowth;
    }
}
