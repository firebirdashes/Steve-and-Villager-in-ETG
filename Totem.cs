using Alexandria.ItemAPI;
using Alexandria.Misc;
using Gungeon;
using UnityEngine;

namespace SteveCC
{
    // Sources for the two real hooks this relies on, both confirmed directly from
    // OnceMoreIntoTheBreach code:
    //   - healthHaver.OnPreDeath  -- TinHeart.cs (Misc Passives)
    //   - Owner.ForceBlank()      -- TinHeart.cs (Misc Passives)
    //   - otherPlayer.ResurrectFromBossKill() -- HealPlayerItem.cs (Friendship Cookie)
    //   - player.RemoveActiveItem(id) -- Recyclinder.cs / ItemCoupon.cs (Actives)
    public class TotemOfUndying : PlayerItem
    {
        public static int TotemOfUndyingItemID;
        private PlayerController m_owner;

        public static void Add()
        {
            string ItemName = "Totem of Undying";
            GameObject obj = new GameObject(ItemName);
            var item = obj.AddComponent<TotemOfUndying>();

            // Adjust the resource path below to wherever your icon actually lives.
            ItemBuilder.AddSpriteToObject(ItemName, "SteveCC/Resources/Totemofundying_icon", obj);
            ItemBuilder.SetupItem(item, "Postmortal!", "Revives you, but only once (also can revive your friend)", "scc");
            ItemBuilder.SetCooldownType(item, ItemBuilder.CooldownType.Damage, 0f); // nocooldown -- it's single-use
            item.consumable = false; // handle removal ourselves via RemoveActiveItem, not the base consumable flow
            item.quality = PickupObject.ItemQuality.B;

            TotemOfUndyingItemID = item.PickupObjectId;
        }

        // ---- PRIMARY TRIGGER: intercept lethal damage before it lands ----
        // ModifyDamage runs before health hits 0,
        // Confirmed real signature from TinHeart.cs.
        private void ModifyDamage(HealthHaver player, HealthHaver.ModifyDamageEventArgs args)
        {
            if (m_owner == null) return;
            if (m_owner.NextHitWillKillPlayer(args.InitialDamage))
            {
                args.ModifiedDamage = 0f; // block the lethal hit entirely
                Trigger();
            }
        }

        // ---- BACKUP TRIGGER: catches death sources ModifyDamage doesn't (pits, instant-kill effects, etc.)
        private void OnPreDeath(Vector2 damageDirection)
        {
            Trigger();
        }

        private void Trigger()
        {
            if (m_owner == null) return;

            // cancel both
            m_owner.healthHaver.OnPreDeath -= OnPreDeath;
            m_owner.healthHaver.ModifyDamage -= ModifyDamage;

            float maxHealth = m_owner.healthHaver.GetMaxHealth();
            m_owner.healthHaver.ApplyHealing(maxHealth); // top off to full
            m_owner.ForceBlank();

            AkSoundEngine.PostEvent("totem_pop", m_owner.gameObject);

            // consumes the item, matching Recyclinder/ItemCoupon's own ordering of "do the effect, then remove yourself".
            m_owner.RemoveActiveItem(this.PickupObjectId);
        }

        // ---- MANUAL USE: revive a downed co-op partner, copied from friendship cookie ----
        public override void DoEffect(PlayerController user)
        {
            if (GameManager.Instance.CurrentGameType == GameManager.GameType.COOP_2_PLAYER)
            {
                PlayerController otherPlayer = GameManager.Instance.GetOtherPlayer(user);
                if (otherPlayer != null && otherPlayer.healthHaver.IsDead)
                {
                    otherPlayer.ResurrectFromBossKill();
                    AkSoundEngine.PostEvent("totem_pop", user.gameObject);
                    user.RemoveActiveItem(this.PickupObjectId);
                }
            }
        }

        public override bool CanBeUsed(PlayerController user)
        {
            // Only manually usable when there's actually a downed partner to revive
            // prevents manual use in singleplayer (unlike stock friendship cookie, take that dodge roll)
            if (GameManager.Instance.CurrentGameType == GameManager.GameType.COOP_2_PLAYER)
            {
                PlayerController otherPlayer = GameManager.Instance.GetOtherPlayer(user);
                return otherPlayer != null && otherPlayer.healthHaver.IsDead;
            }
            return false;
        }

        public override void Pickup(PlayerController player)
        {
            m_owner = player;
            player.healthHaver.OnPreDeath += OnPreDeath;
            player.healthHaver.ModifyDamage += ModifyDamage;
            base.Pickup(player);
        }

        public override void OnDestroy()
        {
            if (m_owner != null)
            {
                m_owner.healthHaver.OnPreDeath -= OnPreDeath;
                m_owner.healthHaver.ModifyDamage -= ModifyDamage;
            }
            base.OnDestroy();
        }
    }
}