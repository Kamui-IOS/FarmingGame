using System;

namespace FarmingGame.Core
{
    public sealed class TractorVehicleSimulation
    {
        public const float EnterInteractRadiusMeters = 3.2f;
        public const float PlowImplementHalfWidthMeters = 2.1f;

        public Vec3 Position { get; set; }
        public float HeadingRadians { get; set; }
        public float SpeedMetersPerSec { get; private set; }
        public bool IsUnlocked { get; private set; }
        public bool IsDriverSeated { get; private set; }
        public bool IsPlowLowered { get; private set; }
        public int TrailerLoadedSacks { get; private set; }
        public int TrailerMaxSacks { get; }

        public TractorVehicleSimulation(Vec3 initialParkPosition, bool unlockedInitially = false, int trailerMaxSacks = 24)
        {
            Position = initialParkPosition;
            HeadingRadians = 0f;
            SpeedMetersPerSec = 0f;
            IsUnlocked = unlockedInitially;
            IsDriverSeated = false;
            IsPlowLowered = false;
            TrailerLoadedSacks = 0;
            TrailerMaxSacks = Math.Max(4, trailerMaxSacks);
        }

        public void UnlockMechanization()
        {
            IsUnlocked = true;
        }

        public FarmActionOutcome TryEnterVehicle(Vec3 farmerPosition)
        {
            if (!IsUnlocked)
            {
                return FarmActionOutcome.Fail(
                    "tractor_locked",
                    "Máy cày chưa mở khóa! Hãy thu hoạch lứa thóc đầu tiên bằng tay để nhận chìa khóa máy cày.");
            }

            if (IsDriverSeated)
            {
                return FarmActionOutcome.Fail("already_driving", "Bạn đang ngồi trên buồng lái máy cày.");
            }

            if (farmerPosition.HorizontalDistanceTo(Position) > EnterInteractRadiusMeters)
            {
                return FarmActionOutcome.Fail("too_far_from_tractor", "Hãy lại gần cửa máy cày (<= 3.2m) rồi nhấn F để leo lên lái.");
            }

            IsDriverSeated = true;
            return FarmActionOutcome.Ok("entered_tractor", "Đã nổ máy leo lên buồng lái máy cày! Nhấn G để hạ dàn lưỡi cày.");
        }

        public Vec3 ExitVehicle()
        {
            IsDriverSeated = false;
            SpeedMetersPerSec = 0f;
            IsPlowLowered = false;
            float exitOffsetX = (float)Math.Cos(HeadingRadians) * -1.6f;
            float exitOffsetZ = (float)Math.Sin(HeadingRadians) * 1.6f;
            return new Vec3(Position.X + exitOffsetX, Position.Y, Position.Z + exitOffsetZ);
        }

        public FarmActionOutcome TogglePlowImplement()
        {
            if (!IsDriverSeated)
            {
                return FarmActionOutcome.Fail("not_driving", "Cần ngồi trên buồng lái máy cày để nâng/hạ dàn cày.");
            }

            IsPlowLowered = !IsPlowLowered;
            return IsPlowLowered
                ? FarmActionOutcome.Ok("plow_lowered", "Đã hạ dàn lưỡi cày xuống mặt ruộng (tốc độ tối đa giảm để kéo bùn).")
                : FarmActionOutcome.Ok("plow_raised", "Đã nâng dàn lưỡi cày lên để chạy nhanh trên đường đê.");
        }

        public int StepDrivingAndPlow(
            float throttleInput,
            float steerInput,
            float deltaSeconds,
            PaddyParcelSimulation parcel)
        {
            if (!IsDriverSeated || deltaSeconds <= 0f)
            {
                return 0;
            }

            float clampedThrottle = Clamp(throttleInput, -1f, 1f);
            float clampedSteer = Clamp(steerInput, -1f, 1f);

            // Đang hạ lưỡi cày trong ruộng bùn thì máy kéo chạy đầm và chậm hơn chạy trên đường đê
            float maxForwardSpeed = IsPlowLowered ? 4.8f : 11.5f;
            float targetSpeed = clampedThrottle * (clampedThrottle >= 0f ? maxForwardSpeed : 4.0f);
            SpeedMetersPerSec = MoveTowards(SpeedMetersPerSec, targetSpeed, 9.5f * deltaSeconds);

            if (Math.Abs(SpeedMetersPerSec) > 0.1f)
            {
                float turnRate = 1.45f * (SpeedMetersPerSec >= 0f ? 1f : -1f);
                HeadingRadians += clampedSteer * turnRate * deltaSeconds;
            }

            float nextX = Position.X + (float)Math.Sin(HeadingRadians) * SpeedMetersPerSec * deltaSeconds;
            float nextZ = Position.Z + (float)Math.Cos(HeadingRadians) * SpeedMetersPerSec * deltaSeconds;
            Position = new Vec3(nextX, Position.Y, nextZ);

            if (parcel == null)
            {
                return 0;
            }

            // Bánh máy cày lăn vào ô ruộng nào đều để lại vết lốp lún trên bùn
            if (parcel.TryWorldToCell(Position, out int wheelRow, out int wheelCol))
            {
                parcel.ApplyFootstepOrTireTrack(wheelRow, wheelCol, 0.45f);
            }

            if (!IsPlowLowered)
            {
                return 0;
            }

            // Lưỡi cày gắn phía sau đuôi máy kéo 1.8m
            Vec3 plowWorldPos = new Vec3(
                Position.X - (float)Math.Sin(HeadingRadians) * 1.8f,
                Position.Y,
                Position.Z - (float)Math.Cos(HeadingRadians) * 1.8f);

            return parcel.PlowRadiusWithTractor(plowWorldPos, PlowImplementHalfWidthMeters);
        }

        public int LoadGrainSacks(int count)
        {
            if (count <= 0)
            {
                return 0;
            }

            int space = TrailerMaxSacks - TrailerLoadedSacks;
            int added = Math.Min(space, count);
            TrailerLoadedSacks += added;
            return added;
        }

        public int UnloadAllSacksAtDepot()
        {
            int delivered = TrailerLoadedSacks;
            TrailerLoadedSacks = 0;
            return delivered;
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
