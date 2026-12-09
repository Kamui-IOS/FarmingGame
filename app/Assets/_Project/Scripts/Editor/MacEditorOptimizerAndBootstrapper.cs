#if UNITY_EDITOR
using FarmingGame.Core;
using FarmingGame.Runtime;
using UnityEditor;
using UnityEditor.SceneManagement;
using UnityEngine;
using UnityEngine.SceneManagement;

namespace FarmingGame.Editor
{
    public static class MacEditorOptimizerAndBootstrapper
    {
        [MenuItem("FarmingGame/1. Toi uu Editor cho Mac 2018 (Radeon 560X 4GB)")]
        public static void ApplyMac2018SafeSettings()
        {
            QualityTierProfile macProfile = QualityTierProfile.GetPreset(QualityTierId.MacDevBalanced);

            // 1. Bật Fast Enter Play Mode để bấm Play trên Mac Intel vào ngay trong ~1 giây
            EditorSettings.enterPlayModeOptionsEnabled = true;
            EditorSettings.enterPlayModeOptions =
                EnterPlayModeOptions.DisableDomainReload | EnterPlayModeOptions.DisableSceneReload;

            // 2. Khóa khoảng cách bóng đổ và số tầng Cascade vừa khít 4GB VRAM
            QualitySettings.shadowDistance = macProfile.ShadowDistanceMeters;
            QualitySettings.shadowCascades = macProfile.ShadowCascadeCount;
            QualitySettings.globalTextureMipmapLimit = 0;

            // 3. Tắt Auto-Generate Lighting chạy ngầm để máy Mac không nóng & rú quạt
            Lightmapping.giWorkflowMode = Lightmapping.GIWorkflowMode.OnDemand;

            Debug.Log(
                $"[FarmingGame] Đã áp dụng cấu hình '{macProfile.DisplayName}': " +
                $"Shadow {macProfile.ShadowDistanceMeters}m, {macProfile.ShadowCascadeCount} cascades, " +
                "Fast Enter Play Mode ON, Auto-Bake Lighting OFF.");
        }

        [MenuItem("FarmingGame/2. Dung Canh 3D Open-World Greybox (GTA Camera)")]
        public static void BootstrapOpenWorldGreyboxScene()
        {
            ApplyMac2018SafeSettings();

            Scene scene = EditorSceneManager.NewScene(NewSceneSetup.EmptyScene, NewSceneMode.Single);
            scene.name = "ValleyOpenWorld_Greybox";

            // 1. Mặt trời & Khí quyển chân trời xa
            GameObject sunGo = new GameObject("Directional_Sun_24h");
            Light sunLight = sunGo.AddComponent<Light>();
            sunLight.type = LightType.Directional;
            sunLight.shadows = LightShadows.Soft;
            RenderSettings.sun = sunLight;
            RenderSettings.fog = true;
            RenderSettings.fogMode = FogMode.ExponentialSquared;
            RenderSettings.fogDensity = 0.0028f;
            RenderSettings.fogColor = new Color(0.84f, 0.88f, 0.90f);

            // 2. Mặt đất thung lũng mở 500m x 500m
            GameObject valleyGround = GameObject.CreatePrimitive(PrimitiveType.Plane);
            valleyGround.name = "ValleyTerrain_500x500m";
            valleyGround.transform.position = Vector3.zero;
            valleyGround.transform.localScale = new Vector3(50f, 1f, 50f);

            // 3. Kênh thủy lợi chính & Cống dẫn nước
            GameObject canal = GameObject.CreatePrimitive(PrimitiveType.Cube);
            canal.name = "IrrigationCanal_Water";
            canal.transform.position = new Vector3(-6f, -0.15f, 12f);
            canal.transform.localScale = new Vector3(4.5f, 0.2f, 80f);

            GameObject sluiceGate = GameObject.CreatePrimitive(PrimitiveType.Cylinder);
            sluiceGate.name = "SluiceValve_Station";
            sluiceGate.transform.position = new Vector3(-2.5f, 0.6f, 0f);
            sluiceGate.transform.localScale = new Vector3(0.6f, 0.6f, 0.6f);

            // 4. Khu thửa ruộng mẫu 32m x 24m (16x12 ô 2m)
            GameObject paddyBed = GameObject.CreatePrimitive(PrimitiveType.Cube);
            paddyBed.name = "MainPaddyParcel_32x24m";
            paddyBed.transform.position = new Vector3(16f, 0.02f, 12f);
            paddyBed.transform.localScale = new Vector3(32f, 0.05f, 24f);

            // 5. Nông dân góc nhìn thứ 3 & Camera sau lưng kiểu GTA
            GameObject farmer = GameObject.CreatePrimitive(PrimitiveType.Capsule);
            farmer.name = "Farmer_ThirdPersonRig";
            farmer.transform.position = new Vector3(-4f, 1f, 2f);

            GameObject camGo = new GameObject("MainCamera_ThirdPerson360");
            camGo.tag = "MainCamera";
            Camera cam = camGo.AddComponent<Camera>();
            cam.fieldOfView = 55f;
            cam.farClipPlane = 1800f;
            camGo.transform.position = new Vector3(-4f, 2.5f, -2.2f);
            camGo.transform.LookAt(farmer.transform.position + Vector3.up * 0.8f);

            // 6. Máy cày 4 bánh + Rơ-moóc đỗ ở sân nông trại
            GameObject tractor = GameObject.CreatePrimitive(PrimitiveType.Cube);
            tractor.name = "FarmTractor_4WD_Greybox";
            tractor.transform.position = new Vector3(-10f, 0.9f, -6f);
            tractor.transform.localScale = new Vector3(2.1f, 1.8f, 3.6f);

            // 7. Gắn cầu nối mô phỏng lõi C#
            GameObject managerGo = new GameObject("FarmingGame_WorldSimulation");
            WorldSimulationBridge bridge = managerGo.AddComponent<WorldSimulationBridge>();
            bridge.AssignSceneBindings(sunLight, farmer.transform, tractor.transform);

            System.IO.Directory.CreateDirectory("Assets/_Project/Scenes");
            const string scenePath = "Assets/_Project/Scenes/ValleyOpenWorld_Greybox.unity";
            EditorSceneManager.SaveScene(scene, scenePath);
            Debug.Log($"[FarmingGame] Đã dựng và lưu cảnh thế giới mở Hộp xám tại {scenePath}!");
        }
    }
}
#endif
