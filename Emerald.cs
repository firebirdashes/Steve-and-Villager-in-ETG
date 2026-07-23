using Alexandria.BreakableAPI;
using Alexandria.ItemAPI;
using Gungeon;
using MonoMod;
using System.Collections.Generic;
using UnityEngine;

namespace SteveCC
{
    public class Emerald : GunBehaviour
    {
        public static void Add()
        {
            Gun gun = ETGMod.Databases.Items.NewGun("Emerald", "sccemerald");
            Game.Items.Rename("outdated_gun_mods:emerald", "scc:emerald");
            gun.gameObject.AddComponent<Emerald>();
            

            gun.SetShortDescription("Star Trader!");
            gun.SetLongDescription("simple monetary currency, now in gun form\n\n" + "would you like to trade?");

            gun.SetupSprite(null, "sccemerald_idle_001", 1); // idle animation FPS
            gun.SetAnimationFPS(gun.shootAnimation, 25); // fire animation FPS
            gun.SetAnimationFPS(gun.reloadAnimation, 2); // reload animation FPS

            Gun baseBow = PickupObjectDatabase.GetById(8) as Gun;
            gun.AddProjectileModuleFrom(baseBow, true, false);

            Projectile projectile = UnityEngine.Object.Instantiate<Projectile>(gun.DefaultModule.projectiles[0]);
            projectile.gameObject.SetActive(false);
            FakePrefab.MarkAsFakePrefab(projectile.gameObject);
            UnityEngine.Object.DontDestroyOnLoad(projectile);
            projectile.transform.parent = gun.barrelOffset;

            gun.DefaultModule.ammoCost = 1;
            gun.DefaultModule.shootStyle = ProjectileModule.ShootStyle.SemiAutomatic;
            gun.DefaultModule.cooldownTime = 0.3f;          // fire rate
            gun.DefaultModule.numberOfShotsInClip = 16;        // clip size
            gun.reloadTime = 0.8f;                            // reload time (seconds)
            gun.InfiniteAmmo = true;                          // weather to have infinite ammo
            gun.SetBaseMaxAmmo(0);                            // irrelevant when InfiniteAmmo is true, but set for cleanliness
            gun.PreventNormalFireAudio = true;                // stops the base game's default fire SFX from also playing

            // ---- CUSTOM AMMO SPRITE ----
            gun.DefaultModule.ammoType = GameUIAmmoType.AmmoType.CUSTOM;
            gun.DefaultModule.customAmmoType = CustomClipAmmoTypeToolbox.AddCustomAmmoType(
                "Emerald Ammo",
                "SteveCC/Resources/CustomGunAmmoTypes/mcemerald_clipfull",
                "SteveCC/Resources/CustomGunAmmoTypes/mcemerald_clipempty");

            projectile.baseData.damage = 6f;                // damage per projectile (varies a bit)
            projectile.baseData.speed = 22f;                 // shot speed
            projectile.baseData.force = 8f;                  // knockback
            projectile.baseData.range = 20f;                 // how far before despawning
            projectile.AdditionalScaleMultiplier = 1f;
            gun.DefaultModule.angleVariance = 5f;              // spread, in degrees
            projectile.SetProjectileSpriteRight("sccemerald", 16, 16, false, tk2dBaseSprite.Anchor.MiddleCenter, 16, 16);

            // create debris (taken from OMITB code)
            GameObject villagerDebris = BreakableAPIToolbox.GenerateDebrisObject($"SteveCC/Resources/Debris/sccemerald.png", true, 1, 1, 540, 180).gameObject;
            projectile.hitEffects = new ProjectileImpactVFXPool()
            {
                suppressHitEffectsIfOffscreen = false,
                suppressMidairDeathVfx = false,
                overrideMidairZHeight = -1,
                overrideEarlyDeathVfx = villagerDebris,
                overrideMidairDeathVFX = villagerDebris,
                midairInheritsVelocity = true,
                midairInheritsFlip = true,
                midairInheritsRotation = true,
                alwaysUseMidair = true,
                CenterDeathVFXOnProjectile = false,
                HasProjectileDeathVFX = true
            };

            gun.DefaultModule.projectiles[0] = projectile; // reassign the modified bullet back onto the gun

            gun.quality = PickupObject.ItemQuality.EXCLUDED;
            gun.encounterTrackable.EncounterGuid = "scc_emerald"; // must be globally unique

            ETGMod.Databases.Items.Add(gun, null, "ANY");
        }

        public override void OnPostFired(PlayerController player, Gun gun)
        {
            base.OnPostFired(player, gun);
            gun.PreventNormalFireAudio = true;
            AkSoundEngine.PostEvent("Snes_pop", gun.gameObject);
        }

        public override void OnReloadPressed(PlayerController player, Gun gun, bool manual)
        {
            base.OnReloadPressed(player, gun, manual);
            if (gun.ClipShotsRemaining < gun.ClipCapacity)
            {
                AkSoundEngine.PostEvent("sccbow_reload", gun.gameObject);
            }
        }

        public override void PostProcessProjectile(Projectile projectile)
        {
            base.PostProcessProjectile(projectile);

            string[] arrowLandClips = { "Random_break" };
            projectile.specRigidbody.OnTileCollision += (CollisionData tileCollision) =>
            {
                AkSoundEngine.PostEvent(arrowLandClips[UnityEngine.Random.Range(0, arrowLandClips.Length)], projectile.gameObject);
            };

            string[] arrowHitClips = { "Amethyst_Cluster_break1", "Amethyst_Cluster_break2", "Amethyst_Cluster_break3", "Amethyst_Cluster_break4" };
            projectile.OnHitEnemy += (Projectile proj, SpeculativeRigidbody hitRigidbody, bool killed) =>
            {
                AkSoundEngine.PostEvent(arrowHitClips[UnityEngine.Random.Range(0, arrowHitClips.Length)], proj.gameObject);
            };
        }

        public override void Update()
        {
            base.Update();
            if (gun != null) gun.PreventNormalFireAudio = true;
        }

        public override void OnPlayerPickup(PlayerController playerOwner)
        {
            base.OnPlayerPickup(playerOwner);
            AkSoundEngine.PostEvent("Snes_pop", gun.gameObject);
        }

    }
}