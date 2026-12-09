using System;

namespace FarmingGame.Core
{
    public sealed class OpenWorldFarmSession
    {
        public const float RadialWheelSlowMotionTimeScale = 0.25f;
        public const int SacksRequiredToUnlockTractor = 2;

        public int CurrentDay { get; private set; }
        public float TimeOfDayHours { get; private set; }
        public QualityTierProfile ActiveQualityProfile { get; private set; }

        public PlayerControlMode ControlMode =>
            Tractor.IsDriverSeated ? PlayerControlMode.DrivingTractor : PlayerControlMode.OnFoot;

        public Vec3 FarmerPosition { get; set; }
        public float FarmerStamina { get; private set; }
        public FarmToolId EquippedTool { get; private set; }
        public bool IsRadialToolWheelOpen { get; private set; }
        public float ActiveTimeScale => IsRadialToolWheelOpen ? RadialWheelSlowMotionTimeScale : 1.0f;

        public int CarriedGrainSacks { get; private set; }
        public int DeliveredGranarySacks { get; private set; }
        public int SeedlingTrays { get; private set; }

        public Vec3 SluiceValveWorldPos { get; }
        public Vec3 GranaryDepotWorldPos { get; }
        public PaddyParcelSimulation MainParcel { get; }
        public TractorVehicleSimulation Tractor { get; }

        public OpenWorldFarmSession(QualityTierId initialQualityTier = QualityTierId.MacDevBalanced)
        {
            CurrentDay = 1;
            TimeOfDayHours = 6.5f; // 06:30 bình minh sương sớm trên đồng lúa
            ActiveQualityProfile = QualityTierProfile.GetPreset(initialQualityTier);

            FarmerPosition = new Vec3(-4f, 0f, 2f);
            FarmerStamina = 100f;
            EquippedTool = FarmToolId.Hoe;
            IsRadialToolWheelOpen = false;

            CarriedGrainSacks = 0;
            DeliveredGranarySacks = 0;
            SeedlingTrays = 32;

            SluiceValveWorldPos = new Vec3(-2.5f, 0f, 0f);
            GranaryDepotWorldPos = new Vec3(-14f, 0f, -10f);

            MainParcel = new PaddyParcelSimulation(
                rows: 12,
                cols: 16,
                cellSizeMeters: 2.0f,
                originWorld: new Vec3(0f, 0f, 0f));

            Tractor = new TractorVehicleSimulation(
                initialParkPosition: new Vec3(-10f, 0f, -6f),
                unlockedInitially: false,
                trailerMaxSacks: 24);
        }

        public DayLightPhase CurrentLightPhase
        {
            get
            {
                if (TimeOfDayHours >= 5.0f && TimeOfDayHours < 7.5f) return DayLightPhase.DawnMist;
                if (TimeOfDayHours >= 7.5f && TimeOfDayHours < 11.0f) return DayLightPhase.MorningSun;
                if (TimeOfDayHours >= 11.0f && TimeOfDayHours < 15.0f) return DayLightPhase.HighNoon;
                if (TimeOfDayHours >= 15.0f && TimeOfDayHours < 18.75f) return DayLightPhase.GoldenAfternoon;
                return DayLightPhase.NightHeadlights;
            }
        }

        public void SwitchQualityTier(QualityTierId tierId)
        {
            ActiveQualityProfile = QualityTierProfile.GetPreset(tierId);
        }

        public void SetRadialToolWheelOpen(bool open)
        {
            IsRadialToolWheelOpen = open;
        }

        public void SelectToolFromWheel(FarmToolId tool)
        {
            EquippedTool = tool;
            IsRadialToolWheelOpen = false;
        }

        public FarmActionOutcome ToggleVehicleMount()
        {
            if (Tractor.IsDriverSeated)
            {
                FarmerPosition = Tractor.ExitVehicle();
                return FarmActionOutcome.Ok("exited_tractor", "Đã tắt máy bước xuống bờ ruộng.");
            }

            return Tractor.TryEnterVehicle(FarmerPosition);
        }

