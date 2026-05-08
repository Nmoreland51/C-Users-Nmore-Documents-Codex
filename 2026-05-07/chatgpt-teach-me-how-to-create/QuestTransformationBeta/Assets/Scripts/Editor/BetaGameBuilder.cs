// Keep this under Assets/Scripts/Editor; it adds the menu item that generates the Signal Breaker beta scene.
#if UNITY_EDITOR
using System;
using System.IO;
using TransformationPrototype.Abilities;
using TransformationPrototype.Beta.Desktop;
using TransformationPrototype.Beta.Enemies;
using TransformationPrototype.Beta.Mission;
using TransformationPrototype.Combat;
using TransformationPrototype.Forms;
using TransformationPrototype.Input;
using TransformationPrototype.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;
using UnityEngine.SceneManagement;
using UnityEngine.UI;

namespace TransformationPrototype.Editor
{
    public static class BetaGameBuilder
    {
        private const string RootMenu = "Transformation Prototype";
        private const string FormsPath = "Assets/Forms";
        private const string MaterialsPath = "Assets/Materials";
        private const string CityMaterialsPath = "Assets/Materials/City";
        private const string PrefabsPath = "Assets/Prefabs";
        private const string AbilityPrefabsPath = "Assets/Prefabs/Abilities";
        private const string EnemyPrefabsPath = "Assets/Prefabs/Enemies";
        private const string ScenesPath = "Assets/Scenes";
        private const string SettingsPath = "Assets/Settings";
        private const string TexturesPath = "Assets/Textures";
        private const string GeneratedTexturesPath = "Assets/Textures/Generated";
        private const string CityFbxPath = "Assets/Models/City/uploads_files_2303244_CITY+BUILDINGS.fbx";
        private const string AssetStoreCityParentName = "AssetStore_Japanese_City_Stage";
        private const string KenneyCityParentName = "Kenney_CC0_City_Stage";
        private const string KenneyCommercialFbxPath = "Assets/ThirdParty/KenneyCity/Extracted/CityKitCommercial/Models/FBX format";
        private const string KenneyRoadsFbxPath = "Assets/ThirdParty/KenneyCity/Extracted/CityKitRoads/Models/FBX format";

        [MenuItem(RootMenu + "/Create Beta Mission Scene")]
        public static void CreateBetaMissionScene()
        {
            EnsureFolders();
            AssetDatabase.Refresh();

            Material humanMaterial = CreateMaterial("M_Human", new Color(0.35f, 0.75f, 1f));
            Material heatblastMaterial = CreateMaterial("M_Heatblast", new Color(1f, 0.22f, 0.04f));
            Material xlr8Material = CreateMaterial("M_XLR8", new Color(0.1f, 0.65f, 1f));
            Material fourArmsMaterial = CreateMaterial("M_FourArms", new Color(0.95f, 0.12f, 0.08f));
            Material diamondheadMaterial = CreateMaterial("M_Diamondhead", new Color(0.25f, 0.95f, 1f));
            Material greyMatterMaterial = CreateMaterial("M_GreyMatter", new Color(0.55f, 0.72f, 0.5f));
            Material upgradeMaterial = CreateMaterial("M_Upgrade", new Color(0.05f, 1f, 0.25f));
            Material stinkflyMaterial = CreateMaterial("M_Stinkfly", new Color(0.7f, 0.95f, 0.08f));
            Material ripjawsMaterial = CreateMaterial("M_Ripjaws", new Color(0.05f, 0.35f, 1f));
            Material ghostfreakMaterial = CreateMaterial("M_Ghostfreak", new Color(0.72f, 0.62f, 1f));
            Material wildmuttMaterial = CreateMaterial("M_Wildmutt", new Color(1f, 0.42f, 0.05f));
            Material labMaterial = CreateMaterial("M_BetaLab", new Color(0.16f, 0.18f, 0.23f));
            Material darkMaterial = CreateMaterial("M_BetaDark", new Color(0.045f, 0.055f, 0.075f));
            Material droneMaterial = CreateMaterial("M_Drone", new Color(0.95f, 0.28f, 0.18f));
            Material shieldMaterial = CreateMaterial("M_ShieldBot", new Color(0.2f, 0.65f, 1f));
            Material heavyMaterial = CreateMaterial("M_HeavyBot", new Color(0.9f, 0.75f, 0.2f));
            Material triggerMaterial = CreateMaterial("M_TriggerGreen", new Color(0.1f, 1f, 0.55f));
            Material barrierMaterial = CreateMaterial("M_FourArmsBarrier", new Color(0.95f, 0.7f, 0.1f));
            Material portalMaterial = CreateMaterial("M_WinPortal", new Color(0.2f, 1f, 0.9f));

            GameObject heatblastProjectile = CreateProjectilePrefab(
                "HeatblastFireballProjectile",
                PrimitiveType.Sphere,
                heatblastMaterial,
                Vector3.one * 0.18f,
                "Heatblast",
                35f,
                damage =>
                {
                    damage.SplashRadius = 0.75f;
                    damage.BurnDamagePerSecond = 5f;
                    damage.BurnSeconds = 2.5f;
                });
            GameObject diamondShardProjectile = CreateProjectilePrefab(
                "DiamondheadShardProjectile",
                PrimitiveType.Capsule,
                diamondheadMaterial,
                new Vector3(0.06f, 0.22f, 0.06f),
                "Diamondhead",
                28f,
                damage =>
                {
                    damage.PierceCount = 2;
                    damage.DestroyOnAnyCollision = false;
                });
            GameObject stinkflyGooProjectile = CreateProjectilePrefab(
                "StinkflyGooProjectile",
                PrimitiveType.Sphere,
                stinkflyMaterial,
                Vector3.one * 0.16f,
                "Stinkfly",
                18f,
                damage =>
                {
                    damage.SlowMultiplier = 0.35f;
                    damage.SlowSeconds = 3f;
                });
            GameObject handGlow = CreateHandVfxPrefab();
            GameObject heatblastAbility = CreateAbilityPrefab<FireballAbility>("HeatblastFireballAbility", ability =>
            {
                ability.ProjectilePrefab = heatblastProjectile;
                ability.EnergyCost = 10f;
                ability.CooldownSeconds = 0.28f;
                ability.ProjectileSpeed = 9f;
                ability.Damage = 35f;
                ability.DamageTag = "Heatblast";
            });
            GameObject xlr8Ability = CreateAbilityPrefab<DashAbility>("XLR8DashAbility", ability =>
            {
                ability.EnergyCost = 14f;
                ability.CooldownSeconds = 0.7f;
                ability.DashDistance = 1.7f;
                ability.DashDuration = 0.13f;
            });
            GameObject fourArmsAbility = CreateAbilityPrefab<HeavyPunchAbility>("FourArmsShockwavePunchAbility", ability =>
            {
                ability.EnergyCost = 12f;
                ability.CooldownSeconds = 0.55f;
                ability.Damage = 70f;
                ability.PunchRadius = 0.75f;
                ability.KnockbackDistance = 1.1f;
                ability.DamageTag = "Four Arms";
            });
            GameObject diamondheadAbility = CreateAbilityPrefab<CrystalShardAbility>("DiamondheadShardAbility", ability =>
            {
                ability.ShardPrefab = diamondShardProjectile;
                ability.EnergyCost = 11f;
                ability.CooldownSeconds = 0.35f;
            });
            GameObject greyMatterAbility = CreateAbilityPrefab<ScanPulseAbility>("GreyMatterScanAbility", ability =>
            {
                ability.EnergyCost = 8f;
                ability.CooldownSeconds = 0.75f;
            });
            GameObject upgradeAbility = CreateAbilityPrefab<HackPulseAbility>("UpgradeHackAbility", ability =>
            {
                ability.EnergyCost = 12f;
                ability.CooldownSeconds = 1f;
            });
            GameObject stinkflyAbility = CreateAbilityPrefab<GooProjectileAbility>("StinkflyGooAbility", ability =>
            {
                ability.GooPrefab = stinkflyGooProjectile;
                ability.EnergyCost = 9f;
                ability.CooldownSeconds = 0.35f;
            });
            GameObject ripjawsAbility = CreateAbilityPrefab<BiteLungeAbility>("RipjawsBiteAbility", ability =>
            {
                ability.EnergyCost = 10f;
                ability.CooldownSeconds = 0.55f;
            });
            GameObject ghostfreakAbility = CreateAbilityPrefab<PhaseAbility>("GhostfreakPhaseAbility", ability =>
            {
                ability.EnergyCost = 18f;
                ability.CooldownSeconds = 3.5f;
            });
            GameObject wildmuttAbility = CreateAbilityPrefab<LeapClawTrackAbility>("WildmuttLeapClawAbility", ability =>
            {
                ability.EnergyCost = 11f;
                ability.CooldownSeconds = 0.65f;
            });

            GameObject humanVisual = CreateAlienVisualPrefab("HumanVisual", humanMaterial, PrimitiveType.Capsule, new Vector3(0.28f, 0.75f, 0.28f));
            GameObject heatblastVisual = CreateAlienVisualPrefab("HeatblastVisual", heatblastMaterial, PrimitiveType.Capsule, new Vector3(0.32f, 0.9f, 0.32f));
            GameObject xlr8Visual = CreateAlienVisualPrefab("XLR8Visual", xlr8Material, PrimitiveType.Capsule, new Vector3(0.22f, 0.95f, 0.22f));
            GameObject fourArmsVisual = CreateAlienVisualPrefab("FourArmsVisual", fourArmsMaterial, PrimitiveType.Cube, new Vector3(0.62f, 0.95f, 0.42f));
            GameObject diamondheadVisual = CreateAlienVisualPrefab("DiamondheadVisual", diamondheadMaterial, PrimitiveType.Cylinder, new Vector3(0.36f, 0.85f, 0.36f));
            GameObject greyMatterVisual = CreateAlienVisualPrefab("GreyMatterVisual", greyMatterMaterial, PrimitiveType.Sphere, new Vector3(0.28f, 0.28f, 0.28f));
            GameObject upgradeVisual = CreateAlienVisualPrefab("UpgradeVisual", upgradeMaterial, PrimitiveType.Capsule, new Vector3(0.25f, 0.85f, 0.25f));
            GameObject stinkflyVisual = CreateAlienVisualPrefab("StinkflyVisual", stinkflyMaterial, PrimitiveType.Cube, new Vector3(0.55f, 0.32f, 0.85f));
            GameObject ripjawsVisual = CreateAlienVisualPrefab("RipjawsVisual", ripjawsMaterial, PrimitiveType.Capsule, new Vector3(0.35f, 0.82f, 0.35f));
            GameObject ghostfreakVisual = CreateAlienVisualPrefab("GhostfreakVisual", ghostfreakMaterial, PrimitiveType.Sphere, new Vector3(0.45f, 0.7f, 0.25f));
            GameObject wildmuttVisual = CreateAlienVisualPrefab("WildmuttVisual", wildmuttMaterial, PrimitiveType.Capsule, new Vector3(0.5f, 0.55f, 0.7f));

            FormData human = CreateForm("Human", humanMaterial.color, 100f, 1f, 0f, humanVisual, null, null);
            FormData heatblast = CreateForm("Heatblast", heatblastMaterial.color, 110f, 1f, 5f, heatblastVisual, handGlow, heatblastAbility);
            FormData xlr8 = CreateForm("XLR8", xlr8Material.color, 90f, 4f, 4f, xlr8Visual, handGlow, xlr8Ability);
            FormData fourArms = CreateForm("Four Arms", fourArmsMaterial.color, 185f, 0.85f, 4f, fourArmsVisual, handGlow, fourArmsAbility);
            FormData diamondhead = CreateForm("Diamondhead", diamondheadMaterial.color, 140f, 0.95f, 4.5f, diamondheadVisual, handGlow, diamondheadAbility);
            FormData greyMatter = CreateForm("Grey Matter", greyMatterMaterial.color, 70f, 0.8f, 2f, greyMatterVisual, handGlow, greyMatterAbility);
            FormData upgrade = CreateForm("Upgrade", upgradeMaterial.color, 100f, 1.05f, 4f, upgradeVisual, handGlow, upgradeAbility);
            FormData stinkfly = CreateForm("Stinkfly", stinkflyMaterial.color, 90f, 1.15f, 4f, stinkflyVisual, handGlow, stinkflyAbility);
            FormData ripjaws = CreateForm("Ripjaws", ripjawsMaterial.color, 125f, 1f, 3.5f, ripjawsVisual, handGlow, ripjawsAbility);
            FormData ghostfreak = CreateForm("Ghostfreak", ghostfreakMaterial.color, 85f, 1.1f, 5f, ghostfreakVisual, handGlow, ghostfreakAbility);
            FormData wildmutt = CreateForm("Wildmutt", wildmuttMaterial.color, 115f, 1.35f, 4f, wildmuttVisual, handGlow, wildmuttAbility);
            FormData[] aliens =
            {
                heatblast,
                xlr8,
                fourArms,
                diamondhead,
                greyMatter,
                upgrade,
                stinkfly,
                ripjaws,
                ghostfreak,
                wildmutt
            };

            GameObject enemyProjectile = CreateEnemyProjectilePrefab();
            EnemyController dronePrefab = CreateEnemyPrefab(
                "FlyingDrone",
                EnemyController.EnemyKind.FlyingDrone,
                droneMaterial,
                45f,
                "Heatblast",
                1.4f,
                2.4f,
                enemyProjectile);
            EnemyController shieldPrefab = CreateEnemyPrefab(
                "ShieldBot",
                EnemyController.EnemyKind.ShieldBot,
                shieldMaterial,
                65f,
                "Four Arms",
                0.8f,
                1.4f,
                enemyProjectile);
            EnemyController heavyPrefab = CreateEnemyPrefab(
                "HeavyBot",
                EnemyController.EnemyKind.HeavyBot,
                heavyMaterial,
                135f,
                string.Empty,
                0.55f,
                1.25f,
                enemyProjectile);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            RenderSettings.ambientLight = new Color(0.26f, 0.3f, 0.38f);

            CreateLighting();
            Material asphaltMaterial = CreateMaterial("M_CityAsphalt", new Color(0.055f, 0.06f, 0.07f));
            Material buildingBaseMaterial = CreateMaterial("M_CityBuildingBase", new Color(0.14f, 0.18f, 0.23f));
            CreateCityStage(asphaltMaterial, buildingBaseMaterial);
            PlayerBuild player = CreatePlayer(human, aliens, humanMaterial);
            BetaHud hud = CreateHud(player.Energy, player.TransformationManager);

            GameObject[] xlr8Gates = CreateXlr8Gates(triggerMaterial);
            Damageable fourArmsBarrier = CreateFourArmsBarrier(barrierMaterial);
            GameObject portal = CreateWinPortal(portalMaterial);

            WaveSpawner heatblastWave = CreateWaveSpawner(
                "Heatblast Trial Spawner",
                player.PlayerRoot.transform,
                dronePrefab,
                shieldPrefab,
                heavyPrefab,
                enemyProjectile,
                new[]
                {
                    new WaveSpawner.WaveDefinition { WaveName = "Drone Calibration", FlyingDrones = 3 }
                },
                new[]
                {
                    new Vector3(-1.6f, 1.6f, 4.2f),
                    new Vector3(0f, 1.7f, 4.5f),
                    new Vector3(1.6f, 1.6f, 4.2f)
                });

            WaveSpawner finalWave = CreateWaveSpawner(
                "Final Arena Spawner",
                player.PlayerRoot.transform,
                dronePrefab,
                shieldPrefab,
                heavyPrefab,
                enemyProjectile,
                new[]
                {
                    new WaveSpawner.WaveDefinition { WaveName = "Signal Sparks", FlyingDrones = 2, ShieldBots = 1 },
                    new WaveSpawner.WaveDefinition { WaveName = "Shield Pulse", FlyingDrones = 2, ShieldBots = 2 },
                    new WaveSpawner.WaveDefinition { WaveName = "Heavy Lock", FlyingDrones = 2, ShieldBots = 1, HeavyBots = 1 }
                },
                new[]
                {
                    new Vector3(-2.25f, 0.55f, 5.7f),
                    new Vector3(0f, 0.55f, 6.15f),
                    new Vector3(2.25f, 0.55f, 5.7f),
                    new Vector3(-1.3f, 0.55f, 3.8f),
                    new Vector3(1.3f, 0.55f, 3.8f)
                });

            GameObject missionObject = new GameObject("Mission Manager - Signal Breaker");
            MissionManager mission = missionObject.AddComponent<MissionManager>();
            mission.TransformationManager = player.TransformationManager;
            mission.Hud = hud;
            mission.HeatblastWave = heatblastWave;
            mission.FinalWave = finalWave;
            mission.FourArmsBarrier = fourArmsBarrier;
            mission.Xlr8Gates = xlr8Gates;
            mission.WinPortal = portal;
            mission.HeatblastForm = heatblast;
            mission.Xlr8Form = xlr8;
            mission.FourArmsForm = fourArms;

            AssignMissionToTriggers(xlr8Gates, mission);

            string scenePath = $"{ScenesPath}/SignalBreakerBeta.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            EditorBuildSettings.scenes = new[]
            {
                new EditorBuildSettingsScene(scenePath, true)
            };
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
            Debug.Log($"Signal Breaker beta scene created at {scenePath}");
        }

