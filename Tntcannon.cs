using Alexandria.ItemAPI;
using Gungeon;
using MonoMod;
using System.Collections.Generic;
using UnityEngine;

namespace SteveCC
{
    public class TntCannon : GunBehaviour
    {
        public static ExplosionData tntBoom;

        public static void Add()
        {
            Gun gun = ETGMod.Databases.Items.NewGun("Mini TNT cannon", "tnt_cannon");
            Game.Items.Rename("outdated_gun_mods:mini_tnt_cannon", "scc:tnt_cannon");
            gun.gameObject.AddComponent<TntCannon>();

            gun.SetShortDescription("BANG!");
            gun.SetLongDescription("TNT powered TNT launcher\n\n" + "base bustin' fun");

            gun.SetupSprite(null, "tnt_cannon_idle_001", 1); // idle animation FPS
            gun.SetAnimationFPS(gun.shootAnimation, 20); // fire animation FPS
            gun.SetAnimationFPS(gun.reloadAnimation, 15); // reload animation FPS

            Gun baseBow = PickupObjectDatabase.GetById(8) as Gun;
            gun.AddProjectileModuleFrom(baseBow, true, false);

            Projectile projectile = UnityEngine.Object.Instantiate<Projectile>(gun.DefaultModule.projectiles[0]);
            projectile.gameObject.SetActive(false);
            FakePrefab.MarkAsFakePrefab(projectile.gameObject);
            UnityEngine.Object.DontDestroyOnLoad(projectile);
            projectile.transform.parent = gun.barrelOffset;

            gun.DefaultModule.ammoCost = 1;
            gun.DefaultModule.shootStyle = ProjectileModule.ShootStyle.SemiAutomatic;
            gun.DefaultModule.cooldownTime = 1f;          // fire rate
            gun.DefaultModule.numberOfShotsInClip = 9;    // clip size
            gun.reloadTime = 2f;                        // reload time (seconds)
            gun.InfiniteAmmo = false;                     // weather to have infinite ammo
            gun.SetBaseMaxAmmo(64);
            gun.PreventNormalFireAudio = true;            // stops the base game's default fire SFX from also playing

            // ---- CUSTOM AMMO SPRITE ----
            gun.DefaultModule.ammoType = GameUIAmmoType.AmmoType.CUSTOM;
            gun.DefaultModule.customAmmoType = CustomClipAmmoTypeToolbox.AddCustomAmmoType(
                "TNT Ammo",
                "SteveCC/Resources/CustomGunAmmoTypes/TNT_clipfull",    // ammo sprite
                "SteveCC/Resources/CustomGunAmmoTypes/TNT_clipempty");  // ammo sprite

            projectile.baseData.damage = 8f;    // damage per projectile (varies a bit)
            projectile.baseData.speed = 17f;    // shot speed
            projectile.baseData.force = 8f;     // knockback
            projectile.baseData.range = 18f;    // how far before despawning
            gun.DefaultModule.angleVariance = 8f;   // spread, in degrees

            projectile.SetProjectileSpriteRight("tnt_grenade", 9, 9, false, tk2dBaseSprite.Anchor.MiddleCenter, 9, 9);

            // ---- EXPLODE ON CONTACT + REVEAL SECRET WALLS ----
            // Source: BottleRocket.cs in OnceMoreIntoTheBreach
            tntBoom = new ExplosionData()
            {
                effect = GameManager.Instance.Dungeon.sharedSettingsPrefab.DefaultSmallExplosionData.effect, // stock explosion VFX
                ignoreList = new List<SpeculativeRigidbody>(),
                ss = GameManager.Instance.Dungeon.sharedSettingsPrefab.DefaultExplosionData.ss, // base-game screen shake preset
                damageRadius = 2.5f,
                damageToPlayer = 0f,       // don't hurt the player who fired it
                doDamage = true,
                damage = 7,               // separate pool from projectile.baseData.damage (direct hit)
                doDestroyProjectiles = false,
                doForce = true,
                debrisForce = 15f,
                preventPlayerForce = true,
                explosionDelay = 0.1f,
                usesComprehensiveDelay = false,
                doScreenShake = true,
                playDefaultSFX = true,    // intentionally layered with the custom Fuse/Explosion clips below
                force = 20,
                breakSecretWalls = true,   // reveals secret walls on explosion
                secretWallsRadius = 3.5f,
            };

            ExplosiveModifier boom = projectile.gameObject.GetOrAddComponent<ExplosiveModifier>();
            boom.explosionData = tntBoom;
            boom.doExplosion = true;
            gun.DefaultModule.projectiles[0] = projectile; // reassign the modified bullet back onto the gun
            gun.quality = PickupObject.ItemQuality.EXCLUDED;
            gun.encounterTrackable.EncounterGuid = "scc_tnt_cannon"; // must be globally unique

            ETGMod.Databases.Items.Add(gun, null, "ANY");
        }

        public override void OnPostFired(PlayerController player, Gun gun)
        {
            base.OnPostFired(player, gun);
            string[] gunFireClips = { "Fuse" };
            gun.PreventNormalFireAudio = true;
            AkSoundEngine.PostEvent(gunFireClips[UnityEngine.Random.Range(0, gunFireClips.Length)], gun.gameObject);
        }

        public override void OnReloadPressed(PlayerController player, Gun gun, bool manual)
        {
            base.OnReloadPressed(player, gun, manual);
            string[] reloadClips = { "Grass_dig1", "Grass_dig2", "Grass_dig3", "Grass_dig4" };
            if (gun.ClipShotsRemaining < gun.ClipCapacity)
            {
                AkSoundEngine.PostEvent(reloadClips[UnityEngine.Random.Range(0, reloadClips.Length)], gun.gameObject);
            }
        }

        public override void PostProcessProjectile(Projectile projectile)
        {
            base.PostProcessProjectile(projectile);
            string[] landClips = { "Explosion1", "Explosion2", "Explosion3", "Explosion4" };
            projectile.specRigidbody.OnTileCollision += (CollisionData tileCollision) =>
            {
                AkSoundEngine.PostEvent(landClips[UnityEngine.Random.Range(0, landClips.Length)], projectile.gameObject);
            };

            projectile.OnHitEnemy += (Projectile proj, SpeculativeRigidbody hitRigidbody, bool killed) =>
            {
                AkSoundEngine.PostEvent(landClips[UnityEngine.Random.Range(0, landClips.Length)], proj.gameObject);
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