using UnityEngine;
using Alexandria.ItemAPI;

namespace SteveCC
{
    class Looting : PassiveItem
    {
        public float chanceToActivate = 0.3f;

        public int CurrencyToGiveMin = 0;
        public int CurrencyToGiveMax = 4; // one more than you expect, random is max exclusinve

        public static void Init()
        {
            string ItemName = "Looting";

            string SpriteDirectory = "SteveCC/Resources/Looting";

            GameObject obj = new GameObject(ItemName);

            var item = obj.AddComponent<Looting>();

            ItemBuilder.AddSpriteToObject(ItemName, SpriteDirectory, obj);

            string shortDesc = "Lucky!";
            string longDesc = "Enemies drop casings when they die \n \n Last I checked you couldnt put this on a ranged weapon";
            ItemBuilder.SetupItem(item, shortDesc, longDesc, "scc");

            item.quality = PickupObject.ItemQuality.EXCLUDED;
        }

        public override void Pickup(PlayerController player)
        {
            if (!m_pickedUp)
            {
                base.Pickup(player);

                // Fires whenever the player kills something with a
                // HealthHaver (enemies, bosses, some breakables).
                player.OnKilledEnemyContext += OnKilledEnemyContext;
            }
        }

        private void OnKilledEnemyContext(PlayerController player, HealthHaver healthHaver)
        {
            if (UnityEngine.Random.value > chanceToActivate)
            {
                return; // do nothing
            }

            Vector2 deathPosition = (healthHaver.specRigidbody != null)
                ? healthHaver.specRigidbody.UnitCenter
                : (Vector2)healthHaver.transform.position; // fallback if no rigidbody

            SpawnCasings(player, deathPosition);
        }

        private void SpawnCasings(PlayerController player, Vector2 position)
        {
            int amountToDrop = UnityEngine.Random.Range(CurrencyToGiveMin, CurrencyToGiveMax);
            if (amountToDrop <= 0)
            {
                return;
            }

            AkSoundEngine.PostEvent("Play_OBJ_coin_spill_01", base.gameObject);

            LootEngine.SpawnCurrency(position, amountToDrop);
        }

        public override DebrisObject Drop(PlayerController player)
        {
            DebrisObject debrisObject = base.Drop(player);
            player.OnKilledEnemyContext -= OnKilledEnemyContext;
            return debrisObject;
        }
    }
}