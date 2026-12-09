using FarmingGame.Core;
using Xunit;

namespace FarmingGame.Core.Tests
{
    public sealed class OpenWorldFarmingTests
    {
        [Fact]
        public void MacDevBalancedPreset_Respects4GbVramAndGpuInstancingBatchLimits()
        {
            QualityTierProfile macPreset = QualityTierProfile.GetPreset(QualityTierId.MacDevBalanced);

            Assert.Equal(1920, macPreset.TargetMaxWidth);
            Assert.Equal(1080, macPreset.TargetMaxHeight);
            Assert.Equal(2048, macPreset.MaxTextureSizePx);
            Assert.True(macPreset.ShadowDistanceMeters <= 70f);
            Assert.Equal(2, macPreset.ShadowCascadeCount);
            Assert.True(macPreset.DisableEditorAutoLightBake);

            // 35,000 khóm lúa chia lô 1,023 ma trận/lệnh GPU -> đúng 35 draw calls
            int batches = macPreset.ComputeGpuInstancingBatchCount(50000);
            Assert.Equal(35, batches);
        }

        [Fact]
        public void RadialToolWheel_AppliesGtaStyleSlowMotionTimeScale()
        {
            OpenWorldFarmSession session = new OpenWorldFarmSession();
            Assert.Equal(1.0f, session.ActiveTimeScale);

            session.SetRadialToolWheelOpen(true);
            Assert.Equal(OpenWorldFarmSession.RadialWheelSlowMotionTimeScale, session.ActiveTimeScale);

            // Khi mở bánh xe nông cụ, thời gian ngày trôi chậm chỉ bằng 1/4 bình thường
            float startHour = session.TimeOfDayHours;
            session.TickWorld(12f, minutesPerRealSecond: 5f);
            float slowMoDeltaHours = session.TimeOfDayHours - startHour;

            session.SelectToolFromWheel(FarmToolId.Sickle);
            Assert.False(session.IsRadialToolWheelOpen);
            Assert.Equal(1.0f, session.ActiveTimeScale);
            Assert.Equal(FarmToolId.Sickle, session.EquippedTool);
            Assert.InRange(slowMoDeltaHours, 0.24f, 0.26f);
        }

        [Fact]
        public void FullManualHarvest_UnlocksTractorAndEnablesMechanizedMudPlowingAndHauling()
        {
            OpenWorldFarmSession session = new OpenWorldFarmSession();
            PaddyCellState cell = session.MainParcel.GetCell(0, 0);

            // Ban đầu máy cày chưa mở khóa ("Từ Đôi Tay Trần -> Cơ Giới Hóa")
            Assert.False(session.Tractor.IsUnlocked);
            session.FarmerPosition = session.Tractor.Position;
            Assert.False(session.ToggleVehicleMount().Success);

            // 1. Bước tới ô ruộng (0,0) cuốc đất bằng tay -> để lại vết chân lún bùn
            session.FarmerPosition = cell.WorldCenter;
            session.SelectToolFromWheel(FarmToolId.Hoe);
            Assert.True(session.InteractOnFootAt(cell.WorldCenter).Success);
            Assert.Equal(SoilSurfaceState.PlowedFurrows, cell.Soil);
            Assert.True(cell.DeformationRutDepth > 0f);

            // 2. Chưa dẫn nước vào ruộng thì không thể cấy mạ lúa nước
            session.SelectToolFromWheel(FarmToolId.SeedlingTray);
            Assert.False(session.InteractOnFootAt(cell.WorldCenter).Success);

            // 3. Ra đầu kênh xoay mở van cống thủy lợi -> nước tràn ngập ruộng, độ bóng bùn PBR tăng lên
            session.FarmerPosition = session.SluiceValveWorldPos;
            session.SelectToolFromWheel(FarmToolId.ShovelSluice);
            Assert.True(session.InteractOnFootAt(session.SluiceValveWorldPos).Success);
            Assert.True(session.MainParcel.IsSluiceGateOpen);

            for (int i = 0; i < 6; i++)
            {
                session.TickWorld(1.0f);
            }

            Assert.True(cell.WaterLevelPercent >= 50f);
            Assert.True(cell.MudWetnessPbr > 0.5f);

            // 4. Lội ruộng cấy mạ non
            session.FarmerPosition = cell.WorldCenter;
            session.SelectToolFromWheel(FarmToolId.SeedlingTray);
            Assert.True(session.InteractOnFootAt(cell.WorldCenter).Success);
            Assert.Equal(RiceGrowthStage.Seedling, cell.CropStage);

            // 5. Chăm ruộng sạch cỏ & đủ nước qua 4 giai đoạn tới khi lúa chín vàng uốn câu
            for (int step = 0; step < 40; step++)
            {
                if (cell.HasWeeds)
                {
                    session.SelectToolFromWheel(FarmToolId.Weeder);
                    Assert.True(session.InteractOnFootAt(cell.WorldCenter).Success);
                }

                session.TickWorld(1.0f);
            }

            Assert.Equal(RiceGrowthStage.RipeGolden, cell.CropStage);

            // 6. Gặt tay thu +2 bao thóc vàng -> tự động mở khóa chìa khóa Máy cày!
            session.SelectToolFromWheel(FarmToolId.Sickle);
            FarmActionOutcome harvestRes = session.InteractOnFootAt(cell.WorldCenter);
            Assert.True(harvestRes.Success);
            Assert.Equal(2, session.CarriedGrainSacks);
            Assert.Equal(SoilSurfaceState.Stubble, cell.Soil);
            Assert.True(session.Tractor.IsUnlocked);

            // 7. Chất bao thóc lên thùng rơ-moóc, mở cửa leo lên lái máy cày kiểu GTA
            session.FarmerPosition = session.Tractor.Position;
            Assert.True(session.TransferCarriedSacksToTractorTrailer().Success);
            Assert.Equal(0, session.CarriedGrainSacks);
            Assert.Equal(2, session.Tractor.TrailerLoadedSacks);

            Assert.True(session.ToggleVehicleMount().Success);
            Assert.Equal(PlayerControlMode.DrivingTractor, session.ControlMode);

            // 8. Đưa máy cày vào đầu ruộng, hạ dàn lưỡi cày (G) kéo một vệt cày bùn diện rộng
            session.Tractor.Position = new Vec3(1.5f, 0f, 4.0f);
            session.Tractor.HeadingRadians = (float)(System.Math.PI / 2.0); // Hướng dọc trục +X qua các cột ruộng
            Assert.True(session.Tractor.TogglePlowImplement().Success);
            Assert.True(session.Tractor.IsPlowLowered);

            int totalPlowedByTractor = 0;
            for (int step = 0; step < 30; step++)
            {
                totalPlowedByTractor += session.Tractor.StepDrivingAndPlow(
                    throttleInput: 1.0f,
                    steerInput: 0.0f,
                    deltaSeconds: 0.2f,
                    parcel: session.MainParcel);
            }

            Assert.True(totalPlowedByTractor >= 6);

            // 9. Lái máy kéo chở bao thóc về sân kho nông trại để nhập kho
            session.Tractor.Position = session.GranaryDepotWorldPos;
            FarmActionOutcome deliverRes = session.DeliverSacksAtGranaryDepot();
            Assert.True(deliverRes.Success);
            Assert.Equal(2, session.DeliveredGranarySacks);
            Assert.Equal(0, session.Tractor.TrailerLoadedSacks);
        }
    }
}