        [MenuItem(RootMenu + "/Add City Stage To Open Scene")]
        public static void AddCityStageToOpenScene()
        {
            EnsureFolders();
            AssetDatabase.Refresh();

            GameObject existingStage = GameObject.Find("City_Stage");
            if (existingStage != null)
            {
                UnityEngine.Object.DestroyImmediate(existingStage);
            }

            GameObject existingBackground = GameObject.Find("City_Background");
            if (existingBackground != null)
            {
                UnityEngine.Object.DestroyImmediate(existingBackground);
            }

            RemoveLegacyArenaObjects();

            Material asphaltMaterial = CreateMaterial("M_CityAsphalt", new Color(0.055f, 0.06f, 0.07f));
            Material buildingMaterial = CreateMaterial("M_CityBuildingBase", new Color(0.14f, 0.18f, 0.23f));
            CreateCityStage(asphaltMaterial, buildingMaterial);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("City_Stage added to the open scene.");
        }

        private struct PlayerBuild
        {
            public GameObject PlayerRoot;
            public EnergyPool Energy;
            public TransformationManager TransformationManager;
        }

        private static void EnsureFolders()
        {
            CreateFolder("Assets", "Forms");
            CreateFolder("Assets", "Materials");
            CreateFolder("Assets/Materials", "City");
            CreateFolder("Assets", "Models");
            CreateFolder("Assets/Models", "City");
            CreateFolder("Assets", "Prefabs");
            CreateFolder("Assets/Prefabs", "Abilities");
            CreateFolder("Assets/Prefabs", "Enemies");
            CreateFolder("Assets", "Scenes");
            CreateFolder("Assets", "Settings");
            CreateFolder("Assets", "Textures");
            CreateFolder("Assets/Textures", "Generated");
        }

        private static void CreateFolder(string parent, string child)
        {
            string path = $"{parent}/{child}";
            if (!AssetDatabase.IsValidFolder(path))
            {
                AssetDatabase.CreateFolder(parent, child);
            }
        }

        private static Material CreateMaterial(string name, Color color)
        {
            return CreateMaterialAtPath(MaterialsPath, name, color);
        }

