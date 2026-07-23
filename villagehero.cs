using Alexandria.ItemAPI;
using Gungeon;
using UnityEngine;

namespace SteveCC
{
    class HeroOfTheVillage : PassiveItem
    {
        public static void Init()
        {
            string ItemName = "Hero Of The Village";

            string SpriteDirectory = "SteveCC/Resources/Hero_of_the_Village";

            GameObject obj = new GameObject(ItemName);

            var item = obj.AddComponent<HeroOfTheVillage>();

            ItemBuilder.AddSpriteToObject(ItemName, SpriteDirectory, obj);

            string shortDesc = "Hero Of The Village!";

            string longDesc = "Reduced trading prices\n\n" +
            "Would you like to trade?";

            ItemBuilder.SetupItem(item, shortDesc, longDesc, "scc");

            ItemBuilder.AddPassiveStatModifier(item, PlayerStats.StatType.GlobalPriceMultiplier, -0.15f, StatModifier.ModifyMethod.ADDITIVE);

            item.quality = PickupObject.ItemQuality.EXCLUDED;
        }
    }
}