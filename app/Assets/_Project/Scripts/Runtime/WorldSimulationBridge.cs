using FarmingGame.Core;
using UnityEngine;

namespace FarmingGame.Runtime
{
    [DisallowMultipleComponent]
    public sealed class WorldSimulationBridge : MonoBehaviour
    {
        [Header("Hardware & Graphics Preset")]
        [SerializeField] private QualityTierId startupQualityTier = QualityTierId.MacDevBalanced;

        [Header("Scene References")]
        [SerializeField] private Light directionalSunLight;
        [SerializeField] private Transform farmerRootTransform;
        [SerializeField] private Transform tractorRootTransform;

        public OpenWorldFarmSession Session { get; private set; }

        private void Awake()
        {
            Session = new OpenWorldFarmSession(startupQualityTier);
            ApplyRuntimeQualityCaps(Session.ActiveQualityProfile);
        }

        private void Update()
        {
            if (Session == null)
            {
                return;
            }

            Time.timeScale = Session.ActiveTimeScale;
            Session.TickWorld(Time.unscaledDeltaTime);

            if (farmerRootTransform != null && Session.ControlMode == PlayerControlMode.OnFoot)
            {
                Vector3 pos = farmerRootTransform.position;
                Session.FarmerPosition = new Vec3(pos.x, pos.y, pos.z);
            }
            else if (tractorRootTransform != null && Session.ControlMode == PlayerControlMode.DrivingTractor)
            {
                Vec3 tPos = Session.Tractor.Position;
                tractorRootTransform.position = new Vector3(tPos.X, tPos.Y, tPos.Z);
                tractorRootTransform.rotation = Quaternion.Euler(0f, Session.Tractor.HeadingRadians * Mathf.Rad2Deg, 0f);
            }

            UpdateSunAtmosphere();
        }

        public void AssignSceneBindings(Light sun, Transform farmer, Transform tractor)
        {
            directionalSunLight = sun;
            farmerRootTransform = farmer;
            tractorRootTransform = tractor;
        }

        private static void ApplyRuntimeQualityCaps(QualityTierProfile profile)
        {
            Application.targetFrameRate = profile.TargetFrameRate;
            QualitySettings.vSyncCount = 0;
            QualitySettings.shadowDistance = profile.ShadowDistanceMeters;
            QualitySettings.shadowCascades = profile.ShadowCascadeCount;
        }

        private void UpdateSunAtmosphere()
        {
            if (directionalSunLight == null)
            {
                return;
            }

            // Góc mặt trời quay 360 độ theo giờ thực (06:00 bình minh chân trời -> 12:00 đỉnh đầu -> 18:30 hoàng hôn)
            float normalizedDay = Session.TimeOfDayHours / 24f;
            float sunPitch = (normalizedDay * 360f) - 90f;
            directionalSunLight.transform.rotation = Quaternion.Euler(sunPitch, -32f, 0f);

            switch (Session.CurrentLightPhase)
            {
                case DayLightPhase.DawnMist:
                    directionalSunLight.color = new Color(1.0f, 0.84f, 0.68f);
                    directionalSunLight.intensity = 1.05f;
                    break;
                case DayLightPhase.MorningSun:
                    directionalSunLight.color = new Color(1.0f, 0.95f, 0.86f);
                    directionalSunLight.intensity = 1.35f;
                    break;
                case DayLightPhase.HighNoon:
                    directionalSunLight.color = Color.white;
                    directionalSunLight.intensity = 1.6f;
                    break;
                case DayLightPhase.GoldenAfternoon:
                    directionalSunLight.color = new Color(1.0f, 0.76f, 0.48f);
                    directionalSunLight.intensity = 1.25f;
                    break;
                case DayLightPhase.NightHeadlights:
                default:
                    directionalSunLight.color = new Color(0.35f, 0.45f, 0.68f);
                    directionalSunLight.intensity = 0.2f;
                    break;
            }
        }
    }
}
