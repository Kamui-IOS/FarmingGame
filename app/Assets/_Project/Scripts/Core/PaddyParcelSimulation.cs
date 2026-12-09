using System;

namespace FarmingGame.Core
{
    [Serializable]
    public sealed class PaddyCellState
    {
        public int Row { get; }
        public int Col { get; }
        public Vec3 WorldCenter { get; }
        public SoilSurfaceState Soil { get; set; }
        public float WaterLevelPercent { get; set; }
        public float MudWetnessPbr { get; set; }
        public float DeformationRutDepth { get; set; }
        public RiceGrowthStage CropStage { get; set; }
        public float GrowthPercent { get; set; }
        public bool HasWeeds { get; set; }
        public bool WellMaintainedBonus { get; set; }

        public PaddyCellState(int row, int col, Vec3 worldCenter)
        {
            Row = row;
            Col = col;
            WorldCenter = worldCenter;
            Soil = SoilSurfaceState.DryFallow;
            WaterLevelPercent = 0f;
            MudWetnessPbr = 0.1f;
            DeformationRutDepth = 0f;
            CropStage = RiceGrowthStage.None;
            GrowthPercent = 0f;
            HasWeeds = false;
            WellMaintainedBonus = true;
        }
    }

    public sealed class PaddyParcelSimulation
    {
        private readonly PaddyCellState[,] _grid;
        private uint _rngState;
        private float _weedTimerSeconds;

        public int Rows { get; }
        public int Cols { get; }
        public float CellSizeMeters { get; }
        public Vec3 OriginWorld { get; }
        public bool IsSluiceGateOpen { get; private set; }

        public PaddyParcelSimulation(
            int rows,
            int cols,
            float cellSizeMeters,
            Vec3 originWorld,
            uint seed = 20261209u)
        {
            if (rows <= 0) throw new ArgumentOutOfRangeException(nameof(rows));
            if (cols <= 0) throw new ArgumentOutOfRangeException(nameof(cols));
            if (cellSizeMeters <= 0.25f) throw new ArgumentOutOfRangeException(nameof(cellSizeMeters));

            Rows = rows;
            Cols = cols;
            CellSizeMeters = cellSizeMeters;
            OriginWorld = originWorld;
            _rngState = seed == 0 ? 1u : seed;
            _grid = new PaddyCellState[rows, cols];

            for (int r = 0; r < rows; r++)
            {
                for (int c = 0; c < cols; c++)
                {
                    float wx = originWorld.X + (c + 0.5f) * cellSizeMeters;
                    float wz = originWorld.Z + (r + 0.5f) * cellSizeMeters;
                    _grid[r, c] = new PaddyCellState(r, c, new Vec3(wx, originWorld.Y, wz));
                }
            }
        }

        public PaddyCellState GetCell(int row, int col)
        {
            return _grid[row, col];
        }

        public bool TryWorldToCell(Vec3 worldPos, out int row, out int col)
        {
            col = (int)Math.Floor((worldPos.X - OriginWorld.X) / CellSizeMeters);
            row = (int)Math.Floor((worldPos.Z - OriginWorld.Z) / CellSizeMeters);

            if (row < 0 || row >= Rows || col < 0 || col >= Cols)
            {
                row = -1;
                col = -1;
                return false;
            }

            return true;
        }

        public void SetSluiceGate(bool open)
        {
            IsSluiceGateOpen = open;
        }

        public void ApplyFootstepOrTireTrack(int row, int col, float weightFactor)
        {
            PaddyCellState cell = _grid[row, col];
            float mudSoftness = 0.25f + cell.MudWetnessPbr * 0.75f;
            cell.DeformationRutDepth = Clamp(
                cell.DeformationRutDepth + weightFactor * mudSoftness,
                0f,
                1f);
        }

        public FarmActionOutcome PlowCellManual(int row, int col)
        {
            PaddyCellState cell = _grid[row, col];
            if (cell.CropStage != RiceGrowthStage.None)
            {
                return FarmActionOutcome.Fail("crop_present", "Ô ruộng đang có lúa sinh trưởng, không thể cuốc lật đất.");
            }

            if (cell.Soil == SoilSurfaceState.PlowedFurrows)
            {
                return FarmActionOutcome.Fail("already_plowed", "Đất ô này đã cày thành luống tơi xốp.");
            }

            cell.Soil = SoilSurfaceState.PlowedFurrows;
            cell.HasWeeds = false;
            ApplyFootstepOrTireTrack(row, col, 0.22f);
            return FarmActionOutcome.Ok("plowed_manual", "Đã xới luống đất phù sa tơi xốp.");
        }

