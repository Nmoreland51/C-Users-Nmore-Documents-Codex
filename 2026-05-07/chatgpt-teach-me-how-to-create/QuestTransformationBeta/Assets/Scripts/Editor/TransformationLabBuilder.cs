#if UNITY_EDITOR
using System.IO;
using TransformationPrototype.Abilities;
using TransformationPrototype.Combat;
using TransformationPrototype.Forms;
using TransformationPrototype.Input;
using TransformationPrototype.UI;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace TransformationPrototype.Editor
{
    public static class TransformationLabBuilder
    {
        private const string RootMenu = "Transformation Prototype";
        private const string FormsPath = "Assets/Forms";
        private const string MaterialsPath = "Assets/Materials";
        private const string PrefabsPath = "Assets/Prefabs";
        private const string AbilityPrefabsPath = "Assets/Prefabs/Abilities";
        private const string ScenesPath = "Assets/Scenes";

        [MenuItem(RootMenu + "/Create Starter Assets And Lab Scene")]
        public static void CreateStarterAssetsAndLabScene()
        {
            EnsureFolders();

            Material humanMaterial = CreateMaterial("M_Human", new Color(0.35f, 0.8f, 1f));
            Material fireMaterial = CreateMaterial("M_Fire", new Color(1f, 0.25f, 0.05f));
            Material speedMaterial = CreateMaterial("M_Speed", new Color(0.1f, 1f, 0.45f));
            Material tankMaterial = CreateMaterial("M_Tank", new Color(0.95f, 0.85f, 0.25f));
            Material labMaterial = CreateMaterial("M_Lab", new Color(0.18f, 0.2f, 0.24f));
            Material dummyMaterial = CreateMaterial("M_Dummy", new Color(0.85f, 0.22f, 0.18f));

            GameObject fireballPrefab = CreateFireballPrefab(fireMaterial);
            GameObject handVfxPrefab = CreateHandVfxPrefab();
            GameObject fireAbilityPrefab = CreateFireAbilityPrefab(fireballPrefab);
            GameObject speedAbilityPrefab = CreateSpeedAbilityPrefab();
            GameObject tankAbilityPrefab = CreateTankAbilityPrefab();

            FormData human = CreateForm("Human", humanMaterial.color, 100f, 1f, 0f, null, null);
            FormData fire = CreateForm("Fire Form", fireMaterial.color, 110f, 1f, 7f, handVfxPrefab, fireAbilityPrefab);
            FormData speed = CreateForm("Speed Form", speedMaterial.color, 90f, 1.3f, 6f, handVfxPrefab, speedAbilityPrefab);
            FormData tank = CreateForm("Tank Form", tankMaterial.color, 170f, 0.8f, 5f, handVfxPrefab, tankAbilityPrefab);

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            CreateLighting();
            CreateRoom(labMaterial);
            CreateDummy(dummyMaterial);
            CreatePlayerPrototype(
                human,
                new[] { fire, speed, tank },
                humanMaterial,
                fireMaterial,
                speedMaterial,
                tankMaterial);

            string scenePath = $"{ScenesPath}/TransformationLab.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            Selection.activeObject = AssetDatabase.LoadAssetAtPath<SceneAsset>(scenePath);
            Debug.Log($"Transformation Prototype starter scene created at {scenePath}");
        }

        private static void EnsureFolders()
        {
            CreateFolder("Assets", "Forms");
            CreateFolder("Assets", "Materials");
            CreateFolder("Assets", "Prefabs");
            CreateFolder("Assets/Prefabs", "Abilities");
            CreateFolder("Assets", "Scenes");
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
            string path = $"{MaterialsPath}/{name}.mat";
            Material material = AssetDatabase.LoadAssetAtPath<Material>(path);
            if (material == null)
            {
                material = new Material(Shader.Find("Universal Render Pipeline/Lit") ?? Shader.Find("Standard"));
                AssetDatabase.CreateAsset(material, path);
            }

            material.color = color;
            EditorUtility.SetDirty(material);
            return material;
        }

        private static FormData CreateForm(
            string formName,
            Color color,
            float maxHealth,
            float speedMultiplier,
            float energyDrain,
            GameObject handVfxPrefab,
            GameObject abilityPrefab)
        {
            string safeName = formName.Replace(" ", string.Empty);
            string path = $"{FormsPath}/{safeName}.asset";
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
            form.HandVfxPrefab = handVfxPrefab;
            form.AbilityPrefab = abilityPrefab;
            EditorUtility.SetDirty(form);
            return form;
        }

        private static GameObject CreateFireballPrefab(Material material)
        {
            string path = $"{PrefabsPath}/FireballProjectile.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject fireball = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            fireball.name = "FireballProjectile";
            fireball.transform.localScale = Vector3.one * 0.16f;
            fireball.GetComponent<Renderer>().sharedMaterial = material;

            Rigidbody body = fireball.AddComponent<Rigidbody>();
            body.useGravity = false;
            body.collisionDetectionMode = CollisionDetectionMode.ContinuousDynamic;

            ProjectileDamage damage = fireball.AddComponent<ProjectileDamage>();
            damage.Damage = 25f;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(fireball, path);
            UnityEngine.Object.DestroyImmediate(fireball);
            return prefab;
        }

        private static GameObject CreateHandVfxPrefab()
        {
            string path = $"{PrefabsPath}/SimpleHandGlow.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            Material glowMaterial = CreateMaterial("M_HandGlow", new Color(0.1f, 1f, 0.85f, 0.65f));
            GameObject glow = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            glow.name = "SimpleHandGlow";
            glow.transform.localScale = Vector3.one * 0.12f;
            glow.GetComponent<Renderer>().sharedMaterial = glowMaterial;
            UnityEngine.Object.DestroyImmediate(glow.GetComponent<Collider>());

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(glow, path);
            UnityEngine.Object.DestroyImmediate(glow);
            return prefab;
        }

        private static GameObject CreateFireAbilityPrefab(GameObject fireballPrefab)
        {
            string path = $"{AbilityPrefabsPath}/FireballAbility.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject abilityObject = new GameObject("FireballAbility");
            FireballAbility ability = abilityObject.AddComponent<FireballAbility>();
            ability.ProjectilePrefab = fireballPrefab;
            ability.EnergyCost = 12f;
            ability.CooldownSeconds = 0.35f;
            ability.ProjectileSpeed = 8.5f;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(abilityObject, path);
            UnityEngine.Object.DestroyImmediate(abilityObject);
            return prefab;
        }

        private static GameObject CreateSpeedAbilityPrefab()
        {
            string path = $"{AbilityPrefabsPath}/DashAbility.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject abilityObject = new GameObject("DashAbility");
            DashAbility ability = abilityObject.AddComponent<DashAbility>();
            ability.EnergyCost = 18f;
            ability.CooldownSeconds = 1.2f;
            ability.DashDistance = 1.1f;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(abilityObject, path);
            UnityEngine.Object.DestroyImmediate(abilityObject);
            return prefab;
        }

        private static GameObject CreateTankAbilityPrefab()
        {
            string path = $"{AbilityPrefabsPath}/HeavyPunchAbility.prefab";
            GameObject existing = AssetDatabase.LoadAssetAtPath<GameObject>(path);
            if (existing != null)
            {
                return existing;
            }

            GameObject abilityObject = new GameObject("HeavyPunchAbility");
            HeavyPunchAbility ability = abilityObject.AddComponent<HeavyPunchAbility>();
            ability.EnergyCost = 15f;
            ability.CooldownSeconds = 0.8f;
            ability.Damage = 40f;

            GameObject prefab = PrefabUtility.SaveAsPrefabAsset(abilityObject, path);
            UnityEngine.Object.DestroyImmediate(abilityObject);
            return prefab;
        }

        private static void CreateLighting()
        {
            GameObject lightObject = new GameObject("Directional Light");
            Light light = lightObject.AddComponent<Light>();
            light.type = LightType.Directional;
            light.intensity = 1.2f;
            lightObject.transform.rotation = Quaternion.Euler(50f, -35f, 0f);

            RenderSettings.ambientLight = new Color(0.35f, 0.38f, 0.45f);
        }

        private static void CreateRoom(Material material)
        {
            CreateCube("Floor", new Vector3(0f, -0.05f, 0f), new Vector3(6f, 0.1f, 6f), material);
            CreateCube("Back Wall", new Vector3(0f, 1.5f, 3f), new Vector3(6f, 3f, 0.1f), material);
            CreateCube("Left Wall", new Vector3(-3f, 1.5f, 0f), new Vector3(0.1f, 3f, 6f), material);
            CreateCube("Right Wall", new Vector3(3f, 1.5f, 0f), new Vector3(0.1f, 3f, 6f), material);
            CreateCube("Test Table", new Vector3(0f, 0.55f, 1.3f), new Vector3(1.8f, 0.12f, 0.7f), material);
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

        private static void CreateDummy(Material material)
        {
            GameObject dummy = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            dummy.name = "Training Dummy";
            dummy.transform.position = new Vector3(0f, 0.9f, 2.15f);
            dummy.transform.localScale = new Vector3(0.55f, 0.9f, 0.55f);
            dummy.GetComponent<Renderer>().sharedMaterial = material;

            Damageable damageable = dummy.AddComponent<Damageable>();
            damageable.MaxHealth = 100f;
            damageable.FlashRenderers = new[] { dummy.GetComponent<Renderer>() };
            dummy.AddComponent<TrainingDummy>();
        }

        private static void CreatePlayerPrototype(
            FormData human,
            FormData[] forms,
            Material humanMaterial,
            Material fireMaterial,
            Material speedMaterial,
            Material tankMaterial)
        {
            GameObject playerRoot = new GameObject("PlayerRoot - Replace With XR Origin Later");
            playerRoot.transform.position = new Vector3(0f, 0f, -1.75f);
            playerRoot.AddComponent<CharacterController>();

            GameObject camera = new GameObject("Main Camera");
            camera.tag = "MainCamera";
            camera.transform.SetParent(playerRoot.transform);
            camera.transform.localPosition = new Vector3(0f, 1.6f, 0f);
            camera.transform.localRotation = Quaternion.identity;
            camera.AddComponent<Camera>();
            camera.AddComponent<AudioListener>();

            GameObject leftHand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            leftHand.name = "Editor Left Hand Visual";
            leftHand.transform.SetParent(playerRoot.transform);
            leftHand.transform.localPosition = new Vector3(-0.25f, 1.25f, 0.45f);
            leftHand.transform.localScale = Vector3.one * 0.13f;
            leftHand.GetComponent<Renderer>().sharedMaterial = humanMaterial;

            GameObject rightHand = GameObject.CreatePrimitive(PrimitiveType.Sphere);
            rightHand.name = "Editor Right Hand Visual";
            rightHand.transform.SetParent(playerRoot.transform);
            rightHand.transform.localPosition = new Vector3(0.25f, 1.25f, 0.45f);
            rightHand.transform.localScale = Vector3.one * 0.13f;
            rightHand.GetComponent<Renderer>().sharedMaterial = humanMaterial;

            GameObject abilitySocket = new GameObject("Ability Socket");
            abilitySocket.transform.SetParent(playerRoot.transform);
            abilitySocket.transform.localPosition = Vector3.zero;

            HandGestureReader gestures = playerRoot.AddComponent<HandGestureReader>();
            gestures.CameraTransform = camera.transform;
            SimpleHandVisualizer visualizer = playerRoot.AddComponent<SimpleHandVisualizer>();
            visualizer.LeftHandMaterial = humanMaterial;
            visualizer.RightHandMaterial = humanMaterial;

            EnergyPool energy = playerRoot.AddComponent<EnergyPool>();
            energy.WorldBarFill = CreateEnergyBar().transform;

            TransformationManager manager = playerRoot.AddComponent<TransformationManager>();
            manager.HumanForm = human;
            manager.AvailableForms = forms;
            manager.Gestures = gestures;
            manager.Energy = energy;
            manager.CameraTransform = camera.transform;
            manager.PlayerRoot = playerRoot.transform;
            manager.AbilitySocket = abilitySocket.transform;
            manager.LeftHandVfxAnchor = leftHand.transform;
            manager.RightHandVfxAnchor = rightHand.transform;
            manager.TintRenderers = new[] { leftHand.GetComponent<Renderer>(), rightHand.GetComponent<Renderer>() };
            manager.AudioSource = playerRoot.AddComponent<AudioSource>();

            CreateWristMenu(playerRoot, gestures, manager, camera.transform, forms, fireMaterial, speedMaterial, tankMaterial);
        }

        private static GameObject CreateEnergyBar()
        {
            Material back = CreateMaterial("M_EnergyBack", new Color(0.02f, 0.05f, 0.06f));
            Material fill = CreateMaterial("M_EnergyFill", new Color(0.1f, 0.9f, 0.85f));

            GameObject root = new GameObject("World Energy Bar");
            root.transform.position = new Vector3(0f, 2.25f, 1.6f);

            CreateCube("Energy Bar Back", root.transform.position, new Vector3(1.25f, 0.08f, 0.04f), back)
                .transform.SetParent(root.transform);

            GameObject fillCube = CreateCube(
                "Energy Bar Fill",
                root.transform.position + new Vector3(0f, 0f, -0.03f),
                new Vector3(1.2f, 0.055f, 0.035f),
                fill);
            fillCube.transform.SetParent(root.transform);
            return fillCube;
        }

        private static void CreateWristMenu(
            GameObject playerRoot,
            HandGestureReader gestures,
            TransformationManager manager,
            Transform cameraTransform,
            FormData[] forms,
            Material fireMaterial,
            Material speedMaterial,
            Material tankMaterial)
        {
            GameObject menuRoot = new GameObject("Wrist Form Menu");
            menuRoot.transform.SetParent(playerRoot.transform);

            Renderer[] optionRenderers = new Renderer[forms.Length];
            TextMesh[] optionLabels = new TextMesh[forms.Length];
            Material[] formMaterials = { fireMaterial, speedMaterial, tankMaterial };

            for (int i = 0; i < forms.Length; i++)
            {
                float angle = i * Mathf.PI * 2f / forms.Length;
                Vector3 localPosition = new Vector3(Mathf.Cos(angle), Mathf.Sin(angle), 0f) * 0.65f;

                GameObject option = GameObject.CreatePrimitive(PrimitiveType.Sphere);
                option.name = $"{forms[i].FormName} Option";
                option.transform.SetParent(menuRoot.transform);
                option.transform.localPosition = localPosition;
                option.transform.localScale = Vector3.one * 0.22f;
                option.GetComponent<Renderer>().sharedMaterial = formMaterials[Mathf.Min(i, formMaterials.Length - 1)];
                optionRenderers[i] = option.GetComponent<Renderer>();

                GameObject labelObject = new GameObject($"{forms[i].FormName} Label");
                labelObject.transform.SetParent(menuRoot.transform);
                labelObject.transform.localPosition = localPosition + new Vector3(0f, -0.28f, 0f);
                labelObject.transform.localScale = Vector3.one * 0.08f;
                TextMesh label = labelObject.AddComponent<TextMesh>();
                label.anchor = TextAnchor.MiddleCenter;
                label.alignment = TextAlignment.Center;
                label.characterSize = 0.2f;
                label.text = forms[i].FormName;
                optionLabels[i] = label;
            }

            WristFormMenu menu = playerRoot.AddComponent<WristFormMenu>();
            menu.Gestures = gestures;
            menu.TransformationManager = manager;
            menu.MenuRoot = menuRoot;
            menu.CameraTransform = cameraTransform;
            menu.Forms = forms;
            menu.OptionRenderers = optionRenderers;
            menu.OptionLabels = optionLabels;
        }
    }
}
#endif
