using Alexandria.BreakableAPI;
using Alexandria.ItemAPI;
using Gungeon;
using MonoMod;
using System.Collections.Generic;
using UnityEngine;

namespace SteveCC
{
    public class Villager_launcher : GunBehaviour
    {
        public static ExplosionData villagerBoom;

        public static void Add()
        {
            Gun gun = ETGMod.Databases.Items.NewGun("Villager Launcher", "sccvillager");
            Game.Items.Rename("outdated_gun_mods:villager_launcher", "scc:villager_launcher");
            gun.gameObject.AddComponent<Villager_launcher>();

            gun.SetShortDescription("Du Du DU du, Villager news");
            gun.SetLongDescription("This towering, timber-trimmed, trigger-twitching, tube-bodied testificate throws terrified testificates through the turbulent, thunderous, treacherous skies, the talking launcher itself being Villager #27, tirelessly tossing its teammates until they touch terrain and terminate in tremendous, totally theatrical explosions.\n\n" + "Tradition tells that this terrifying, triumphantly terrible tool was thoughtfully tinkered together by Villagers #13 and #4, transforming #27 into the tireless throwing titan that to this day transports testificates toward their thunderous, terminal touchdowns.");

            gun.SetupSprite(null, "sccvillager_idle_001", 1); // idle animation FPS
            gun.SetAnimationFPS(gun.shootAnimation, 20); // fire animation FPS
            gun.SetAnimationFPS(gun.reloadAnimation, 15); // reload animation FPS

            Gun baseBow = PickupObjectDatabase.GetById(39) as Gun;
            gun.AddProjectileModuleFrom(baseBow, true, false);

            Projectile projectile = UnityEngine.Object.Instantiate<Projectile>(gun.DefaultModule.projectiles[0]);
            projectile.gameObject.SetActive(false);
            FakePrefab.MarkAsFakePrefab(projectile.gameObject);
            UnityEngine.Object.DontDestroyOnLoad(projectile);
            projectile.transform.parent = gun.barrelOffset;

            gun.DefaultModule.ammoCost = 1;
            gun.DefaultModule.shootStyle = ProjectileModule.ShootStyle.SemiAutomatic;
            gun.DefaultModule.cooldownTime = 1f;          // fire rate
            gun.DefaultModule.numberOfShotsInClip = 1;    // clip size
            gun.reloadTime = 1.5f;                        // reload time (seconds)
            gun.InfiniteAmmo = false;                     // weather to have infinite ammo
            gun.SetBaseMaxAmmo(128);
            gun.PreventNormalFireAudio = true;              // stops the base game's default fire SFX from also playing

            // ---- CUSTOM AMMO SPRITE ----
            gun.DefaultModule.ammoType = GameUIAmmoType.AmmoType.CUSTOM;
            gun.DefaultModule.customAmmoType = CustomClipAmmoTypeToolbox.AddCustomAmmoType(
                "Villager Ammo",
                "SteveCC/Resources/CustomGunAmmoTypes/villager_clipfull",
                "SteveCC/Resources/CustomGunAmmoTypes/villager_clipempty");

            projectile.baseData.damage = 15f;   // damage per projectile (varies a bit)
            projectile.baseData.speed = 17f;    // shot speed
            projectile.baseData.force = 8f;     // knockback
            projectile.baseData.range = 20f;    // how far before despawning
            gun.DefaultModule.angleVariance = 2f;   // spread, in degrees

            projectile.SetProjectileSpriteRight("sccvillager", 32, 16, false, tk2dBaseSprite.Anchor.MiddleCenter, 30, 7);

            GameObject villagerDebris = BreakableAPIToolbox.GenerateDebrisObject($"SteveCC/Resources/Debris/sccvillager.png", true, 1, 1, 0, 0).gameObject;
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

            villagerBoom = new ExplosionData()
            {
                effect = GameManager.Instance.Dungeon.sharedSettingsPrefab.DefaultSmallExplosionData.effect, // stock explosion VFX
                ignoreList = new List<SpeculativeRigidbody>(),
                ss = GameManager.Instance.Dungeon.sharedSettingsPrefab.DefaultExplosionData.ss, // base-game screen shake preset
                damageRadius = 2.5f,
                damageToPlayer = 0f,       // don't hurt the player who fired it
                doDamage = true,
                damage = 10,               // separate pool from projectile.baseData.damage (direct hit)
                doDestroyProjectiles = false,
                doForce = true,
                debrisForce = 15f,
                preventPlayerForce = true,
                explosionDelay = 0.1f,
                usesComprehensiveDelay = false,
                doScreenShake = true,
                playDefaultSFX = true,    // intentionally layered with the custom vn_explode/vn_ow clips below
                force = 20,
                breakSecretWalls = true,   // reveals secret walls on explosion
                secretWallsRadius = 3.5f,
            };

            ExplosiveModifier boom = projectile.gameObject.GetOrAddComponent<ExplosiveModifier>();
            boom.explosionData = villagerBoom;
            boom.doExplosion = true;
            gun.DefaultModule.projectiles[0] = projectile;  // reassign the modified bullet back onto the gun
            gun.quality = PickupObject.ItemQuality.EXCLUDED;
            gun.encounterTrackable.EncounterGuid = "scc_villager_launcher";// must be globally unique

            ETGMod.Databases.Items.Add(gun, null, "ANY");
        }

        public override void OnPostFired(PlayerController player, Gun gun)
        {
            base.OnPostFired(player, gun);
            string[] gunFireClips = { "vn_bang1", "vn_bang2" };
            gun.PreventNormalFireAudio = true;
            AkSoundEngine.PostEvent(gunFireClips[UnityEngine.Random.Range(0, gunFireClips.Length)], gun.gameObject);
        }

        public override void OnReloadPressed(PlayerController player, Gun gun, bool manual)
        {
            base.OnReloadPressed(player, gun, manual);
            string[] reloadClips = { "vn_reloading" };
            if (gun.ClipShotsRemaining < gun.ClipCapacity)
            {
                AkSoundEngine.PostEvent(reloadClips[UnityEngine.Random.Range(0, reloadClips.Length)], gun.gameObject);
            }
        }

        public override void PostProcessProjectile(Projectile projectile)
        {
            base.PostProcessProjectile(projectile);

            string[] landClips = { "vn_explode1", "vn_explode2", "vn_ow2", "vn_ow3", "vn_ow4", "vn_ow5" };
            projectile.specRigidbody.OnTileCollision += (CollisionData tileCollision) =>
            {
                AkSoundEngine.PostEvent(landClips[UnityEngine.Random.Range(0, landClips.Length)], projectile.gameObject);
            };

            string[] hitClips = { "vn_yay" };
            projectile.OnHitEnemy += (Projectile proj, SpeculativeRigidbody hitRigidbody, bool killed) =>
            {
                AkSoundEngine.PostEvent(landClips[UnityEngine.Random.Range(0, landClips.Length)], proj.gameObject); // explosion sound
                AkSoundEngine.PostEvent(hitClips[UnityEngine.Random.Range(0, hitClips.Length)], proj.gameObject);   // "success" bark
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
            AkSoundEngine.PostEvent("villager_news", gun.gameObject);
        }
    }
}