        public int PlowRadiusWithTractor(Vec3 implementWorldPos, float implementHalfWidthMeters)
        {
            int plowedCount = 0;
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    PaddyCellState cell = _grid[r, c];
                    if (cell.WorldCenter.HorizontalDistanceTo(implementWorldPos) <= implementHalfWidthMeters)
                    {
                        ApplyFootstepOrTireTrack(r, c, 0.65f);
                        if (cell.CropStage == RiceGrowthStage.None && cell.Soil != SoilSurfaceState.PlowedFurrows)
                        {
                            cell.Soil = SoilSurfaceState.PlowedFurrows;
                            cell.HasWeeds = false;
                            plowedCount++;
                        }
                    }
                }
            }

            return plowedCount;
        }

        public FarmActionOutcome TransplantSeedling(int row, int col)
        {
            PaddyCellState cell = _grid[row, col];
            if (cell.CropStage != RiceGrowthStage.None)
            {
                return FarmActionOutcome.Fail("already_planted", "Ô ruộng này đã có cây lúa.");
            }

            if (cell.Soil != SoilSurfaceState.PlowedFurrows)
            {
                return FarmActionOutcome.Fail("not_plowed", "Cần cày đất (cuốc tay hoặc lái máy cày) trước khi cấy mạ.");
            }

            if (cell.WaterLevelPercent < 25f)
            {
                return FarmActionOutcome.Fail("insufficient_water", "Ruộng chưa đủ nước ngập bùn (>=25%). Hãy mở van cống mương thủy lợi trước.");
            }

            cell.CropStage = RiceGrowthStage.Seedling;
            cell.GrowthPercent = 0f;
            cell.WellMaintainedBonus = true;
            ApplyFootstepOrTireTrack(row, col, 0.18f);
            return FarmActionOutcome.Ok("planted", "Đã cấy khóm mạ non thẳng hàng xuống lớp bùn ướt.");
        }

        public FarmActionOutcome RemoveWeeds(int row, int col)
        {
            PaddyCellState cell = _grid[row, col];
            if (!cell.HasWeeds)
            {
                return FarmActionOutcome.Fail("no_weeds", "Ô ruộng đang sạch cỏ dại.");
            }

            cell.HasWeeds = false;
            ApplyFootstepOrTireTrack(row, col, 0.15f);
            return FarmActionOutcome.Ok("weeded", "Đã nhổ sạch cỏ dại, lúa đón nắng phát triển tối đa.");
        }

        public FarmActionOutcome HarvestCell(int row, int col, out int grainSacksYielded)
        {
            grainSacksYielded = 0;
            PaddyCellState cell = _grid[row, col];
            if (cell.CropStage == RiceGrowthStage.None)
            {
                return FarmActionOutcome.Fail("no_crop", "Ô ruộng chưa có lúa để gặt.");
            }

            if (cell.CropStage != RiceGrowthStage.RipeGolden)
            {
                return FarmActionOutcome.Fail("not_ripe", "Lúa còn xanh, cần chăm tới khi chín vàng trĩu bông.");
            }

            grainSacksYielded = cell.WellMaintainedBonus && !cell.HasWeeds ? 2 : 1;
            cell.CropStage = RiceGrowthStage.None;
            cell.GrowthPercent = 0f;
            cell.HasWeeds = false;
            cell.Soil = SoilSurfaceState.Stubble;
            ApplyFootstepOrTireTrack(row, col, 0.25f);

            return FarmActionOutcome.Ok(
                "harvested",
                $"Đã gặt xong ô lúa chín, đóng được +{grainSacksYielded} bao thóc vàng!",
                1);
        }

        public void Tick(float deltaSeconds)
        {
            if (deltaSeconds <= 0f)
            {
                return;
            }

            _weedTimerSeconds += deltaSeconds;
            bool checkWeedsNow = false;
            if (_weedTimerSeconds >= 10f)
            {
                _weedTimerSeconds -= 10f;
                checkWeedsNow = true;
            }

            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    PaddyCellState cell = _grid[r, c];

                    // 1. Thủy lợi: Mở cống kênh dẫn nước ngập dần từ mép kênh (cột 0 -> cột cuối)
                    if (IsSluiceGateOpen)
                    {
                        float distanceDelayFactor = 1f - (c / (float)Math.Max(1, Cols)) * 0.35f;
                        float inflowRate = 16f * distanceDelayFactor;
                        cell.WaterLevelPercent = Clamp(cell.WaterLevelPercent + inflowRate * deltaSeconds, 0f, 100f);
                    }
                    else
                    {
                        float evaporation = cell.CropStage != RiceGrowthStage.None ? 0.9f : 0.6f;
                        cell.WaterLevelPercent = Clamp(cell.WaterLevelPercent - evaporation * deltaSeconds, 0f, 100f);
                    }

                    // 2. Độ bóng bùn ướt PBR phản hồi theo lượng nước thực
                    float targetWetness = cell.WaterLevelPercent > 5f
                        ? Clamp(0.35f + (cell.WaterLevelPercent / 100f) * 0.65f, 0.1f, 1f)
                        : 0.12f;
                    cell.MudWetnessPbr = MoveTowards(cell.MudWetnessPbr, targetWetness, deltaSeconds * 0.5f);

                    // Bùn tự san phẳng rất chậm khi ngập đầy nước
                    if (cell.WaterLevelPercent > 60f && cell.DeformationRutDepth > 0f)
                    {
                        cell.DeformationRutDepth = Math.Max(0f, cell.DeformationRutDepth - deltaSeconds * 0.01f);
                    }

                    // 3. Sinh trưởng 4 cấp độ của khóm lúa 3D
                    if (cell.CropStage != RiceGrowthStage.None && cell.CropStage != RiceGrowthStage.RipeGolden)
                    {
                        if (cell.WaterLevelPercent <= 0.5f)
                        {
                            cell.WellMaintainedBonus = false;
                        }
                        else
                        {
                            float waterFactor = cell.WaterLevelPercent >= 35f ? 1.15f : 0.85f;
                            float weedFactor = cell.HasWeeds ? 0.4f : 1.0f;
                            float baseGrowthPerSec = 2.8f;
                            cell.GrowthPercent = Clamp(
                                cell.GrowthPercent + baseGrowthPerSec * waterFactor * weedFactor * deltaSeconds,
                                0f,
                                100f);
                            cell.CropStage = StageFromPercent(cell.GrowthPercent);

                            if (cell.CropStage == RiceGrowthStage.RipeGolden)
                            {
                                cell.HasWeeds = false;
                            }
                        }

                        if (checkWeedsNow && !cell.HasWeeds && cell.CropStage != RiceGrowthStage.RipeGolden)
                        {
                            if (NextRandom01() < 0.12f)
                            {
                                cell.HasWeeds = true;
                            }
                        }
                    }
                }
            }
        }

        public int CountActiveRiceClumps(int clumpsPerPlantedCell = 16)
        {
            int plantedCells = 0;
            for (int r = 0; r < Rows; r++)
            {
                for (int c = 0; c < Cols; c++)
                {
                    if (_grid[r, c].CropStage != RiceGrowthStage.None)
                    {
                        plantedCells++;
                    }
                }
            }

            return plantedCells * Math.Max(1, clumpsPerPlantedCell);
        }

        public static RiceGrowthStage StageFromPercent(float percent)
        {
            if (percent >= 100f) return RiceGrowthStage.RipeGolden;
            if (percent >= 67f) return RiceGrowthStage.Heading;
            if (percent >= 34f) return RiceGrowthStage.Tillering;
            return RiceGrowthStage.Seedling;
        }

        private float NextRandom01()
        {
            _rngState = _rngState * 1664525u + 1013904223u;
            return (_rngState & 0x00FFFFFFu) / (float)0x01000000u;
        }

        private static float Clamp(float value, float min, float max)
        {
            if (value < min) return min;
            if (value > max) return max;
            return value;
        }

        private static float MoveTowards(float current, float target, float maxDelta)
        {
            if (Math.Abs(target - current) <= maxDelta)
            {
                return target;
            }

            return current + Math.Sign(target - current) * maxDelta;
        }
    }
}