        public FarmActionOutcome InteractOnFootAt(Vec3 targetWorldPos)
        {
            if (Tractor.IsDriverSeated)
            {
                return FarmActionOutcome.Fail("in_vehicle", "Đang lái máy cày — nhấn F xuống xe để dùng nông cụ cầm tay.");
            }

            // 1. Đứng gần van cống kênh thủy lợi và dùng Xẻng/Cống nước
            if (EquippedTool == FarmToolId.ShovelSluice &&
                FarmerPosition.HorizontalDistanceTo(SluiceValveWorldPos) <= 3.5f)
            {
                bool nextOpen = !MainParcel.IsSluiceGateOpen;
                MainParcel.SetSluiceGate(nextOpen);
                return nextOpen
                    ? FarmActionOutcome.Ok("sluice_opened", "Đã mở van cống thủy lợi! Nước mát từ kênh đang tràn vào thửa ruộng.")
                    : FarmActionOutcome.Ok("sluice_closed", "Đã đóng van cống thủy lợi để giữ mực nước ổn định.");
            }

            // 2. Thao tác trên ô ruộng tại vị trí trước mặt nông dân
            if (!MainParcel.TryWorldToCell(targetWorldPos, out int row, out int col))
            {
                return FarmActionOutcome.Fail("outside_parcel", "Vị trí này nằm ngoài bờ thửa ruộng lúa.");
            }

            if (FarmerStamina < 5f)
            {
                return FarmActionOutcome.Fail("exhausted", "Đã cạn thể lực! Hãy về nhà nông trại nghỉ ngơi.");
            }

            switch (EquippedTool)
            {
                case FarmToolId.Hoe:
                {
                    FarmActionOutcome res = MainParcel.PlowCellManual(row, col);
                    if (res.Success) ConsumeStamina(5f);
                    return res;
                }

                case FarmToolId.SeedlingTray:
                {
                    if (SeedlingTrays <= 0)
                    {
                        return FarmActionOutcome.Fail("out_of_seedlings", "Đã hết khay mạ non trong túi.");
                    }

                    FarmActionOutcome res = MainParcel.TransplantSeedling(row, col);
                    if (res.Success)
                    {
                        SeedlingTrays--;
                        ConsumeStamina(4f);
                    }

                    return res;
                }

                case FarmToolId.Weeder:
                {
                    FarmActionOutcome res = MainParcel.RemoveWeeds(row, col);
                    if (res.Success) ConsumeStamina(3.5f);
                    return res;
                }

                case FarmToolId.Sickle:
                {
                    FarmActionOutcome res = MainParcel.HarvestCell(row, col, out int yieldedSacks);
                    if (res.Success)
                    {
                        CarriedGrainSacks += yieldedSacks;
                        SeedlingTrays += 1;
                        ConsumeStamina(5f);
                        CheckHandsToTractorUnlock();
                    }

                    return res;
                }

                case FarmToolId.ShovelSluice:
                default:
                    return FarmActionOutcome.Fail(
                        "move_to_sluice",
                        "Hãy bước lại gần van cống kênh thủy lợi ở đầu bờ ruộng để mở/đóng dòng nước.");
            }
        }

        public FarmActionOutcome TransferCarriedSacksToTractorTrailer()
        {
            if (CarriedGrainSacks <= 0)
            {
                return FarmActionOutcome.Fail("no_sacks_carried", "Chưa có bao thóc nào trên vai để chất lên rơ-moóc.");
            }

            if (FarmerPosition.HorizontalDistanceTo(Tractor.Position) > 4.0f)
            {
                return FarmActionOutcome.Fail("too_far_from_trailer", "Hãy mang bao thóc lại gần thùng rơ-moóc sau máy cày.");
            }

            int loaded = Tractor.LoadGrainSacks(CarriedGrainSacks);
            if (loaded <= 0)
            {
                return FarmActionOutcome.Fail("trailer_full", "Thùng rơ-moóc đã đầy ắp bao thóc!");
            }

            CarriedGrainSacks -= loaded;
            return FarmActionOutcome.Ok("loaded_trailer", $"Đã chất +{loaded} bao thóc lên rơ-moóc máy kéo.", loaded);
        }

        public FarmActionOutcome DeliverSacksAtGranaryDepot()
        {
            Vec3 checkPos = Tractor.IsDriverSeated ? Tractor.Position : FarmerPosition;
            if (checkPos.HorizontalDistanceTo(GranaryDepotWorldPos) > 5.5f)
            {
                return FarmActionOutcome.Fail("not_at_depot", "Hãy đi bộ hoặc lái máy kéo chở thóc về sân kho nông trại.");
            }

            int unloadedFromTrailer = Tractor.UnloadAllSacksAtDepot();
            int totalDelivered = unloadedFromTrailer + CarriedGrainSacks;
            if (totalDelivered <= 0)
            {
                return FarmActionOutcome.Fail("nothing_to_deliver", "Không có bao thóc nào để nhập kho.");
            }

            CarriedGrainSacks = 0;
            DeliveredGranarySacks += totalDelivered;
            SeedlingTrays += totalDelivered * 2;
            CheckHandsToTractorUnlock();

            return FarmActionOutcome.Ok(
                "delivered_depot",
                $"Đã nhập kho +{totalDelivered} bao thóc vàng (Tổng kho: {DeliveredGranarySacks} bao)!",
                totalDelivered);
        }

        public void RestOvernightAtFarmhouse()
        {
            CurrentDay++;
            TimeOfDayHours = 6.0f;
            FarmerStamina = 100f;
            MainParcel.Tick(18f);
        }

        public void TickWorld(float unscaledDeltaSeconds, float minutesPerRealSecond = 4.0f)
        {
            if (unscaledDeltaSeconds <= 0f)
            {
                return;
            }

            float effectiveDt = unscaledDeltaSeconds * ActiveTimeScale;
            float hoursDelta = (effectiveDt * minutesPerRealSecond) / 60f;
            TimeOfDayHours += hoursDelta;
            while (TimeOfDayHours >= 24f)
            {
                TimeOfDayHours -= 24f;
                CurrentDay++;
            }

            if (Tractor.IsDriverSeated)
            {
                FarmerPosition = Tractor.Position;
            }

            MainParcel.Tick(effectiveDt);
        }

        private void CheckHandsToTractorUnlock()
        {
            int totalEarnedSacks = CarriedGrainSacks + Tractor.TrailerLoadedSacks + DeliveredGranarySacks;
            if (!Tractor.IsUnlocked && totalEarnedSacks >= SacksRequiredToUnlockTractor)
            {
                Tractor.UnlockMechanization();
            }
        }

        private void ConsumeStamina(float amount)
        {
            FarmerStamina = Math.Max(0f, FarmerStamina - amount);
        }
    }
}