        private static Material CreateMaterialAtPath(string folderPath, string name, Color color)
        {
            string path = $"{folderPath}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(GetLitShader());
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static Material CreateEmissionMaterial(string name, Color color, float intensity)
        {
            return CreateEmissionMaterialAtPath(MaterialsPath, name, color, intensity);
        }

        private static Material CreateEmissionMaterialAtPath(string folderPath, string name, Color color, float intensity)
        {
            Material material = CreateMaterialAtPath(folderPath, name, color);
            Color emission = color * Mathf.Max(0.1f, intensity);
            if (material.HasProperty("_EmissionColor"))
            {
                material.SetColor("_EmissionColor", emission);
            }

            if (material.HasProperty("_Emission"))
            {
                material.SetColor("_Emission", emission);
            }

            material.EnableKeyword("_EMISSION");
            EditorUtility.SetDirty(material);
            return material;
        }

        private enum CityPattern
        {
            Asphalt,
            Concrete,
            WallPanels,
            WindowGrid,
            Storefront,
            Paint,
            Metal,
            Tech
        }

        private struct CityTextureMaterials
        {
            public Material Asphalt;
            public Material Concrete;
            public Material BuildingWall;
            public Material WindowLit;
            public Material WindowDark;
            public Material Storefront;
            public Material CrosswalkPaint;
            public Material LanePaint;
            public Material Metal;
            public Material NeonGreen;
            public Material NeonPink;
            public Material NeonBlue;
        }

        private static Material CreatePatternMaterial(
            string name,
            Color baseColor,
            Color accentColor,
            CityPattern pattern,
            bool emissive = false,
            float emissionIntensity = 1f)
        {
            Material material = emissive
                ? CreateEmissionMaterialAtPath(CityMaterialsPath, name, baseColor, emissionIntensity)
                : CreateMaterialAtPath(CityMaterialsPath, name, baseColor);
            Texture2D texture = CreateOrLoadPatternTexture(name, baseColor, accentColor, pattern);
            if (texture != null)
            {
                material.mainTexture = texture;
                if (material.HasProperty("_BaseMap"))
                {
                    material.SetTexture("_BaseMap", texture);
                    material.SetTextureScale("_BaseMap", pattern == CityPattern.WindowGrid ? new Vector2(1f, 1f) : new Vector2(2f, 2f));
                }

                if (material.HasProperty("_MainTex"))
                {
                    material.SetTexture("_MainTex", texture);
                    material.SetTextureScale("_MainTex", pattern == CityPattern.WindowGrid ? new Vector2(1f, 1f) : new Vector2(2f, 2f));
                }
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D CreateOrLoadPatternTexture(string name, Color baseColor, Color accentColor, CityPattern pattern)
        {
            EnsureFolders();
            string path = $"{GeneratedTexturesPath}/{name}_Pattern.png";
            Texture2D existing = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (existing != null)
            {
                return existing;
            }

            Texture2D texture = new Texture2D(64, 64, TextureFormat.RGBA32, false);
            for (int y = 0; y < 64; y++)
            {
                for (int x = 0; x < 64; x++)
                {
                    texture.SetPixel(x, y, GetPatternPixel(x, y, baseColor, accentColor, pattern));
                }
            }

            texture.Apply();
            File.WriteAllBytes(path, texture.EncodeToPNG());
            AssetDatabase.ImportAsset(path);
            Texture2D imported = AssetDatabase.LoadAssetAtPath<Texture2D>(path);
            if (imported != null)
            {
                imported.wrapMode = TextureWrapMode.Repeat;
                imported.filterMode = FilterMode.Point;
                EditorUtility.SetDirty(imported);
            }

            UnityEngine.Object.DestroyImmediate(texture);
            return imported;
        }

        private static Material CreateDownloadedCityMaterial(
            string materialName,
            string assetId,
            Color fallbackColor,
            Vector2 tiling,
            bool emissive = false,
            Color emissionColor = default,
            float emissionIntensity = 1f)
        {
            Material material = emissive
                ? CreateEmissionMaterialAtPath(CityMaterialsPath, materialName, emissionColor == default ? fallbackColor : emissionColor, emissionIntensity)
                : CreateMaterialAtPath(CityMaterialsPath, materialName, fallbackColor);

            Texture2D color = LoadCityTexture(assetId, "Color", false);
            Texture2D normal = LoadCityTexture(assetId, "NormalGL", true);
            Texture2D ao = LoadCityTexture(assetId, "AmbientOcclusion", false);
            Texture2D metalness = LoadCityTexture(assetId, "Metalness", false);

            if (color != null)
            {
                AssignTexture(material, "_BaseMap", color, tiling);
                AssignTexture(material, "_MainTex", color, tiling);
                material.mainTexture = color;
            }

            if (normal != null)
            {
                AssignTexture(material, "_BumpMap", normal, tiling);
                if (material.HasProperty("_BumpScale"))
                {
                    material.SetFloat("_BumpScale", 0.45f);
                }

                material.EnableKeyword("_NORMALMAP");
            }

            if (ao != null)
            {
                AssignTexture(material, "_OcclusionMap", ao, tiling);
                if (material.HasProperty("_OcclusionStrength"))
                {
                    material.SetFloat("_OcclusionStrength", 0.55f);
                }
            }

            if (metalness != null)
            {
                AssignTexture(material, "_MetallicGlossMap", metalness, tiling);
                material.EnableKeyword("_METALLICSPECGLOSSMAP");
                if (material.HasProperty("_Metallic"))
                {
                    material.SetFloat("_Metallic", materialName.Contains("Metal") ? 0.7f : 0.1f);
                }
            }

            if (material.HasProperty("_Smoothness"))
            {
                material.SetFloat("_Smoothness", materialName.Contains("Glass") || materialName.Contains("Window") ? 0.75f : 0.35f);
            }

            EditorUtility.SetDirty(material);
            return material;
        }

        private static Texture2D LoadCityTexture(string assetId, string suffix, bool normalMap)
        {
            string path = $"{TexturesPath}/City/{assetId}_1K-JPG/{assetId}_1K-JPG_{suffix}.jpg";
            TextureImporter importer = AssetImporter.GetAtPath(path) as TextureImporter;
            if (importer != null)
            {
                bool changed = false;
                TextureImporterType desiredType = normalMap ? TextureImporterType.NormalMap : TextureImporterType.Default;
                if (importer.textureType != desiredType)
                {
                    importer.textureType = desiredType;
                    changed = true;
                }

                if (importer.maxTextureSize > 2048)
                {
                    importer.maxTextureSize = 2048;
                    changed = true;
                }

                if (changed)
                {
                    importer.SaveAndReimport();
                }
            }

            return AssetDatabase.LoadAssetAtPath<Texture2D>(path);
        }

        private static void AssignTexture(Material material, string property, Texture texture, Vector2 tiling)
        {
            if (!material.HasProperty(property) || texture == null)
            {
                return;
            }

            material.SetTexture(property, texture);
            material.SetTextureScale(property, tiling);
        }

        private static Color GetPatternPixel(int x, int y, Color baseColor, Color accentColor, CityPattern pattern)
        {
            int hash = Mathf.Abs((x * 37 + y * 17 + x * y * 3) % 100);
            float noise = (hash - 50) / 255f;
            switch (pattern)
            {
                case CityPattern.Asphalt:
                    return Color.Lerp(baseColor, accentColor, (x % 13 == 0 || y % 17 == 0) ? 0.22f : 0.04f + hash / 700f) + new Color(noise, noise, noise, 0f);
                case CityPattern.Concrete:
                    return Color.Lerp(baseColor, accentColor, (x % 16 == 0 || y % 16 == 0) ? 0.35f : 0.08f + hash / 900f);
                case CityPattern.WallPanels:
                    return Color.Lerp(baseColor, accentColor, (x % 18 < 2 || y % 22 < 2) ? 0.4f : 0.08f);
                case CityPattern.WindowGrid:
                    return (x % 14 < 9 && y % 12 < 7) ? accentColor : baseColor;
                case CityPattern.Storefront:
                    return (y % 18 < 4 || x % 22 < 3) ? accentColor : baseColor;
                case CityPattern.Paint:
                    return Color.Lerp(baseColor, accentColor, hash / 1000f);
                case CityPattern.Metal:
                    return Color.Lerp(baseColor, accentColor, (x + y) % 19 < 3 ? 0.35f : 0.08f);
                case CityPattern.Tech:
                    return (x % 20 < 3 || y % 20 < 3) ? accentColor : baseColor;
                default:
                    return baseColor;
            }
        }

        private static CityTextureMaterials CreateCityTextureMaterials()
        {
            AssetDatabase.Refresh();
            CityTextureMaterials materials = new CityTextureMaterials
            {
                Asphalt = CreateDownloadedCityMaterial("City_Asphalt", "Road012A", new Color(0.045f, 0.05f, 0.058f), new Vector2(4f, 4f)),
                Concrete = CreateDownloadedCityMaterial("City_Concrete", "Concrete048", new Color(0.38f, 0.39f, 0.38f), new Vector2(3f, 3f)),
                BuildingWall = CreateDownloadedCityMaterial("City_BuildingFacade", "Bricks097", new Color(0.16f, 0.2f, 0.25f), new Vector2(2f, 3f)),
                WindowLit = CreateDownloadedCityMaterial("City_WindowLit", "Facade001", new Color(0.02f, 0.18f, 0.2f), new Vector2(1f, 1f), true, new Color(0.08f, 0.95f, 0.7f), 1.7f),
                WindowDark = CreateDownloadedCityMaterial("City_WindowDark", "Facade001", new Color(0.02f, 0.05f, 0.08f), new Vector2(1f, 1f)),
                Storefront = CreatePatternMaterial("City_Storefront", new Color(0.08f, 0.28f, 0.24f), new Color(0.12f, 1f, 0.58f), CityPattern.Storefront, true, 1.6f),
                CrosswalkPaint = CreatePatternMaterial("City_CrosswalkPaint", new Color(0.78f, 0.83f, 0.82f), new Color(1f, 1f, 0.95f), CityPattern.Paint),
                LanePaint = CreatePatternMaterial("City_LanePaint", new Color(1f, 0.76f, 0.08f), new Color(1f, 0.95f, 0.35f), CityPattern.Paint),
                Metal = CreateDownloadedCityMaterial("City_Metal", "CorrugatedSteel009", new Color(0.08f, 0.09f, 0.1f), new Vector2(2f, 2f)),
                NeonGreen = CreatePatternMaterial("City_NeonGreen", new Color(0.04f, 0.5f, 0.24f), new Color(0.1f, 1f, 0.45f), CityPattern.Tech, true, 2.2f),
                NeonPink = CreatePatternMaterial("City_NeonPink", new Color(0.44f, 0.04f, 0.24f), new Color(1f, 0.1f, 0.62f), CityPattern.Tech, true, 2.1f),
                NeonBlue = CreatePatternMaterial("City_NeonBlue", new Color(0.03f, 0.18f, 0.46f), new Color(0.12f, 0.7f, 1f), CityPattern.Tech, true, 2.1f)
            };
            CreateDownloadedCityMaterial("City_Glass", "Facade001", new Color(0.03f, 0.08f, 0.1f), new Vector2(1f, 1f));
            return materials;
        }

        private static Shader GetLitShader()
        {
            Shader urpLit = Shader.Find("Universal Render Pipeline/Lit");
            Shader standard = Shader.Find("Standard");
            if (GraphicsSettings.currentRenderPipeline != null && urpLit != null)
            {
                return urpLit;
            }

            return standard != null ? standard : urpLit;
        }

        [MenuItem(RootMenu + "/Add City Background To Open Scene")]
        public static void AddCityBackgroundToOpenScene()
        {
            AddCityStageToOpenScene();
        }

        [MenuItem(RootMenu + "/Add Invisible Map Barriers To Open Scene")]
        public static void AddInvisibleMapBarriersToOpenScene()
        {
            EnsureFolders();

            GameObject existingBarriers = GameObject.Find("Map_Edge_Barriers");
            if (existingBarriers != null)
            {
                UnityEngine.Object.DestroyImmediate(existingBarriers);
            }

            GameObject cityRoot = GameObject.Find("City_Stage");
            if (cityRoot == null)
            {
                cityRoot = new GameObject("City_Stage");
            }

            Material boundaryMaterial = CreateMaterial("M_MapBoundaryRail", new Color(0.08f, 0.16f, 0.2f));
            Material markerMaterial = CreateEmissionMaterial("M_CityPathMarkerGlow", new Color(0.08f, 0.75f, 1f), 1.8f);
            CreateMapEdgeBarriers(cityRoot.transform, boundaryMaterial, markerMaterial);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            Debug.Log("Invisible map barriers added to the open scene.");
        }

        [MenuItem(RootMenu + "/Apply City Texture Materials To Open Scene")]
        public static void ApplyCityTextureMaterialsToOpenScene()
        {
            EnsureFolders();
            CityTextureMaterials materials = CreateCityTextureMaterials();
            ApplyCityTextureMaterialsToCurrentScene(materials);
        }

        [MenuItem(RootMenu + "/Apply City Texture Materials To SignalBreaker Scene")]
        public static void ApplyCityTextureMaterialsToSignalBreakerScene()
        {
            EnsureFolders();
            EditorSceneManager.OpenScene($"{ScenesPath}/SignalBreakerBeta.unity");
            CityTextureMaterials materials = CreateCityTextureMaterials();
            ApplyCityTextureMaterialsToCurrentScene(materials);
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
        }

        private static void ApplyCityTextureMaterialsToCurrentScene(CityTextureMaterials materials)
        {
            GameObject cityRoot = GameObject.Find("City_Stage");
            if (cityRoot == null)
            {
                Debug.LogWarning("City_Stage was not found. Open the city scene before applying city texture materials.");
                return;
            }

            ApplyCityTextureMaterials(cityRoot.transform, materials);
            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("City texture-style materials applied to City_Stage.");
        }

        [MenuItem(RootMenu + "/Use Imported Japanese City Stage")]
        public static void UseImportedJapaneseCityStage()
        {
            EnsureFolders();

            string signalBreakerPath = $"{ScenesPath}/SignalBreakerBeta.unity";
            if (SceneManager.GetActiveScene().path != signalBreakerPath && File.Exists(signalBreakerPath))
            {
                EditorSceneManager.OpenScene(signalBreakerPath);
            }

            string scenePath = FindJapaneseCityAssetPath("Scene");
            string prefabPath = FindJapaneseCityAssetPath("Prefab");
            if (string.IsNullOrEmpty(scenePath) && string.IsNullOrEmpty(prefabPath))
            {
                const string message =
                    "Japanese Otaku City or Japanese Matsuri City is not imported yet.\n\n" +
                    "In Unity, open Window > Package Manager > My Assets, download/import one of these free Asset Store packages, then run this menu again:\n" +
                    "Transformation Prototype > Use Imported Japanese City Stage";
                EditorUtility.DisplayDialog("City package missing", message, "OK");
                Debug.LogWarning(message);
                return;
            }

            GameObject oldImportedStage = GameObject.Find(AssetStoreCityParentName);
            if (oldImportedStage != null)
            {
                UnityEngine.Object.DestroyImmediate(oldImportedStage);
            }

            GameObject importedStage = new GameObject(AssetStoreCityParentName);
            if (!string.IsNullOrEmpty(scenePath))
            {
                ImportJapaneseCitySceneRoots(scenePath, importedStage.transform);
            }
            else
            {
                GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(prefabPath);
                if (prefab != null)
                {
                    GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
                    if (instance != null)
                    {
                        instance.name = Path.GetFileNameWithoutExtension(prefabPath);
                        instance.transform.SetParent(importedStage.transform, true);
                    }
                }
            }

            RemoveImportedStageCamerasAndUi(importedStage.transform);
            FitImportedStageToPrototype(importedStage.transform);
            DisableImportedStageColliders(importedStage.transform);
            HideGeneratedCityRenderers();
            HideStageRenderers(KenneyCityParentName);
            DisableStageColliders(KenneyCityParentName);
            CreateImportedStageCollisionShell(importedStage.transform);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log($"Using imported Japanese city stage from {(string.IsNullOrEmpty(scenePath) ? prefabPath : scenePath)}.");
        }

        private static string FindJapaneseCityAssetPath(string assetType)
        {
            string[] guids = AssetDatabase.FindAssets($"t:{assetType}");
            string bestPath = string.Empty;
            int bestScore = 0;
            for (int i = 0; i < guids.Length; i++)
            {
                string path = AssetDatabase.GUIDToAssetPath(guids[i]);
                string key = path.ToLowerInvariant();
                int score = 0;
                if (key.Contains("otaku"))
                {
                    score += 30;
                }

                if (key.Contains("matsuri"))
                {
                    score += 30;
                }

                if (key.Contains("akihabara"))
                {
                    score += 40;
                }

                if (key.Contains("zrnassets") || key.Contains("pq_remake"))
                {
                    score += 30;
                }

                if (key.Contains("japanese"))
                {
                    score += 10;
                }

                if (key.Contains("zenrin"))
                {
                    score += 8;
                }

                if (key.Contains("city"))
                {
                    score += 5;
                }

                if (key.Contains("demo") || key.Contains("sample"))
                {
                    score += 3;
                }

                if (score > bestScore)
                {
                    bestScore = score;
                    bestPath = path;
                }
            }

            return bestScore >= 30 ? bestPath : string.Empty;
        }

        private static void ImportJapaneseCitySceneRoots(string scenePath, Transform parent)
        {
            Scene targetScene = SceneManager.GetActiveScene();
            Scene importedScene = EditorSceneManager.OpenScene(scenePath, OpenSceneMode.Additive);
            GameObject[] roots = importedScene.GetRootGameObjects();
            for (int i = 0; i < roots.Length; i++)
            {
                GameObject root = roots[i];
                SceneManager.MoveGameObjectToScene(root, targetScene);
                root.transform.SetParent(parent, true);
            }

            EditorSceneManager.CloseScene(importedScene, true);
        }

        private static void RemoveImportedStageCamerasAndUi(Transform parent)
        {
            Camera[] cameras = parent.GetComponentsInChildren<Camera>(true);
            for (int i = 0; i < cameras.Length; i++)
            {
                UnityEngine.Object.DestroyImmediate(cameras[i].gameObject);
            }

            AudioListener[] listeners = parent.GetComponentsInChildren<AudioListener>(true);
            for (int i = 0; i < listeners.Length; i++)
            {
                UnityEngine.Object.DestroyImmediate(listeners[i]);
            }

            Canvas[] canvases = parent.GetComponentsInChildren<Canvas>(true);
            for (int i = 0; i < canvases.Length; i++)
            {
                UnityEngine.Object.DestroyImmediate(canvases[i].gameObject);
            }
        }

        private static void FitImportedStageToPrototype(Transform parent)
        {
            Bounds bounds;
            if (!TryGetRendererBounds(parent, out bounds))
            {
                parent.position = Vector3.zero;
                return;
            }

            float footprint = Mathf.Max(bounds.size.x, bounds.size.z);
            if (footprint > 0.01f)
            {
                float scale = Mathf.Clamp(38f / footprint, 0.03f, 12f);
                parent.localScale *= scale;
            }

            if (!TryGetRendererBounds(parent, out bounds))
            {
                return;
            }

            Vector3 targetCenter = new Vector3(0f, bounds.center.y, 5f);
            Vector3 offset = targetCenter - bounds.center;
            offset.y = -bounds.min.y;
            parent.position += offset;
        }

        private static bool TryGetRendererBounds(Transform parent, out Bounds bounds)
        {
            Renderer[] renderers = parent.GetComponentsInChildren<Renderer>(true);
            bounds = new Bounds(parent.position, Vector3.zero);
            bool found = false;
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                if (!found)
                {
                    bounds = renderers[i].bounds;
                    found = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return found;
        }

        private static void DisableImportedStageColliders(Transform parent)
        {
            Collider[] colliders = parent.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        private static void HideGeneratedCityRenderers()
        {
            HideStageRenderers("City_Stage");
        }

        private static void HideStageRenderers(string stageName)
        {
            GameObject stage = GameObject.Find(stageName);
            if (stage == null)
            {
                return;
            }

            Renderer[] renderers = stage.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                renderers[i].enabled = false;
            }
        }

        private static void DisableStageColliders(string stageName)
        {
            GameObject stage = GameObject.Find(stageName);
            if (stage == null)
            {
                return;
            }

            Collider[] colliders = stage.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        private static void CreateImportedStageCollisionShell(Transform parent)
        {
            GameObject floor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            floor.name = "Imported City Gameplay Collision Floor";
            floor.transform.SetParent(parent);
            floor.transform.position = new Vector3(0f, -0.08f, 5f);
            floor.transform.localScale = new Vector3(34f, 0.16f, 34f);
            Renderer renderer = floor.GetComponent<Renderer>();
            if (renderer != null)
            {
                UnityEngine.Object.DestroyImmediate(renderer);
            }
        }

        [MenuItem(RootMenu + "/Use Kenney CC0 City Stage")]
        public static void UseKenneyCc0CityStage()
        {
            EnsureFolders();
            AssetDatabase.Refresh();

            string signalBreakerPath = $"{ScenesPath}/SignalBreakerBeta.unity";
            if (SceneManager.GetActiveScene().path != signalBreakerPath && File.Exists(signalBreakerPath))
            {
                EditorSceneManager.OpenScene(signalBreakerPath);
            }

            if (!File.Exists($"{KenneyCommercialFbxPath}/building-a.fbx") || !File.Exists($"{KenneyRoadsFbxPath}/road-straight.fbx"))
            {
                Debug.LogWarning("Kenney City Kit files were not found. Expected them under Assets/ThirdParty/KenneyCity/Extracted.");
                EditorUtility.DisplayDialog("Kenney city kit missing", "Kenney city kit files were not found under Assets/ThirdParty/KenneyCity/Extracted.", "OK");
                return;
            }

            GameObject existing = GameObject.Find(KenneyCityParentName);
            if (existing != null)
            {
                UnityEngine.Object.DestroyImmediate(existing);
            }

            GameObject root = new GameObject(KenneyCityParentName);
            HideGeneratedCityRenderers();
            CreateKenneyRoadGrid(root.transform);
            CreateKenneyBuildingRing(root.transform);
            CreateKenneyCityProps(root.transform);
            CreateImportedStageCollisionShell(root.transform);

            EditorSceneManager.MarkSceneDirty(SceneManager.GetActiveScene());
            EditorSceneManager.SaveScene(SceneManager.GetActiveScene());
            AssetDatabase.SaveAssets();
            Debug.Log("Kenney CC0 city stage applied to SignalBreakerBeta.");
        }

        private static void CreateKenneyRoadGrid(Transform parent)
        {
            const float tile = 4f;
            string straight = $"{KenneyRoadsFbxPath}/road-straight.fbx";
            string crossing = $"{KenneyRoadsFbxPath}/road-crossing.fbx";
            string intersection = $"{KenneyRoadsFbxPath}/road-intersection.fbx";

            for (int z = -2; z <= 4; z++)
            {
                InstantiateKenneyModel(straight, parent, $"Kenney Main Road {z}", new Vector3(0f, 0f, z * tile), Quaternion.identity, Vector3.one * 2.8f);
            }

            for (int x = -3; x <= 3; x++)
            {
                InstantiateKenneyModel(straight, parent, $"Kenney Cross Street {x}", new Vector3(x * tile, 0f, 8f), Quaternion.Euler(0f, 90f, 0f), Vector3.one * 2.8f);
            }

            InstantiateKenneyModel(crossing, parent, "Kenney Central Crossing", new Vector3(0f, 0.02f, 0f), Quaternion.identity, Vector3.one * 2.8f);
            InstantiateKenneyModel(intersection, parent, "Kenney Arena Intersection", new Vector3(0f, 0.02f, 8f), Quaternion.identity, Vector3.one * 2.8f);
        }

        private static void CreateKenneyBuildingRing(Transform parent)
        {
            string[] buildingNames =
            {
                "building-a", "building-c", "building-e", "building-g",
                "building-skyscraper-a", "building-skyscraper-c",
                "low-detail-building-wide-a", "low-detail-building-n"
            };
            Vector3[] positions =
            {
                new Vector3(-10f, 0f, -5f), new Vector3(10f, 0f, -4f), new Vector3(-12f, 0f, 3f), new Vector3(12f, 0f, 5f),
                new Vector3(-13f, 0f, 14f), new Vector3(13f, 0f, 16f), new Vector3(-8f, 0f, 22f), new Vector3(8f, 0f, 22f)
            };
            float[] rotations = { 10f, -12f, 6f, -8f, 14f, -16f, 0f, 0f };
            float[] scales = { 2.1f, 2.2f, 2.4f, 2.3f, 2.8f, 2.8f, 2.2f, 2.2f };

            for (int i = 0; i < positions.Length; i++)
            {
                string path = $"{KenneyCommercialFbxPath}/{buildingNames[i]}.fbx";
                InstantiateKenneyModel(path, parent, $"Kenney {buildingNames[i]}", positions[i], Quaternion.Euler(0f, rotations[i], 0f), Vector3.one * scales[i]);
            }
        }

        private static void CreateKenneyCityProps(Transform parent)
        {
            string light = $"{KenneyRoadsFbxPath}/light-square.fbx";
            string cone = $"{KenneyRoadsFbxPath}/construction-cone.fbx";
            string barrier = $"{KenneyRoadsFbxPath}/construction-barrier.fbx";
            string sign = $"{KenneyRoadsFbxPath}/sign-highway.fbx";
            Vector3[] lampPositions =
            {
                new Vector3(-5.5f, 0f, -3f), new Vector3(5.5f, 0f, -3f),
                new Vector3(-5.5f, 0f, 8f), new Vector3(5.5f, 0f, 8f),
                new Vector3(-5.5f, 0f, 16f), new Vector3(5.5f, 0f, 16f)
            };

            for (int i = 0; i < lampPositions.Length; i++)
            {
                InstantiateKenneyModel(light, parent, $"Kenney Street Light {i + 1}", lampPositions[i], Quaternion.identity, Vector3.one * 2.4f);
            }

            InstantiateKenneyModel(sign, parent, "Kenney Mission Street Sign", new Vector3(-4f, 0f, -1.5f), Quaternion.Euler(0f, 25f, 0f), Vector3.one * 2.2f);
            InstantiateKenneyModel(barrier, parent, "Kenney Arena Barrier Left", new Vector3(-3.5f, 0f, 12f), Quaternion.Euler(0f, 18f, 0f), Vector3.one * 2.2f);
            InstantiateKenneyModel(barrier, parent, "Kenney Arena Barrier Right", new Vector3(3.5f, 0f, 12f), Quaternion.Euler(0f, -18f, 0f), Vector3.one * 2.2f);
            InstantiateKenneyModel(cone, parent, "Kenney Spawn Cone A", new Vector3(-1.7f, 0f, -2.8f), Quaternion.identity, Vector3.one * 2.2f);
            InstantiateKenneyModel(cone, parent, "Kenney Spawn Cone B", new Vector3(1.7f, 0f, -2.8f), Quaternion.identity, Vector3.one * 2.2f);
        }

        private static GameObject InstantiateKenneyModel(string path, Transform parent, string name, Vector3 position, Quaternion rotation, Vector3 scale)
        {
            GameObject prefab = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (prefab == null)
            {
                Debug.LogWarning($"Kenney model missing or not imported yet: {path}");
                return null;
            }

            GameObject instance = PrefabUtility.InstantiatePrefab(prefab) as GameObject;
            if (instance == null)
            {
                return null;
            }

            instance.name = name;
            instance.transform.SetParent(parent);
            instance.transform.position = position;
            instance.transform.rotation = rotation;
            instance.transform.localScale = scale;
            return instance;
        }

        private static void RemoveLegacyArenaObjects()
        {
            string[] names =
            {
                "Mission Floor",
                "Back Wall",
                "Left Wall",
                "Right Wall",
                "Training Rail Left",
                "Training Rail Right",
                "Final Arena Marker"
            };

            for (int i = 0; i < names.Length; i++)
            {
                GameObject existing = GameObject.Find(names[i]);
                if (existing != null)
                {
                    UnityEngine.Object.DestroyImmediate(existing);
                }
            }
        }

        private static void CreateCityStage(Material streetMaterial, Material buildingMaterial)
        {
            GameObject cityRoot = new GameObject("City_Stage");
            cityRoot.transform.position = Vector3.zero;

            Material sidewalkMaterial = CreateMaterial("M_CitySidewalk", new Color(0.33f, 0.34f, 0.35f));
            Material curbMaterial = CreateMaterial("M_CityCurb", new Color(0.62f, 0.64f, 0.62f));
            Material laneMaterial = CreateMaterial("M_CityLanePaint", new Color(1f, 0.82f, 0.18f));
            Material crosswalkMaterial = CreateMaterial("M_CityCrosswalk", new Color(0.88f, 0.92f, 0.9f));
            Material glassMaterial = CreateMaterial("M_CityGlass", new Color(0.05f, 0.25f, 0.34f));
            Material fbxMaterial = CreateMaterial("M_CityFbxPlaceholder", new Color(0.18f, 0.22f, 0.28f));
            Material pathMarkerMaterial = CreateEmissionMaterial("M_CityPathMarkerGlow", new Color(0.08f, 0.75f, 1f), 1.8f);
            Material reactorCoreMaterial = CreateEmissionMaterial("M_LandmarkReactorCore", new Color(0.08f, 1f, 0.55f), 2.8f);
            Material reactorBlueMaterial = CreateEmissionMaterial("M_LandmarkBlueGlow", new Color(0.08f, 0.45f, 1f), 2.2f);
            Material orangeGlowMaterial = CreateEmissionMaterial("M_CityOrangeGlow", new Color(1f, 0.45f, 0.12f), 1.8f);
            Material darkMetalMaterial = CreateMaterial("M_CityDarkMetal", new Color(0.055f, 0.065f, 0.08f));
            Material boundaryMaterial = CreateMaterial("M_MapBoundaryRail", new Color(0.08f, 0.16f, 0.2f));
            Material crateMaterial = CreateMaterial("M_EnergyCrateBody", new Color(0.12f, 0.42f, 0.35f));
            Material carMaterial = CreateMaterial("M_ParkedCarBlue", new Color(0.1f, 0.22f, 0.48f));
            Material[] buildingMaterials =
            {
                buildingMaterial,
                CreateMaterial("M_CityBuildingBrick", new Color(0.44f, 0.14f, 0.12f)),
                CreateMaterial("M_CityBuildingBlueGlass", new Color(0.08f, 0.2f, 0.34f)),
                CreateMaterial("M_CityBuildingConcrete", new Color(0.46f, 0.48f, 0.48f)),
                CreateMaterial("M_CityBuildingPurple", new Color(0.22f, 0.13f, 0.34f)),
                CreateMaterial("M_CityBuildingTeal", new Color(0.08f, 0.28f, 0.28f))
            };
            Material[] windowMaterials =
            {
                CreateMaterial("M_CityWindowCyan", new Color(0.05f, 0.95f, 0.75f)),
                CreateMaterial("M_CityWindowWarm", new Color(1f, 0.78f, 0.32f)),
                CreateMaterial("M_CityWindowBlue", new Color(0.25f, 0.75f, 1f))
            };
            Material[] signMaterials =
            {
                CreateMaterial("M_CitySignGreen", new Color(0.1f, 1f, 0.42f)),
                CreateMaterial("M_CitySignPink", new Color(1f, 0.16f, 0.58f)),
                CreateMaterial("M_CitySignOrange", new Color(1f, 0.45f, 0.12f))
            };

            CreateCityStreetArena(cityRoot.transform, streetMaterial, sidewalkMaterial, curbMaterial, laneMaterial, crosswalkMaterial);
            CreatePlayableCityBuildings(cityRoot.transform, buildingMaterials, glassMaterial, windowMaterials, signMaterials);
            CreateCityLandmark(cityRoot.transform, darkMetalMaterial, reactorCoreMaterial, reactorBlueMaterial);
            CreateCityProps(cityRoot.transform, darkMetalMaterial, crateMaterial, carMaterial, reactorCoreMaterial, reactorBlueMaterial, orangeGlowMaterial);
            CreateVerticalGameplay(cityRoot.transform, streetMaterial, sidewalkMaterial, curbMaterial, pathMarkerMaterial);
            CreateHeroBase(cityRoot.transform, darkMetalMaterial, crateMaterial, reactorCoreMaterial, reactorBlueMaterial, orangeGlowMaterial);
            CreateEnemySpawnIndicators(cityRoot.transform, reactorCoreMaterial, reactorBlueMaterial, orangeGlowMaterial);
            CreateMapEdgeBarriers(cityRoot.transform, boundaryMaterial, pathMarkerMaterial);

            GameObject cityAsset = AssetDatabase.LoadAssetAtPath<GameObject>(CityFbxPath);
            if (cityAsset != null)
            {
                GameObject cityInstance = (GameObject)PrefabUtility.InstantiatePrefab(cityAsset);
                cityInstance.name = "City FBX Street Dressing (Disabled - source mesh is messy)";
                cityInstance.transform.SetParent(cityRoot.transform);
                cityInstance.transform.localRotation = Quaternion.Euler(0f, 180f, 0f);
                DisableColliders(cityInstance);
                AssignFallbackMaterials(cityInstance, fbxMaterial);
                FitCityModelToStage(cityInstance);
                cityInstance.SetActive(false);
                Debug.LogWarning("City FBX is imported but disabled because the source mesh is untextured/messy in the playable space. The generated stylized City_Stage is the active combat stage.");
            }
            else
            {
                Debug.LogWarning($"City FBX not found at {CityFbxPath}. The generated City_Stage remains playable without it.");
            }

            CreateCityLights(cityRoot.transform);
            CreateFutureCitySpawnPoints(cityRoot.transform);
            CreateNightPostProcessing(cityRoot.transform);
            ApplyCityTextureMaterials(cityRoot.transform, CreateCityTextureMaterials());

            RenderSettings.fog = true;
            RenderSettings.ambientLight = new Color(0.08f, 0.1f, 0.14f);
            RenderSettings.fogColor = new Color(0.055f, 0.08f, 0.12f);
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.026f;
        }

        private static void CreateCityStreetArena(
            Transform parent,
            Material streetMaterial,
            Material sidewalkMaterial,
            Material curbMaterial,
            Material laneMaterial,
            Material crosswalkMaterial)
        {
            GameObject avenue = CreateCube(
                "Playable Main Avenue",
                new Vector3(0f, -0.055f, 2.8f),
                new Vector3(12f, 0.1f, 15.5f),
                streetMaterial);
            avenue.transform.SetParent(parent);

            GameObject crossStreet = CreateCube(
                "Playable Cross Street",
                new Vector3(0f, -0.052f, 4.8f),
                new Vector3(21f, 0.09f, 5.8f),
                streetMaterial);
            crossStreet.transform.SetParent(parent);
            CreateCubeChild(parent, "Left Alley Shortcut Floor", new Vector3(-8.25f, -0.05f, 2.9f), new Vector3(2.1f, 0.08f, 13.8f), streetMaterial);
            CreateCubeChild(parent, "Right Alley Shortcut Floor", new Vector3(8.25f, -0.05f, 2.9f), new Vector3(2.1f, 0.08f, 13.8f), streetMaterial);
            CreateCubeChild(parent, "Rear Service Street", new Vector3(0f, -0.054f, 13.45f), new Vector3(18.5f, 0.09f, 3.2f), streetMaterial);

            CreateCubeChild(parent, "Left Sidewalk", new Vector3(-7.05f, 0f, 2.8f), new Vector3(1.55f, 0.16f, 15.5f), sidewalkMaterial);
            CreateCubeChild(parent, "Right Sidewalk", new Vector3(7.05f, 0f, 2.8f), new Vector3(1.55f, 0.16f, 15.5f), sidewalkMaterial);
            CreateCubeChild(parent, "Back Sidewalk", new Vector3(0f, 0f, 10.75f), new Vector3(20f, 0.16f, 1.55f), sidewalkMaterial);
            CreateCubeChild(parent, "Front Sidewalk", new Vector3(0f, 0f, -5.15f), new Vector3(20f, 0.16f, 1.55f), sidewalkMaterial);
            CreateCubeChild(parent, "Left Alley Sidewalk", new Vector3(-9.65f, 0f, 2.9f), new Vector3(0.7f, 0.14f, 13.8f), sidewalkMaterial);
            CreateCubeChild(parent, "Right Alley Sidewalk", new Vector3(9.65f, 0f, 2.9f), new Vector3(0.7f, 0.14f, 13.8f), sidewalkMaterial);
            CreateCubeChild(parent, "Left Curb", new Vector3(-6.15f, 0.07f, 2.8f), new Vector3(0.2f, 0.18f, 15.5f), curbMaterial);
            CreateCubeChild(parent, "Right Curb", new Vector3(6.15f, 0.07f, 2.8f), new Vector3(0.2f, 0.18f, 15.5f), curbMaterial);
            CreateCubeChild(parent, "Back Curb", new Vector3(0f, 0.07f, 9.85f), new Vector3(19.5f, 0.18f, 0.2f), curbMaterial);
            CreateCubeChild(parent, "Front Curb", new Vector3(0f, 0.07f, -4.25f), new Vector3(19.5f, 0.18f, 0.2f), curbMaterial);

            for (int i = 0; i < 9; i++)
            {
                CreateCubeChild(parent, $"Avenue Lane Stripe {i + 1}", new Vector3(0f, 0.012f, -3.5f + i * 1.65f), new Vector3(0.14f, 0.02f, 0.9f), laneMaterial);
            }

            for (int i = 0; i < 8; i++)
            {
                CreateCubeChild(parent, $"Crosswalk Stripe {i + 1}", new Vector3(-3.5f + i, 0.018f, 0.15f), new Vector3(0.5f, 0.025f, 1.35f), crosswalkMaterial);
                CreateCubeChild(parent, $"Far Crosswalk Stripe {i + 1}", new Vector3(-3.5f + i, 0.018f, 7.25f), new Vector3(0.5f, 0.025f, 1.35f), crosswalkMaterial);
            }
        }

        private static void CreatePlayableCityBuildings(
            Transform parent,
            Material[] buildingMaterials,
            Material glassMaterial,
            Material[] windowMaterials,
            Material[] signMaterials)
        {
            Vector3[] positions =
            {
                new Vector3(-10.6f, 0f, -2.9f),
                new Vector3(-11.0f, 0f, 2.6f),
                new Vector3(-10.5f, 0f, 8.1f),
                new Vector3(10.6f, 0f, -2.8f),
                new Vector3(11.0f, 0f, 3.1f),
                new Vector3(10.5f, 0f, 8.4f),
                new Vector3(-5.6f, 0f, 15.2f),
                new Vector3(0f, 0f, 16.1f),
                new Vector3(5.6f, 0f, 15.2f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                float height = 6.2f + (i % 4) * 1.9f;
                Vector3 size = new Vector3(3f + (i % 2) * 0.65f, height, 2.7f + (i % 3) * 0.45f);
                Material bodyMaterial = buildingMaterials[i % buildingMaterials.Length];
                CreateBuilding(parent, $"City Building {i + 1}", positions[i], size, bodyMaterial, glassMaterial, windowMaterials, signMaterials, i);
            }

            GameObject skyline = new GameObject("City Skyline Background");
            skyline.transform.SetParent(parent);
            Vector3[] skylinePositions =
            {
                new Vector3(-15.5f, 0f, 12f),
                new Vector3(-12.5f, 0f, 18.3f),
                new Vector3(-4.4f, 0f, 20.4f),
                new Vector3(4.6f, 0f, 20.8f),
                new Vector3(12.8f, 0f, 18f),
                new Vector3(15.8f, 0f, 12.2f),
                new Vector3(-14.5f, 0f, -5.8f),
                new Vector3(14.5f, 0f, -5.8f)
            };

            for (int i = 0; i < skylinePositions.Length; i++)
            {
                float height = 4.5f + (i % 5) * 2.4f;
                Vector3 size = i % 3 == 0
                    ? new Vector3(2.2f, height + 4.5f, 2.2f)
                    : new Vector3(3.2f + (i % 2) * 0.8f, height, 2.8f + (i % 3) * 0.35f);
                CreateBuilding(skyline.transform, $"Skyline Building {i + 1}", skylinePositions[i], size, buildingMaterials[(i + 2) % buildingMaterials.Length], glassMaterial, windowMaterials, signMaterials, i + 20);
            }

            DisableColliders(skyline);

            CreateStreetProp(parent, "Street Kiosk", new Vector3(-6.35f, 0.45f, 5.4f), new Vector3(0.65f, 0.9f, 0.55f), signMaterials[0]);
            CreateStreetProp(parent, "Bus Stop Shelter", new Vector3(6.35f, 0.5f, 1.1f), new Vector3(0.8f, 1f, 0.45f), glassMaterial);
            CreateStreetProp(parent, "Signal Console", new Vector3(4.25f, 0.45f, -3.15f), new Vector3(0.45f, 0.9f, 0.35f), signMaterials[1]);
            CreateStreetProp(parent, "Neon Food Stand", new Vector3(-4.65f, 0.55f, -3.25f), new Vector3(0.9f, 1.1f, 0.55f), signMaterials[2]);
        }

        private static void CreateBuilding(
            Transform parent,
            string name,
            Vector3 basePosition,
            Vector3 size,
            Material buildingMaterial,
            Material glassMaterial,
            Material[] windowMaterials,
            Material[] signMaterials,
            int seed)
        {
            Vector3 center = basePosition + Vector3.up * (size.y * 0.5f - 0.05f);
            GameObject body = CreateCubeChild(parent, name, center, size, buildingMaterial);

            bool sideBuilding = Mathf.Abs(center.x) > 6f && center.z < 10f;
            float facadeX = center.x < 0f ? center.x + size.x * 0.52f : center.x - size.x * 0.52f;
            float facadeZ = center.z > 10f ? center.z - size.z * 0.52f : center.z - size.z * 0.52f;
            for (int floor = 0; floor < Mathf.FloorToInt(size.y); floor++)
            {
                for (int column = 0; column < 3; column++)
                {
                    if ((floor + column + seed) % 3 == 0)
                    {
                        continue;
                    }

                    Material windowMaterial = windowMaterials[(floor + column + seed) % windowMaterials.Length];
                    float x = center.x - 0.55f + column * 0.55f;
                    float y = 0.75f + floor * 0.72f;
                    if (sideBuilding)
                    {
                        float z = center.z - 0.55f + column * 0.55f;
                        CreateCubeChild(parent, $"{name} Window {floor + 1}-{column + 1}", new Vector3(facadeX, y, z), new Vector3(0.035f, 0.18f, 0.22f), windowMaterial);
                    }
                    else
                    {
                        CreateCubeChild(parent, $"{name} Window {floor + 1}-{column + 1}", new Vector3(x, y, facadeZ), new Vector3(0.22f, 0.18f, 0.035f), windowMaterial);
                    }
                }
            }

            CreateCubeChild(parent, $"{name} Roof Cap", center + Vector3.up * (size.y * 0.5f + 0.08f), new Vector3(size.x * 1.08f, 0.16f, size.z * 1.08f), glassMaterial);
            Material signMaterial = signMaterials[seed % signMaterials.Length];
            Material storefrontMaterial = signMaterials[(seed + 1) % signMaterials.Length];
            Vector3 storefrontPosition = sideBuilding
                ? new Vector3(facadeX, 0.75f, center.z)
                : new Vector3(center.x, 0.75f, facadeZ);
            Vector3 storefrontScale = sideBuilding
                ? new Vector3(0.04f, 0.8f, size.z * 0.62f)
                : new Vector3(size.x * 0.62f, 0.8f, 0.04f);
            CreateCubeChild(parent, $"{name} Storefront Glow", storefrontPosition, storefrontScale, storefrontMaterial);

            if (seed % 2 == 0)
            {
                Vector3 signPosition = sideBuilding
                    ? new Vector3(facadeX, Mathf.Max(1.8f, size.y * 0.42f), center.z)
                    : new Vector3(center.x, Mathf.Max(1.8f, size.y * 0.42f), facadeZ);
                Vector3 signScale = sideBuilding
                    ? new Vector3(0.045f, 0.24f, size.z * 0.7f)
                    : new Vector3(size.x * 0.7f, 0.24f, 0.045f);
                CreateCubeChild(parent, $"{name} Neon Sign", signPosition, signScale, signMaterial);
            }
            CreateCubeChild(parent, $"{name} Antenna Mast", center + new Vector3(0.35f, size.y * 0.5f + 0.45f, 0.2f), new Vector3(0.05f, 0.7f, 0.05f), signMaterial);
            CreateCubeChild(parent, $"{name} Rooftop Vent A", center + new Vector3(-0.45f, size.y * 0.5f + 0.2f, -0.15f), new Vector3(0.42f, 0.22f, 0.32f), glassMaterial);
            CreateCubeChild(parent, $"{name} Rooftop Vent B", center + new Vector3(0.18f, size.y * 0.5f + 0.18f, -0.45f), new Vector3(0.3f, 0.18f, 0.46f), glassMaterial);
            if (seed % 3 == 1)
            {
                CreatePrimitiveChild(parent, $"{name} Water Tank", PrimitiveType.Cylinder, center + new Vector3(-0.3f, size.y * 0.5f + 0.5f, 0.4f), new Vector3(0.42f, 0.48f, 0.42f), glassMaterial);
                CreateCubeChild(parent, $"{name} Water Tank Stand", center + new Vector3(-0.3f, size.y * 0.5f + 0.18f, 0.4f), new Vector3(0.55f, 0.08f, 0.55f), signMaterial);
            }
            if (seed % 4 == 2)
            {
                CreateCubeChild(parent, $"{name} Rooftop Billboard", center + new Vector3(0f, size.y * 0.5f + 0.82f, -size.z * 0.28f), new Vector3(size.x * 0.7f, 0.48f, 0.05f), signMaterial);
            }

            body.tag = "Untagged";
        }

        private static void CreateStreetProp(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject prop = CreateCubeChild(parent, name, position, scale, material);
            DisableColliders(prop);
        }

        private static GameObject CreateCubeChild(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject child = CreateCube(name, position, scale, material);
            child.transform.SetParent(parent);
            return child;
        }

        private static GameObject CreateInvisibleColliderCube(Transform parent, string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject child = CreateCubeChild(parent, name, position, scale, material);
            Renderer renderer = child.GetComponent<Renderer>();
            if (renderer != null)
            {
                renderer.enabled = false;
            }

            Collider collider = child.GetComponent<Collider>();
            if (collider != null)
            {
                collider.enabled = true;
                collider.isTrigger = false;
            }

            return child;
        }

        private static GameObject CreatePrimitiveChild(
            Transform parent,
            string name,
            PrimitiveType primitiveType,
            Vector3 position,
            Vector3 scale,
            Material material)
        {
            GameObject child = GameObject.CreatePrimitive(primitiveType);
            child.name = name;
            child.transform.SetParent(parent);
            child.transform.position = position;
            child.transform.localScale = scale;
            child.GetComponent<Renderer>().sharedMaterial = material;
            return child;
        }

        private static void CreateCityLandmark(Transform parent, Material metalMaterial, Material greenGlowMaterial, Material blueGlowMaterial)
        {
            GameObject landmark = new GameObject("City_Landmark");
            landmark.transform.SetParent(parent);
            landmark.transform.position = Vector3.zero;

            CreatePrimitiveChild(landmark.transform, "Alien-Tech Reactor Tower Core", PrimitiveType.Cylinder, new Vector3(0f, 7f, 21.5f), new Vector3(0.95f, 7f, 0.95f), metalMaterial);
            CreatePrimitiveChild(landmark.transform, "Glowing Reactor Spine", PrimitiveType.Cylinder, new Vector3(0f, 7.3f, 21.5f), new Vector3(0.34f, 7.2f, 0.34f), greenGlowMaterial);
            CreatePrimitiveChild(landmark.transform, "Reactor Crown Beacon", PrimitiveType.Sphere, new Vector3(0f, 14.7f, 21.5f), new Vector3(1.25f, 1.25f, 1.25f), blueGlowMaterial);

            for (int i = 0; i < 4; i++)
            {
                float y = 3.2f + i * 2.7f;
                GameObject ring = CreatePrimitiveChild(landmark.transform, $"Reactor Glow Ring {i + 1}", PrimitiveType.Cylinder, new Vector3(0f, y, 21.5f), new Vector3(2.5f - i * 0.22f, 0.04f, 2.5f - i * 0.22f), i % 2 == 0 ? greenGlowMaterial : blueGlowMaterial);
                ring.transform.rotation = Quaternion.Euler(0f, i * 22.5f, 0f);
            }

            for (int i = 0; i < 6; i++)
            {
                float angle = i * Mathf.PI * 2f / 6f;
                Vector3 offset = new Vector3(Mathf.Cos(angle) * 1.65f, 0f, Mathf.Sin(angle) * 1.65f);
                CreateCubeChild(landmark.transform, $"Reactor Support Fin {i + 1}", new Vector3(0f, 5.7f, 21.5f) + offset, new Vector3(0.18f, 7.8f, 0.42f), metalMaterial);
            }

            CreatePointLight(landmark.transform, "Landmark Green Core Light", new Vector3(0f, 8f, 21.5f), new Color(0.08f, 1f, 0.45f), 2.4f, 11f);
            CreatePointLight(landmark.transform, "Landmark Blue Crown Light", new Vector3(0f, 14f, 21.5f), new Color(0.15f, 0.55f, 1f), 2.1f, 13f);
            DisableColliders(landmark);
        }

        private static void CreateCityProps(
            Transform parent,
            Material metalMaterial,
            Material crateMaterial,
            Material carMaterial,
            Material greenGlowMaterial,
            Material blueGlowMaterial,
            Material orangeGlowMaterial)
        {
            GameObject props = new GameObject("City_Props");
            props.transform.SetParent(parent);

            CreateParkedCar(props.transform, "Parked Car Left", new Vector3(-5.05f, 0.28f, -1.35f), carMaterial, blueGlowMaterial);
            CreateParkedCar(props.transform, "Parked Car Right", new Vector3(5.05f, 0.28f, 6.1f), carMaterial, orangeGlowMaterial);
            CreateEnergyCrate(props.transform, "Energy Crate A", new Vector3(-5.45f, 0.38f, 1.8f), crateMaterial, greenGlowMaterial);
            CreateEnergyCrate(props.transform, "Energy Crate B", new Vector3(5.35f, 0.38f, -2.1f), crateMaterial, blueGlowMaterial);
            CreateBarricade(props.transform, "Barricade Left Alley", new Vector3(-8.1f, 0.38f, -3.15f), metalMaterial, orangeGlowMaterial);
            CreateBarricade(props.transform, "Barricade Right Alley", new Vector3(8.1f, 0.38f, -3.15f), metalMaterial, orangeGlowMaterial);
            CreateTechConsole(props.transform, "Tech Console Street", new Vector3(4.8f, 0.62f, -3.6f), metalMaterial, greenGlowMaterial);
            CreateSpawnPod(props.transform, "Enemy Spawn Pod Preview", new Vector3(-4.2f, 0.45f, 8.2f), metalMaterial, blueGlowMaterial);
        }

        private static void CreateParkedCar(Transform parent, string name, Vector3 position, Material bodyMaterial, Material glowMaterial)
        {
            GameObject car = new GameObject(name);
            car.transform.SetParent(parent);
            CreateCubeChild(car.transform, "Body", position, new Vector3(1.45f, 0.35f, 0.72f), bodyMaterial);
            CreateCubeChild(car.transform, "Cabin", position + new Vector3(0.08f, 0.3f, 0f), new Vector3(0.78f, 0.32f, 0.58f), bodyMaterial);
            CreateCubeChild(car.transform, "Headlights", position + new Vector3(0f, 0.02f, -0.38f), new Vector3(1.05f, 0.08f, 0.04f), glowMaterial);
            CreatePrimitiveChild(car.transform, "Wheel FL", PrimitiveType.Cylinder, position + new Vector3(-0.48f, -0.22f, -0.34f), new Vector3(0.18f, 0.08f, 0.18f), bodyMaterial).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            CreatePrimitiveChild(car.transform, "Wheel FR", PrimitiveType.Cylinder, position + new Vector3(0.48f, -0.22f, -0.34f), new Vector3(0.18f, 0.08f, 0.18f), bodyMaterial).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            CreatePrimitiveChild(car.transform, "Wheel BL", PrimitiveType.Cylinder, position + new Vector3(-0.48f, -0.22f, 0.34f), new Vector3(0.18f, 0.08f, 0.18f), bodyMaterial).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            CreatePrimitiveChild(car.transform, "Wheel BR", PrimitiveType.Cylinder, position + new Vector3(0.48f, -0.22f, 0.34f), new Vector3(0.18f, 0.08f, 0.18f), bodyMaterial).transform.rotation = Quaternion.Euler(90f, 0f, 0f);
        }

        private static void CreateEnergyCrate(Transform parent, string name, Vector3 position, Material bodyMaterial, Material glowMaterial)
        {
            GameObject crate = new GameObject(name);
            crate.transform.SetParent(parent);
            CreateCubeChild(crate.transform, "Crate Body", position, new Vector3(0.72f, 0.72f, 0.72f), bodyMaterial);
            CreateCubeChild(crate.transform, "Energy Strip", position + new Vector3(0f, 0.01f, -0.37f), new Vector3(0.5f, 0.12f, 0.04f), glowMaterial);
            CreateCubeChild(crate.transform, "Top Glow", position + new Vector3(0f, 0.38f, 0f), new Vector3(0.5f, 0.04f, 0.5f), glowMaterial);
        }

        private static void CreateBarricade(Transform parent, string name, Vector3 position, Material bodyMaterial, Material glowMaterial)
        {
            GameObject barricade = new GameObject(name);
            barricade.transform.SetParent(parent);
            CreateCubeChild(barricade.transform, "Rail A", position + new Vector3(0f, 0.16f, 0f), new Vector3(1.8f, 0.16f, 0.16f), bodyMaterial);
            CreateCubeChild(barricade.transform, "Rail B", position + new Vector3(0f, 0.48f, 0f), new Vector3(1.8f, 0.16f, 0.16f), glowMaterial);
            CreateCubeChild(barricade.transform, "Post L", position + new Vector3(-0.82f, 0.28f, 0f), new Vector3(0.12f, 0.72f, 0.12f), bodyMaterial);
            CreateCubeChild(barricade.transform, "Post R", position + new Vector3(0.82f, 0.28f, 0f), new Vector3(0.12f, 0.72f, 0.12f), bodyMaterial);
        }

        private static void CreateTechConsole(Transform parent, string name, Vector3 position, Material bodyMaterial, Material glowMaterial)
        {
            GameObject console = new GameObject(name);
            console.transform.SetParent(parent);
            CreateCubeChild(console.transform, "Console Base", position, new Vector3(0.65f, 0.75f, 0.38f), bodyMaterial);
            CreateCubeChild(console.transform, "Console Screen", position + new Vector3(0f, 0.26f, -0.22f), new Vector3(0.48f, 0.28f, 0.04f), glowMaterial);
        }

        private static void CreateSpawnPod(Transform parent, string name, Vector3 position, Material bodyMaterial, Material glowMaterial)
        {
            GameObject pod = new GameObject(name);
            pod.transform.SetParent(parent);
            CreatePrimitiveChild(pod.transform, "Pod Base", PrimitiveType.Cylinder, position, new Vector3(0.68f, 0.16f, 0.68f), bodyMaterial);
            CreatePrimitiveChild(pod.transform, "Pod Core", PrimitiveType.Sphere, position + new Vector3(0f, 0.45f, 0f), new Vector3(0.62f, 0.62f, 0.62f), glowMaterial);
            CreateCubeChild(pod.transform, "Pod Side Fin A", position + new Vector3(0.5f, 0.28f, 0f), new Vector3(0.1f, 0.5f, 0.18f), bodyMaterial);
            CreateCubeChild(pod.transform, "Pod Side Fin B", position + new Vector3(-0.5f, 0.28f, 0f), new Vector3(0.1f, 0.5f, 0.18f), bodyMaterial);
        }

        private static void CreateVerticalGameplay(Transform parent, Material platformMaterial, Material sidewalkMaterial, Material railMaterial, Material markerMaterial)
        {
            GameObject vertical = new GameObject("Vertical_Gameplay");
            vertical.transform.SetParent(parent);

            CreateCubeChild(vertical.transform, "Left Rooftop Platform", new Vector3(-8.15f, 1.25f, 3.6f), new Vector3(3.2f, 0.28f, 3.4f), platformMaterial);
            GameObject leftRamp = CreateCubeChild(vertical.transform, "Left Rooftop Ramp", new Vector3(-6.55f, 0.62f, 3.6f), new Vector3(3.35f, 0.22f, 1.55f), sidewalkMaterial);
            leftRamp.transform.rotation = Quaternion.Euler(0f, 0f, -22f);

            CreateCubeChild(vertical.transform, "Right Rooftop Platform", new Vector3(8.15f, 1.25f, 4.4f), new Vector3(3.2f, 0.28f, 3.4f), platformMaterial);
            GameObject rightRamp = CreateCubeChild(vertical.transform, "Right Rooftop Ramp", new Vector3(6.55f, 0.62f, 4.4f), new Vector3(3.35f, 0.22f, 1.55f), sidewalkMaterial);
            rightRamp.transform.rotation = Quaternion.Euler(0f, 0f, 22f);

            CreateCubeChild(vertical.transform, "Rear Bridge Lookout", new Vector3(0f, 1.8f, 11.7f), new Vector3(8.4f, 0.28f, 1.35f), platformMaterial);
            GameObject rearRamp = CreateCubeChild(vertical.transform, "Rear Bridge Ramp", new Vector3(0f, 0.9f, 9.65f), new Vector3(2.4f, 0.22f, 4.4f), sidewalkMaterial);
            rearRamp.transform.rotation = Quaternion.Euler(-22f, 0f, 0f);

            CreateCubeChild(vertical.transform, "Left Bridge Rail", new Vector3(-4f, 2.15f, 11.7f), new Vector3(0.12f, 0.55f, 1.35f), railMaterial);
            CreateCubeChild(vertical.transform, "Right Bridge Rail", new Vector3(4f, 2.15f, 11.7f), new Vector3(0.12f, 0.55f, 1.35f), railMaterial);
            CreateCubeChild(vertical.transform, "Left Rooftop Path Glow", new Vector3(-6.35f, 1.42f, 3.6f), new Vector3(0.08f, 0.04f, 1.2f), markerMaterial);
            CreateCubeChild(vertical.transform, "Right Rooftop Path Glow", new Vector3(6.35f, 1.42f, 4.4f), new Vector3(0.08f, 0.04f, 1.2f), markerMaterial);
            CreateCubeChild(vertical.transform, "Bridge Path Glow", new Vector3(0f, 1.98f, 11.7f), new Vector3(3.4f, 0.04f, 0.08f), markerMaterial);
        }

        private static void CreateHeroBase(
            Transform parent,
            Material metalMaterial,
            Material crateMaterial,
            Material greenGlowMaterial,
            Material blueGlowMaterial,
            Material orangeGlowMaterial)
        {
            GameObject heroBase = new GameObject("Hero_Base");
            heroBase.transform.SetParent(parent);

            CreateCubeChild(heroBase.transform, "Hero Base Alley Floor", new Vector3(0f, 0.02f, -5.55f), new Vector3(5.8f, 0.08f, 1.65f), metalMaterial);
            CreateTechConsole(heroBase.transform, "Hero Base Computer Console", new Vector3(-1.9f, 0.62f, -5.55f), metalMaterial, greenGlowMaterial);
            CreateCubeChild(heroBase.transform, "Glowing Device Table", new Vector3(0f, 0.45f, -5.55f), new Vector3(1.15f, 0.32f, 0.7f), metalMaterial);
            CreatePrimitiveChild(heroBase.transform, "Transformation Energy Core", PrimitiveType.Sphere, new Vector3(0f, 0.92f, -5.55f), new Vector3(0.42f, 0.42f, 0.42f), blueGlowMaterial);
            CreateEnergyCrate(heroBase.transform, "Hero Base Energy Crate", new Vector3(1.8f, 0.38f, -5.55f), crateMaterial, greenGlowMaterial);
            CreateCubeChild(heroBase.transform, "Hero Base Orange Light", new Vector3(2.65f, 1.25f, -5.55f), new Vector3(0.18f, 0.18f, 0.18f), orangeGlowMaterial);
            CreatePointLight(heroBase.transform, "Hero Base Work Light", new Vector3(0f, 1.75f, -5.55f), new Color(0.12f, 0.9f, 1f), 1.4f, 4f);

            GameObject sign = new GameObject("Mission Start Hologram Sign");
            sign.transform.SetParent(heroBase.transform);
            sign.transform.position = new Vector3(0f, 1.65f, -6.25f);
            sign.transform.rotation = Quaternion.Euler(0f, 0f, 0f);
            TextMesh text = sign.AddComponent<TextMesh>();
            text.anchor = TextAnchor.MiddleCenter;
            text.alignment = TextAlignment.Center;
            text.characterSize = 0.26f;
            text.fontStyle = FontStyle.Bold;
            text.color = new Color(0.1f, 1f, 0.55f, 0.95f);
            text.text = "TRAINING ZONE\nMISSION START";
        }

        private static void CreateEnemySpawnIndicators(Transform parent, Material greenGlowMaterial, Material blueGlowMaterial, Material orangeGlowMaterial)
        {
            GameObject indicators = new GameObject("Enemy_Spawn_Indicators");
            indicators.transform.SetParent(parent);
            Vector3[] positions =
            {
                new Vector3(-1.6f, 0.04f, 4.2f),
                new Vector3(0f, 0.04f, 4.5f),
                new Vector3(1.6f, 0.04f, 4.2f),
                new Vector3(-2.25f, 0.04f, 5.7f),
                new Vector3(0f, 0.04f, 6.15f),
                new Vector3(2.25f, 0.04f, 5.7f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                Material material = i % 3 == 0 ? greenGlowMaterial : i % 3 == 1 ? blueGlowMaterial : orangeGlowMaterial;
                CreatePrimitiveChild(indicators.transform, $"Enemy Spawn Indicator {i + 1}", PrimitiveType.Cylinder, positions[i], new Vector3(0.55f, 0.025f, 0.55f), material);
                CreatePointLight(indicators.transform, $"Enemy Spawn Glow {i + 1}", positions[i] + Vector3.up * 0.55f, material.color, 0.35f, 2.2f);
            }

            DisableColliders(indicators);
        }

        private static void CreateMapEdgeBarriers(Transform parent, Material barrierMaterial, Material markerMaterial)
        {
            GameObject barriers = new GameObject("Map_Edge_Barriers");
            barriers.transform.SetParent(parent);

            CreateInvisibleColliderCube(barriers.transform, "North Invisible Wall", new Vector3(0f, 2f, 17.1f), new Vector3(30f, 4f, 0.6f), barrierMaterial);
            CreateInvisibleColliderCube(barriers.transform, "South Invisible Wall", new Vector3(0f, 2f, -7.2f), new Vector3(30f, 4f, 0.6f), barrierMaterial);
            CreateInvisibleColliderCube(barriers.transform, "West Invisible Wall", new Vector3(-12.65f, 2f, 5f), new Vector3(0.6f, 4f, 29f), barrierMaterial);
            CreateInvisibleColliderCube(barriers.transform, "East Invisible Wall", new Vector3(12.65f, 2f, 5f), new Vector3(0.6f, 4f, 29f), barrierMaterial);
            CreateInvisibleColliderCube(barriers.transform, "Invisible Safety Floor", new Vector3(0f, -0.45f, 5f), new Vector3(30f, 0.25f, 30f), barrierMaterial);
        }

        private static void ApplyCityTextureMaterials(Transform cityRoot, CityTextureMaterials materials)
        {
            Renderer[] renderers = cityRoot.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                Renderer renderer = renderers[i];
                if (renderer == null)
                {
                    continue;
                }

                Material material = GetCityMaterialForObject(renderer.gameObject.name, renderer.transform.parent != null ? renderer.transform.parent.name : string.Empty, materials);
                if (material != null)
                {
                    renderer.sharedMaterial = material;
                }
            }
        }

        private static Material GetCityMaterialForObject(string objectName, string parentName, CityTextureMaterials materials)
        {
            string key = $"{objectName} {parentName}".ToLowerInvariant();
            if (key.Contains("invisible"))
            {
                return null;
            }

            if (key.Contains("window"))
            {
                return key.Contains("dark") ? materials.WindowDark : materials.WindowLit;
            }

            if (key.Contains("storefront"))
            {
                return materials.Storefront;
            }

            if (key.Contains("neon") || key.Contains("hologram") || key.Contains("glow") || key.Contains("reactor") || key.Contains("energy strip") || key.Contains("top glow"))
            {
                if (key.Contains("pink"))
                {
                    return materials.NeonPink;
                }

                if (key.Contains("blue") || key.Contains("crown") || key.Contains("beacon"))
                {
                    return materials.NeonBlue;
                }

                return materials.NeonGreen;
            }

            if (key.Contains("lane stripe") || key.Contains("lanepaint") || key.Contains("lane"))
            {
                return materials.LanePaint;
            }

            if (key.Contains("crosswalk"))
            {
                return materials.CrosswalkPaint;
            }

            if (key.Contains("sidewalk") || key.Contains("curb") || key.Contains("concrete"))
            {
                return materials.Concrete;
            }

            if (key.Contains("lamp pole") || key.Contains("metal") || key.Contains("antenna") || key.Contains("vent") || key.Contains("water tank") || key.Contains("barricade") || key.Contains("console") || key.Contains("pod") || key.Contains("rail") || key.Contains("traffic light"))
            {
                return materials.Metal;
            }

            if (key.Contains("crate"))
            {
                return materials.NeonGreen;
            }

            if (key.Contains("sign") || key.Contains("billboard"))
            {
                return materials.NeonPink;
            }

            if (key.Contains("avenue") || key.Contains("street") || key.Contains("alley") || key.Contains("floor") || key.Contains("platform") || key.Contains("ramp") || key.Contains("lookout"))
            {
                return materials.Asphalt;
            }

            if (key.Contains("building") || key.Contains("wall"))
            {
                return materials.BuildingWall;
            }

            return null;
        }

        private static void CreateNightPostProcessing(Transform parent)
        {
            string path = $"{SettingsPath}/SignalBreakerNight.profile";
            VolumeProfile profile = AssetDatabase.LoadAssetAtPath<VolumeProfile>(path);
            if (profile == null)
            {
                profile = ScriptableObject.CreateInstance<VolumeProfile>();
                AssetDatabase.CreateAsset(profile, path);
            }

            if (!profile.TryGet(out Bloom bloom))
            {
                bloom = profile.Add<Bloom>(true);
            }
            bloom.intensity.Override(0.35f);
            bloom.threshold.Override(0.92f);

            if (!profile.TryGet(out ColorAdjustments colorAdjustments))
            {
                colorAdjustments = profile.Add<ColorAdjustments>(true);
            }
            colorAdjustments.postExposure.Override(-0.25f);
            colorAdjustments.saturation.Override(8f);
            colorAdjustments.colorFilter.Override(new Color(0.82f, 0.9f, 1f));

            if (!profile.TryGet(out Vignette vignette))
            {
                vignette = profile.Add<Vignette>(true);
            }
            vignette.intensity.Override(0.18f);
            vignette.smoothness.Override(0.52f);
            EditorUtility.SetDirty(profile);

            GameObject volumeObject = new GameObject("Night Superhero Post Processing");
            volumeObject.transform.SetParent(parent);
            Volume volume = volumeObject.AddComponent<Volume>();
            volume.isGlobal = true;
            volume.priority = 1f;
            volume.sharedProfile = profile;
        }

        private static Light CreatePointLight(Transform parent, string name, Vector3 position, Color color, float intensity, float range)
        {
            GameObject lightObject = new GameObject(name);
            lightObject.transform.SetParent(parent);
            lightObject.transform.position = position;
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Point;
            light.color = color;
            light.intensity = intensity;
            light.range = range;
            return light;
        }

        private static void FitCityModelToStage(GameObject cityInstance)
        {
            if (cityInstance == null || !TryGetRendererBounds(cityInstance, out Bounds bounds))
            {
                return;
            }

            float footprint = Mathf.Max(bounds.size.x, bounds.size.z);
            if (footprint <= 0.001f)
            {
                return;
            }

            const float desiredFootprint = 18f;
            float scale = Mathf.Clamp(desiredFootprint / footprint, 0.002f, 5f);
            cityInstance.transform.localScale *= scale;

            if (!TryGetRendererBounds(cityInstance, out bounds))
            {
                return;
            }

            Vector3 desiredCenter = new Vector3(0f, bounds.extents.y, 3.2f);
            Vector3 offset = desiredCenter - bounds.center;
            cityInstance.transform.position += offset;
        }

        private static bool HasUsableCityBounds(GameObject cityInstance)
        {
            if (!TryGetRendererBounds(cityInstance, out Bounds bounds))
            {
                return false;
            }

            return bounds.size.x > 2f && bounds.size.z > 2f && bounds.size.y > 0.5f;
        }

        private static bool TryGetRendererBounds(GameObject root, out Bounds bounds)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            bounds = default;
            bool hasBounds = false;

            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                if (!hasBounds)
                {
                    bounds = renderers[i].bounds;
                    hasBounds = true;
                }
                else
                {
                    bounds.Encapsulate(renderers[i].bounds);
                }
            }

            return hasBounds;
        }

        private static void DisableColliders(GameObject root)
        {
            Collider[] colliders = root.GetComponentsInChildren<Collider>(true);
            for (int i = 0; i < colliders.Length; i++)
            {
                colliders[i].enabled = false;
            }
        }

        private static void AssignFallbackMaterials(GameObject root, Material fallbackMaterial)
        {
            Renderer[] renderers = root.GetComponentsInChildren<Renderer>(true);
            for (int i = 0; i < renderers.Length; i++)
            {
                if (renderers[i] == null)
                {
                    continue;
                }

                Material[] materials = renderers[i].sharedMaterials;
                for (int m = 0; m < materials.Length; m++)
                {
                    if (materials[m] == null)
                    {
                        materials[m] = fallbackMaterial;
                    }
                }

                renderers[i].sharedMaterials = materials;
            }
        }

        private static void CreateFallbackCityBlocks(Transform parent, Material material)
        {
            for (int i = 0; i < 28; i++)
            {
                int row = i / 7;
                int column = i % 7;
                float x = -10.5f + column * 3.5f;
                float z = row < 2 ? 10.5f + row * 4.5f : -2.5f + (row - 2) * 5.5f;
                if (row >= 2)
                {
                    x = column < 3 ? -8.5f : 8.5f;
                    z = -1.5f + (column % 3) * 4.5f;
                }

                float height = 3.2f + ((i * 7) % 6) * 0.85f;
                GameObject block = CreateCube(
                    $"Fallback City Block {i + 1}",
                    new Vector3(x, height * 0.5f - 0.05f, z),
                    new Vector3(1.6f + (i % 3) * 0.25f, height, 1.5f + (i % 4) * 0.2f),
                    material);
                block.transform.SetParent(parent);
                DisableColliders(block);

                if (i % 2 == 0)
                {
                    Material windowMaterial = CreateMaterial($"M_CityWindowGlow_{i}", new Color(0.05f, 0.95f, 0.65f));
                    GameObject windowStrip = CreateCube(
                        $"Fallback City Window Glow {i + 1}",
                        new Vector3(x, Mathf.Max(1.2f, height * 0.72f), z - 0.76f),
                        new Vector3(1.25f, 0.08f, 0.03f),
                        windowMaterial);
                    windowStrip.transform.SetParent(parent);
                    DisableColliders(windowStrip);
                }
            }
        }

        private static void CreateCityLights(Transform parent)
        {
            Color teal = new Color(0.1f, 0.9f, 1f);
            Color green = new Color(0.35f, 1f, 0.35f);
            Color warm = new Color(1f, 0.72f, 0.35f);
            Material poleMaterial = CreateMaterial("M_CityLampPole", new Color(0.08f, 0.09f, 0.1f));
            Material lampMaterial = CreateMaterial("M_CityLampGlow", warm);
            Material trafficRed = CreateMaterial("M_CityTrafficRed", new Color(1f, 0.08f, 0.05f));
            Material trafficGreen = CreateMaterial("M_CityTrafficGreen", new Color(0.08f, 1f, 0.18f));
            Vector3[] positions =
            {
                new Vector3(-6.2f, 2.4f, 8.8f),
                new Vector3(6.2f, 2.4f, 8.8f),
                new Vector3(-8.4f, 3.2f, 14f),
                new Vector3(8.4f, 3.2f, 14f),
                new Vector3(-6.2f, 2.2f, -2.8f),
                new Vector3(6.2f, 2.2f, -2.8f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject lightObject = new GameObject($"City Glow Light {i + 1}");
                lightObject.transform.SetParent(parent);
                lightObject.transform.position = positions[i];
                Light light = lightObject.AddComponent<Light>();
                light.type = LightType.Point;
                light.color = i < 4 ? (i % 2 == 0 ? teal : green) : warm;
                light.intensity = i < 4 ? 0.85f : 1.05f;
                light.range = i < 4 ? 5.5f : 4.2f;
            }

            Vector3[] lampPositions =
            {
                new Vector3(-6.35f, 0f, -3.1f),
                new Vector3(6.35f, 0f, -3.1f),
                new Vector3(-6.35f, 0f, 3.5f),
                new Vector3(6.35f, 0f, 3.5f),
                new Vector3(-6.35f, 0f, 8.7f),
                new Vector3(6.35f, 0f, 8.7f)
            };

            for (int i = 0; i < lampPositions.Length; i++)
            {
                Vector3 basePosition = lampPositions[i];
                CreateStreetProp(parent, $"Street Lamp Pole {i + 1}", basePosition + new Vector3(0f, 1.05f, 0f), new Vector3(0.06f, 2.1f, 0.06f), poleMaterial);
                CreateStreetProp(parent, $"Street Lamp Glow {i + 1}", basePosition + new Vector3(0f, 2.2f, 0f), new Vector3(0.26f, 0.18f, 0.26f), lampMaterial);
            }

            CreateStreetProp(parent, "Traffic Light North Red", new Vector3(-5.35f, 1.45f, 0.1f), new Vector3(0.18f, 0.18f, 0.06f), trafficRed);
            CreateStreetProp(parent, "Traffic Light South Green", new Vector3(5.35f, 1.45f, 7.25f), new Vector3(0.18f, 0.18f, 0.06f), trafficGreen);
        }

        private static void CreateFutureCitySpawnPoints(Transform parent)
        {
            Vector3[] positions =
            {
                new Vector3(-5f, 0f, 9f),
                new Vector3(0f, 0f, 11f),
                new Vector3(5f, 0f, 9f),
                new Vector3(-7f, 0f, 15f),
                new Vector3(7f, 0f, 15f)
            };

            for (int i = 0; i < positions.Length; i++)
            {
                GameObject point = new GameObject($"Future City Mission Spawn {i + 1}");
                point.transform.SetParent(parent);
                point.transform.position = positions[i];
            }
        }

        private static FormData CreateForm(
            string formName,
            Color color,
            float maxHealth,
            float speedMultiplier,
            float energyDrain,
            GameObject bodyVisualPrefab,
            GameObject handVfxPrefab,
            GameObject abilityPrefab)
        {
            string path = $"{FormsPath}/{formName.Replace(" ", string.Empty)}.asset";
            FormData form = AssetDatabase.LoadAssetAtPath<FormData>(path);
            if (form == null)
            {
                form = ScriptableObject.CreateInstance<FormData>();
                AssetDatabase.CreateAsset(form, path);
            }

            form.FormName = formName;
            form.FormColor = color;
            form.MaxHealth = maxHealth;
            form.MoveSpeedMultiplier = speedMultiplier;
            form.EnergyDrainPerSecond = energyDrain;
            form.BodyVisualPrefab = bodyVisualPrefab;
            form.HandVfxPrefab = handVfxPrefab;
            form.AbilityPrefab = abilityPrefab;
            EditorUtility.SetDirty(form);
            return form;
        }

        private static GameObject CreateProjectilePrefab(
            string name,
            PrimitiveType primitiveType,
            Material material,
            Vector3 scale,
            string damageTag,
            float damageAmount,
            Action<ProjectileDamage> configure)
        {
            string path = $"{PrefabsPath}/{name}.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                ProjectileDamage existingDamage = existing.GetComponent<ProjectileDamage>();
                if (existingDamage != null)
                {
                    existingDamage.Damage = damageAmount;
                    existingDamage.DamageTag = damageTag;
                    configure?.Invoke(existingDamage);
                    EditorUtility.SetDirty(existingDamage);
                }

                return existing;
            }

            GameObject projectile = GameObject.CreatePrimitive(primitiveType);
            projectile.name = name;
            projectile.transform.localScale = scale;
            projectile.GetComponent<Renderer>().sharedMaterial = material;

            Rigidbody body = projectile.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            ProjectileDamage damage = projectile.AddComponent<ProjectileDamage>();
            damage.Damage = damageAmount;
            damage.DamageTag = damageTag;
            configure?.Invoke(damage);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(projectile, path);
            UnityEngine.Object.DestroyImmediate(projectile);
            return prefab;
        }

        private static GameObject CreateAbilityPrefab<TAbility>(
            string name,
            Action<TAbility> configure)
            where TAbility : AbilityBase
        {
            string path = $"{AbilityPrefabsPath}/{name}.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                TAbility existingAbility = existing.GetComponent<TAbility>();
                if (existingAbility != null)
                {
                    configure?.Invoke(existingAbility);
                    EditorUtility.SetDirty(existingAbility);
                }

                return existing;
            }

            GameObject abilityObject = new GameObject(name);
            TAbility ability = abilityObject.AddComponent<TAbility>();
            configure?.Invoke(ability);

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(abilityObject, path);
            UnityEngine.Object.DestroyImmediate(abilityObject);
            return prefab;
        }

        private static GameObject CreateAlienVisualPrefab(
            string name,
            Material material,
            PrimitiveType primitiveType,
            Vector3 scale)
        {
            string path = $"{PrefabsPath}/{name}.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject root = new GameObject(name);
            GameObject body = GameObject.CreatePrimitive(primitiveType);
            body.name = "Body";
            body.transform.SetParent(root.transform);
            body.transform.localPosition = Vector3.zero;
            body.transform.localScale = scale;
            body.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(body.GetComponent<Collider>());

            GameObject marker = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            marker.name = "Head Marker";
            marker.transform.SetParent(root.transform);
            marker.transform.localPosition = new Vector3(0f, Mathf.Max(0.25f, scale.y * 0.55f), 0f);
            marker.transform.localScale = Vector3.one * Mathf.Max(0.08f, scale.x * 0.35f);
            marker.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(marker.GetComponent<Collider>());

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(root, path);
            UnityEngine.Object.DestroyImmediate(root);
            return prefab;
        }

        private static GameObject CreateHandVfxPrefab()
        {
            string path = $"{PrefabsPath}/OmnitrixHandGlow.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            Material material = CreateMaterial("M_OmnitrixHandGlow", new Color(0.1f, 1f, 0.85f));
            GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.name = "OmnitrixHandGlow";
            glow.transform.localScale = Vector3.one * 0.12f;
            glow.GetComponent<Renderer>().sharedMaterial = material;
            UnityEngine.Object.DestroyImmediate(glow.GetComponent<Collider>());

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(glow, path);
            UnityEngine.Object.DestroyImmediate(glow);
            return prefab;
        }

        private static GameObject CreateEnemyProjectilePrefab()
        {
            string path = $"{EnemyPrefabsPath}/EnemySignalBolt.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            Material material = CreateMaterial("M_EnemyBolt", new Color(1f, 0.1f, 0.35f));
            GameObject bolt = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            bolt.name = "EnemySignalBolt";
            bolt.transform.localScale = Vector3.one * 0.09f;
            bolt.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = bolt.GetComponent<Collider>();
            collider.isTrigger = true;

            Rigidbody body = bolt.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.isKinematic = true;

            EnemyProjectile projectile = bolt.AddComponent<EnemyProjectile>();
            projectile.EnergyDamage = 10f;
            projectile.Speed = 3.2f;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(bolt, path);
            UnityEngine.Object.DestroyImmediate(bolt);
            return prefab;
        }

        private static EnemyController CreateEnemyPrefab(
            string name,
            EnemyController.EnemyKind kind,
            Material material,
            float health,
            string requiredDamageTag,
            float moveSpeed,
            float preferredDistance,
            GameObject projectilePrefab)
        {
            string path = $"{EnemyPrefabsPath}/{name}.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing.GetComponent<EnemyController>();
            }

            PrimitiveType primitiveType = kind == EnemyController.EnemyKind.HeavyBot
                ? PrimitiveType.Capsule
                : PrimitiveType.Cube;
            GameObject enemyObject = GameObject.CreatePrimitive(primitiveType);
            enemyObject.name = name;
            enemyObject.transform.localScale = kind == EnemyController.EnemyKind.FlyingDrone
                ? new Vector3(0.45f, 0.25f, 0.45f)
                : new Vector3(0.55f, 1f, 0.55f);
            enemyObject.GetComponent<Renderer>().sharedMaterial = material;

            Damageable damageable = enemyObject.AddComponent<Damageable>();
            damageable.MaxHealth = health;
            damageable.RequiredDamageTag = requiredDamageTag;
            damageable.AllowUntaggedDamage = string.IsNullOrWhiteSpace(requiredDamageTag);
            damageable.FlashRenderers = new[] { enemyObject.GetComponent<Renderer>() };

            EnemyController enemy = enemyObject.AddComponent<EnemyController>();
            enemy.Kind = kind;
            enemy.MoveSpeed = moveSpeed;
            enemy.PreferredDistance = preferredDistance;
            enemy.ProjectilePrefab = projectilePrefab;
            enemy.AttackInterval = kind == EnemyController.EnemyKind.HeavyBot ? 2.7f : 2f;
            enemy.HoverHeight = kind == EnemyController.EnemyKind.FlyingDrone ? 1.65f : 0.6f;

            GameObject firePoint = new GameObject("Fire Point");
            firePoint.transform.SetParent(enemyObject.transform);
            firePoint.transform.localPosition = new Vector3(0f, 0.25f, 0.35f);
            enemy.FirePoint = firePoint.transform;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(enemyObject, path);
            UnityEngine.Object.DestroyImmediate(enemyObject);
            return prefab.GetComponent<EnemyController>();
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Key Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.color = new Color(0.68f, 0.78f, 1f);
            light.intensity = 0.45f;
            lightObject.transform.rotation = Quaternion.Euler(42f, -35f, 0f);
        }

        private static void CreateMissionArena(Material labMaterial, Material darkMaterial)
        {
            CreateCube("Mission Floor", new Vector3(0f, -0.05f, 2.8f), new Vector3(7f, 0.1f, 11f), labMaterial);
            CreateCube("Back Wall", new Vector3(0f, 1.6f, 8.3f), new Vector3(7f, 3.2f, 0.12f), darkMaterial);
            CreateCube("Left Wall", new Vector3(-3.5f, 1.6f, 2.8f), new Vector3(0.12f, 3.2f, 11f), darkMaterial);
            CreateCube("Right Wall", new Vector3(3.5f, 1.6f, 2.8f), new Vector3(0.12f, 3.2f, 11f), darkMaterial);
            CreateCube("Training Rail Left", new Vector3(-1.2f, 0.45f, 1.2f), new Vector3(0.12f, 0.9f, 2f), darkMaterial);
            CreateCube("Training Rail Right", new Vector3(1.2f, 0.45f, 1.2f), new Vector3(0.12f, 0.9f, 2f), darkMaterial);
            CreateCube("Final Arena Marker", new Vector3(0f, 0.01f, 5.35f), new Vector3(4.8f, 0.04f, 3.3f), labMaterial);
        }

        private static GameObject CreateCube(string name, Vector3 position, Vector3 scale, Material material)
        {
            GameObject cube = GameObject.CreatePrimitive(PrimitiveType.Cube);
            cube.name = name;
            cube.transform.position = position;
            cube.transform.localScale = scale;
            cube.GetComponent<Renderer>().sharedMaterial = material;
            return cube;
        }

        private static PlayerBuild CreatePlayer(FormData human, FormData[] forms, Material humanMaterial)
        {
            GameObject playerRoot = new GameObject("PlayerRoot - VR Gesture Simulator / XR Origin Swap Later");
            playerRoot.transform.position = new Vector3(0f, 0f, -1.55f);

            CharacterController controller = playerRoot.AddComponent<CharacterController>();
            controller.height = 1.7f;
            controller.radius = 0.25f;
            controller.center = new Vector3(0f, 0.85f, 0f);

            GameObject camera = new GameObject("Main Camera");
            camera.tag = "MainCamera";
            camera.transform.SetParent(playerRoot.transform);
            camera.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            camera.transform.localRotation = Quaternion.identity;
            Camera cam = camera.AddComponent<Camera>();
            cam.nearClipPlane = 0.03f;
            UniversalAdditionalCameraData cameraData = camera.AddComponent<UniversalAdditionalCameraData>();
            cameraData.renderPostProcessing = true;
            camera.AddComponent<AudioListener>();

            GameObject leftHand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leftHand.name = "Left Form VFX Anchor";
            leftHand.transform.SetParent(playerRoot.transform);
            leftHand.transform.localPosition = new Vector3(-0.28f, 1.22f, 0.46f);
            leftHand.transform.localScale = Vector3.one * 0.13f;
            leftHand.GetComponent<Renderer>().sharedMaterial = humanMaterial;
            UnityEngine.Object.DestroyImmediate(leftHand.GetComponent<Collider>());

            GameObject rightHand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rightHand.name = "Right Form VFX Anchor";
            rightHand.transform.SetParent(playerRoot.transform);
            rightHand.transform.localPosition = new Vector3(0.28f, 1.22f, 0.46f);
            rightHand.transform.localScale = Vector3.one * 0.13f;
            rightHand.GetComponent<Renderer>().sharedMaterial = humanMaterial;
            UnityEngine.Object.DestroyImmediate(rightHand.GetComponent<Collider>());

            GameObject abilitySocket = new GameObject("Ability Socket");
            abilitySocket.transform.SetParent(playerRoot.transform);
            abilitySocket.transform.localPosition = Vector3.zero;

            GameObject visualAnchor = new GameObject("Alien Visual Anchor");
            visualAnchor.transform.SetParent(playerRoot.transform);
            visualAnchor.transform.localPosition = new Vector3(0f, 0.95f, 0.28f);

            HandGestureReader gestures = playerRoot.AddComponent<HandGestureReader>();
            gestures.CameraTransform = camera.transform;

            SimpleHandVisualizer visualizer = playerRoot.AddComponent<SimpleHandVisualizer>();
            visualizer.LeftHandMaterial = humanMaterial;
            visualizer.RightHandMaterial = humanMaterial;

            EnergyPool energy = playerRoot.AddComponent<EnergyPool>();
            energy.MaxEnergy = 100f;
            energy.StartingEnergy = 100f;
            energy.RechargePerSecond = 16f;

            TransformationManager manager = playerRoot.AddComponent<TransformationManager>();
            manager.HumanForm = human;
            manager.AvailableForms = forms;
            manager.Gestures = gestures;
            manager.Energy = energy;
            manager.CameraTransform = camera.transform;
            manager.PlayerRoot = playerRoot.transform;
            manager.AbilitySocket = abilitySocket.transform;
            manager.VisualAnchor = visualAnchor.transform;
            manager.LeftHandVfxAnchor = leftHand.transform;
            manager.RightHandVfxAnchor = rightHand.transform;
            manager.TintRenderers = new[] { leftHand.GetComponent<Renderer>(), rightHand.GetComponent<Renderer>() };
            manager.AudioSource = playerRoot.AddComponent<AudioSource>();

            DesktopPlayModeController desktop = playerRoot.AddComponent<DesktopPlayModeController>();
            desktop.CameraTransform = camera.transform;
            desktop.TransformationManager = manager;

            PlayerDamageReceiver damageReceiver = playerRoot.AddComponent<PlayerDamageReceiver>();
            damageReceiver.Energy = energy;

            CreateWristMenu(playerRoot, gestures, manager, camera.transform, forms);

            return new PlayerBuild
            {
                PlayerRoot = playerRoot,
                Energy = energy,
                TransformationManager = manager
            };
        }

        private static void CreateWristMenu(
            GameObject playerRoot,
            HandGestureReader gestures,
            TransformationManager manager,
            Transform cameraTransform,
            FormData[] forms)
        {
            GameObject menuRoot = new GameObject("Omnitrix Transformation Menu");
            menuRoot.transform.SetParent(playerRoot.transform);

            Renderer[] optionRenderers = new Renderer[forms.Length];
            TextMesh[] optionLabels = new TextMesh[forms.Length];

            for (int i = 0; i < forms.Length; i++)
            {
                float angle = i * Mathf.PI * 2f / forms.Length;
                Vector3 localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.65f;

                GameObject option = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                option.name = $"{forms[i].FormName} Option";
                option.transform.SetParent(menuRoot.transform);
                option.transform.localPosition = localPosition;
                option.transform.localScale = Vector3.one * 0.22f;
                option.GetComponent<Renderer>().sharedMaterial = CreateMaterial($"M_{forms[i].FormName.Replace(" ", string.Empty)}Option", forms[i].FormColor);
                UnityEngine.Object.DestroyImmediate(option.GetComponent<Collider>());
                optionRenderers[i] = option.GetComponent<Renderer>();

                GameObject labelObject = new GameObject($"{forms[i].FormName} Label");
                labelObject.transform.SetParent(menuRoot.transform);
                labelObject.transform.localPosition = localPosition + new Vector3(0f, -0.34f, 0f);
                labelObject.transform.localScale = Vector3.one * 0.12f;
                TextMesh label = labelObject.AddComponent<TextMesh>();
                label.anchor = TextAnchor.MiddleCenter;
                label.alignment = TextAlignment.Center;
                label.characterSize = 0.28f;
                label.text = forms[i].FormName;
                optionLabels[i] = label;
            }

            GameObject selectedLabelObject = new GameObject("Selected Alien Label");
            selectedLabelObject.transform.SetParent(menuRoot.transform);
            selectedLabelObject.transform.localPosition = new Vector3(0f, -1.38f, 0f);
            selectedLabelObject.transform.localScale = Vector3.one * 0.24f;
            TextMesh selectedLabel = selectedLabelObject.AddComponent<TextMesh>();
            selectedLabel.anchor = TextAnchor.MiddleCenter;
            selectedLabel.alignment = TextAlignment.Center;
            selectedLabel.characterSize = 0.55f;
            selectedLabel.fontStyle = FontStyle.Bold;
            selectedLabel.color = new Color(0.1f, 1f, 0.45f, 0.92f);
            selectedLabel.text = forms.Length > 0 ? forms[0].FormName : "Select Alien";

            WristFormMenu menu = playerRoot.AddComponent<WristFormMenu>();
            menu.Gestures = gestures;
            menu.TransformationManager = manager;
            menu.MenuRoot = menuRoot;
            menu.CameraTransform = cameraTransform;
            menu.Forms = forms;
            menu.OptionRenderers = optionRenderers;
            menu.OptionLabels = optionLabels;
            menu.SelectedNameLabel = selectedLabel;
            menu.MenuScale = 0.26f;
        }

        private static GameObject[] CreateXlr8Gates(Material material)
        {
            Vector3[] positions =
            {
                new Vector3(-1.5f, 1f, 2.2f),
                new Vector3(0f, 1f, 3.05f),
                new Vector3(1.5f, 1f, 3.9f)
            };

            GameObject[] gates = new GameObject[positions.Length];
            for (int i = 0; i < positions.Length; i++)
            {
                GameObject gate = GameObject.CreatePrimitive(PrimitiveType.Cube);
                gate.name = $"XLR8 Gate {i + 1}";
                gate.transform.position = positions[i];
                gate.transform.localScale = new Vector3(0.9f, 1.6f, 0.08f);
                gate.GetComponent<Renderer>().sharedMaterial = material;
                Collider collider = gate.GetComponent<Collider>();
                collider.isTrigger = true;
                Rigidbody body = gate.AddComponent<Rigidbody>();
                body.isKinematic = true;
                body.useGravity = false;

                ObjectiveTrigger trigger = gate.AddComponent<ObjectiveTrigger>();
                trigger.TriggerId = "Xlr8Gate";
                gates[i] = gate;
            }

            return gates;
        }

        private static Damageable CreateFourArmsBarrier(Material material)
        {
            GameObject barrier = CreateCube(
                "Four Arms Shield Barrier",
                new Vector3(0f, 0.9f, 4.75f),
                new Vector3(2.2f, 1.8f, 0.22f),
                material);

            Damageable damageable = barrier.AddComponent<Damageable>();
            damageable.MaxHealth = 120f;
            damageable.RequiredDamageTag = "Four Arms";
            damageable.AllowUntaggedDamage = false;
            damageable.FlashRenderers = new[] { barrier.GetComponent<Renderer>() };
            return damageable;
        }

        private static GameObject CreateWinPortal(Material material)
        {
            GameObject portal = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            portal.name = "Victory Portal";
            portal.transform.position = new Vector3(0f, 1f, 7.55f);
            portal.transform.localScale = new Vector3(0.9f, 0.08f, 0.9f);
            portal.transform.rotation = Quaternion.Euler(90f, 0f, 0f);
            portal.GetComponent<Renderer>().sharedMaterial = material;
            Collider collider = portal.GetComponent<Collider>();
            collider.isTrigger = true;
            return portal;
        }

        private static WaveSpawner CreateWaveSpawner(
            string name,
            Transform playerTarget,
            EnemyController dronePrefab,
            EnemyController shieldPrefab,
            EnemyController heavyPrefab,
            GameObject projectilePrefab,
            WaveSpawner.WaveDefinition[] waves,
            Vector3[] spawnPositions)
        {
            GameObject spawnerObject = new GameObject(name);
            WaveSpawner spawner = spawnerObject.AddComponent<WaveSpawner>();
            spawner.PlayerTarget = playerTarget;
            spawner.FlyingDronePrefab = dronePrefab;
            spawner.ShieldBotPrefab = shieldPrefab;
            spawner.HeavyBotPrefab = heavyPrefab;
            spawner.EnemyProjectilePrefab = projectilePrefab;
            spawner.Waves = waves;
            spawner.DelayBetweenWaves = 1.2f;

            Transform[] points = new Transform[spawnPositions.Length];
            for (int i = 0; i < spawnPositions.Length; i++)
            {
                GameObject point = new GameObject($"{name} Point {i + 1}");
                point.transform.SetParent(spawnerObject.transform);
                point.transform.position = spawnPositions[i];
                points[i] = point.transform;
            }

            spawner.SpawnPoints = points;
            return spawner;
        }

        private static BetaHud CreateHud(EnergyPool energy, TransformationManager transformationManager)
        {
            GameObject canvasObject = new GameObject("Beta HUD Canvas");
            Canvas canvas = canvasObject.AddComponent<Canvas>();
            canvas.renderMode = RenderMode.ScreenSpaceOverlay;
            CanvasScaler scaler = canvasObject.AddComponent<CanvasScaler>();
            scaler.uiScaleMode = CanvasScaler.ScaleMode.ScaleWithScreenSize;
            scaler.referenceResolution = new Vector2(1920f, 1080f);
            canvasObject.AddComponent<GraphicRaycaster>();

            BetaHud hud = canvasObject.AddComponent<BetaHud>();
            hud.Energy = energy;
            hud.TransformationManager = transformationManager;
            hud.TitleText = CreateHudText(canvasObject.transform, "Title", "Signal Breaker", new Vector2(40f, -35f), 46, TextAnchor.UpperLeft);
            hud.ObjectiveText = CreateHudText(canvasObject.transform, "Objective", "Hold M to raise the Omnitrix-style menu.", new Vector2(40f, -100f), 34, TextAnchor.UpperLeft);
            hud.FormText = CreateHudText(canvasObject.transform, "Form", "Form: Human", new Vector2(40f, -160f), 32, TextAnchor.UpperLeft);
            hud.EnergyText = CreateHudText(canvasObject.transform, "Energy", "Energy: 100 / 100", new Vector2(40f, -212f), 32, TextAnchor.UpperLeft);
            hud.WaveText = CreateHudText(canvasObject.transform, "Wave", "Wave: -", new Vector2(40f, -264f), 32, TextAnchor.UpperLeft);
            hud.VictoryText = CreateHudText(canvasObject.transform, "Victory", "Signal broken. Beta complete.", new Vector2(0f, -70f), 56, TextAnchor.UpperCenter);
            return hud;
        }

        private static Text CreateHudText(
            Transform parent,
            string name,
            string text,
            Vector2 anchoredPosition,
            int fontSize,
            TextAnchor anchor)
        {
            GameObject textObject = new GameObject(name);
            textObject.transform.SetParent(parent, false);

            RectTransform rect = textObject.AddComponent<RectTransform>();
            rect.anchorMin = anchor == TextAnchor.UpperCenter ? new Vector2(0.5f, 1f) : new Vector2(0f, 1f);
            rect.anchorMax = rect.anchorMin;
            rect.pivot = anchor == TextAnchor.UpperCenter ? new Vector2(0.5f, 1f) : new Vector2(0f, 1f);
            rect.anchoredPosition = anchoredPosition;
            rect.sizeDelta = anchor == TextAnchor.UpperCenter ? new Vector2(1200f, 80f) : new Vector2(900f, 40f);

            Text uiText = textObject.AddComponent<Text>();
            uiText.text = text;
            uiText.font = GetBuiltinFont();
            uiText.fontSize = fontSize;
            uiText.alignment = anchor;
            uiText.color = Color.white;
            uiText.raycastTarget = false;
            return uiText;
        }

        private static Font GetBuiltinFont()
        {
            Font font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            if (font == null)
            {
                font = Resources.GetBuiltinResource<Font>("Arial.ttf");
            }

            return font;
        }

        private static void AssignMissionToTriggers(GameObject[] triggers, MissionManager mission)
        {
            if (triggers == null)
            {
                return;
            }

            for (int i = 0; i < triggers.Length; i++)
            {
                if (triggers[i] == null)
                {
                    continue;
                }

                ObjectiveTrigger trigger = triggers[i].GetComponent<ObjectiveTrigger>();
                if (trigger != null)
                {
                    trigger.MissionManager = mission;
                }
            }
        }
    }
}
#endif
