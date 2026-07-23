using UnityEngine;
using Alexandria.ItemAPI;

namespace SteveCC
{
    class SplashPot : PlayerItem
    {
        public static void Init()
        {
            string ItemName = "Splash Potion of Health";

            string SpriteDirectory = "SteveCC/Resources/SplashPot";

            GameObject obj = new GameObject(ItemName);

            var item = obj.AddComponent<SplashPot>();

            ItemBuilder.AddSpriteToObject(ItemName, SpriteDirectory, obj);

            string shortDesc = "Local Brewery";

            string longDesc = "Heals half a heart of damage\n\n" +
            "this feels like cheating";

            ItemBuilder.SetupItem(item, shortDesc, longDesc, "scc");

            item.quality = PickupObject.ItemQuality.EXCLUDED;

            ItemBuilder.SetCooldownType(item, ItemBuilder.CooldownType.Damage, 500f);

            item.consumable = false;
        }

        public override void DoEffect(PlayerController user)
        {
            user.healthHaver.ApplyHealing(0.5f);
            string[] glassBreakSounds = {
                "Glass_dig1",
                "Glass_dig2",
                "Glass_dig3"
            };
            AkSoundEngine.PostEvent(glassBreakSounds[UnityEngine.Random.Range(0, glassBreakSounds.Length)], user.gameObject);
            GameObject gameObject = new GameObject("silencer");
            SilencerInstance silencerInstance = gameObject.AddComponent<SilencerInstance>();
            silencerInstance.TriggerSilencer(user.specRigidbody.UnitCenter, 20f, 10,
            (GameObject)BraveResources.Load("Global VFX/BlankVFX_Ghost", ".prefab"), 0f, 3f, 3f, 3f, 30f, 3f, 0.25f, user, false, false);
        }


    }
}