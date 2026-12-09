using System;

namespace FarmingGame.Core
{
    public sealed class QualityTierProfile
    {
        public const int UnityMaxInstancedBatchSize = 1023;

        public QualityTierId TierId { get; }
        public string DisplayName { get; }
        public int TargetMaxWidth { get; }
        public int TargetMaxHeight { get; }
        public int TargetFrameRate { get; }
        public int MaxTextureSizePx { get; }
        public float ShadowDistanceMeters { get; }
        public int ShadowCascadeCount { get; }
        public int MaxVisibleRiceInstances { get; }
        public bool EnablePlanarWaterReflection { get; }
        public bool EnableSsao { get; }
        public bool DisableEditorAutoLightBake { get; }

        public QualityTierProfile(
            QualityTierId tierId,
            string displayName,
            int targetMaxWidth,
            int targetMaxHeight,
            int targetFrameRate,
            int maxTextureSizePx,
            float shadowDistanceMeters,
            int shadowCascadeCount,
            int maxVisibleRiceInstances,
            bool enablePlanarWaterReflection,
            bool enableSsao,
            bool disableEditorAutoLightBake)
        {
            TierId = tierId;
            DisplayName = displayName;
            TargetMaxWidth = targetMaxWidth;
            TargetMaxHeight = targetMaxHeight;
            TargetFrameRate = targetFrameRate;
            MaxTextureSizePx = maxTextureSizePx;
            ShadowDistanceMeters = shadowDistanceMeters;
            ShadowCascadeCount = shadowCascadeCount;
            MaxVisibleRiceInstances = maxVisibleRiceInstances;
            EnablePlanarWaterReflection = enablePlanarWaterReflection;
            EnableSsao = enableSsao;
            DisableEditorAutoLightBake = disableEditorAutoLightBake;
        }

        public int ComputeGpuInstancingBatchCount(int requestedInstanceCount)
        {
            int clamped = Math.Max(0, Math.Min(requestedInstanceCount, MaxVisibleRiceInstances));
            if (clamped == 0)
            {
                return 0;
            }

            return (clamped + UnityMaxInstancedBatchSize - 1) / UnityMaxInstancedBatchSize;
        }

        public static QualityTierProfile GetPreset(QualityTierId tierId)
        {
            switch (tierId)
            {
                case QualityTierId.MacDevBalanced:
                    // Tối ưu riêng cho MacBook Pro 2018 (i7 6-Core, 16GB RAM, Radeon Pro 560X 4GB VRAM)
                    return new QualityTierProfile(
                        tierId: QualityTierId.MacDevBalanced,
                        displayName: "Mac Dev Balanced (4GB VRAM Safe / 1080p Metal)",
                        targetMaxWidth: 1920,
                        targetMaxHeight: 1080,
                        targetFrameRate: 60,
                        maxTextureSizePx: 2048,
                        shadowDistanceMeters: 65f,
                        shadowCascadeCount: 2,
                        maxVisibleRiceInstances: 35000,
                        enablePlanarWaterReflection: true,
                        enableSsao: false,
                        disableEditorAutoLightBake: true);

                case QualityTierId.MobileHigh:
                    return new QualityTierProfile(
                        tierId: QualityTierId.MobileHigh,
                        displayName: "Mobile High (iOS Metal / Android Vulkan 60 FPS)",
                        targetMaxWidth: 1920,
                        targetMaxHeight: 1080,
                        targetFrameRate: 60,
                        maxTextureSizePx: 1024,
                        shadowDistanceMeters: 45f,
                        shadowCascadeCount: 2,
                        maxVisibleRiceInstances: 24000,
                        enablePlanarWaterReflection: false,
                        enableSsao: false,
                        disableEditorAutoLightBake: true);

                case QualityTierId.PcUltra:
                default:
                    return new QualityTierProfile(
                        tierId: QualityTierId.PcUltra,
                        displayName: "PC Ultra (URP Forward+ Horizon & PBR 4K)",
                        targetMaxWidth: 2560,
                        targetMaxHeight: 1440,
                        targetFrameRate: 60,
                        maxTextureSizePx: 4096,
                        shadowDistanceMeters: 160f,
                        shadowCascadeCount: 4,
                        maxVisibleRiceInstances: 100000,
                        enablePlanarWaterReflection: true,
                        enableSsao: true,
                        disableEditorAutoLightBake: true);
            }
        }
    }
}
