using Alexandria.BreakableAPI;
using Alexandria.ItemAPI;
using Gungeon;
using MonoMod;
using UnityEngine;

namespace SteveCC
{
    public class BowGun : GunBehaviour
    {
        public static void Add()
        {
            Gun gun = ETGMod.Databases.Items.NewGun("Minecraft Bow", "sccbow");
            Game.Items.Rename("outdated_gun_mods:minecraft_bow", "scc:sccbow");
            gun.gameObject.AddComponent<BowGun>();

            gun.SetShortDescription("Bulseye!");
            gun.SetLongDescription("A simple ranged weapon crafted of 3 sticks and 3 string\n\n" + "trusty ranged weaponry");

            gun.SetupSprite(null, "sccbow_idle_001", 1); // idle animation FPS
            gun.SetAnimationFPS(gun.shootAnimation, 18); // fire animation FPS
            gun.SetAnimationFPS(gun.reloadAnimation, 5); // reload animation FPS

            Gun baseBow = PickupObjectDatabase.GetById(8) as Gun;
            gun.AddProjectileModuleFrom(baseBow, true, false);

            Projectile projectile = UnityEngine.Object.Instantiate<Projectile>(gun.DefaultModule.projectiles[0]);
            projectile.gameObject.SetActive(false);
            FakePrefab.MarkAsFakePrefab(projectile.gameObject);
            UnityEngine.Object.DontDestroyOnLoad(projectile);
            projectile.transform.parent = gun.barrelOffset;

            gun.DefaultModule.ammoCost = 1;
            gun.DefaultModule.shootStyle = ProjectileModule.ShootStyle.SemiAutomatic;
            gun.DefaultModule.cooldownTime = 0.4f;          // fire rate
            gun.DefaultModule.numberOfShotsInClip = 8;        // clip size
            gun.reloadTime = 1.0f;                            // reload time (seconds)
            gun.InfiniteAmmo = true;                          // weather to have infinite ammo
            gun.SetBaseMaxAmmo(0);                            // irrelevant when InfiniteAmmo is true, but set for cleanliness
            gun.PreventNormalFireAudio = true;                // stops the base game's default fire SFX from also playing

            // ---- CUSTOM AMMO SPRITE ----
            gun.DefaultModule.ammoType = GameUIAmmoType.AmmoType.CUSTOM;
            gun.DefaultModule.customAmmoType = CustomClipAmmoTypeToolbox.AddCustomAmmoType(
                "Arrow Ammo",
                "SteveCC/Resources/CustomGunAmmoTypes/mcarrow_clipfull", // ammo sprite
                "SteveCC/Resources/CustomGunAmmoTypes/mcarrow_clipempty"); // ammo sprite

            projectile.baseData.damage = 5f;                // damage per projectile (varies a bit)
            projectile.baseData.speed = 22f;                 // shot speed
            projectile.baseData.force = 8f;                  // knockback
            projectile.baseData.range = 20f;                 // how far before despawning
            projectile.AdditionalScaleMultiplier = 1f;
            gun.DefaultModule.angleVariance = 5f;              // spread, in degrees
            projectile.SetProjectileSpriteRight("bow_arrow", 16, 5, false, tk2dBaseSprite.Anchor.MiddleCenter, 16, 7);
            // 16,5 = sprite pixel dimensions; false = no light emission; 16,7 = hitbox size

            // create debris (taken from OMITB code)
            GameObject villagerDebris = BreakableAPIToolbox.GenerateDebrisObject($"SteveCC/Resources/Debris/sccarrow.png", true, 1, 1, 0, 0).gameObject;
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
            gun.encounterTrackable.EncounterGuid = "scc_bow"; // must be globally unique

            ETGMod.Databases.Items.Add(gun, null, "ANY");
        }

        public override void OnPostFired(PlayerController player, Gun gun)
        {
            base.OnPostFired(player, gun);
            gun.PreventNormalFireAudio = true;
            AkSoundEngine.PostEvent("sccbow_fire", gun.gameObject);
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

            string[] arrowLandClips = { "arrow_land_000", "arrow_land_001", "arrow_land_002", "arrow_land_003" };
            projectile.specRigidbody.OnTileCollision += (CollisionData tileCollision) =>
            {
                AkSoundEngine.PostEvent(arrowLandClips[UnityEngine.Random.Range(0, arrowLandClips.Length)], projectile.gameObject);
            };

            string[] arrowHitClips = { "arrow_hit_000" };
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