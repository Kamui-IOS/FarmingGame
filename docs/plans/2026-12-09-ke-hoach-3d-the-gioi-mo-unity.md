# Kế hoạch Thế giới Mở 3D Tả thực kiểu GTA trên Unity 6 URP (2026-12-09)

## Mục tiêu

Tái cấu trúc và xây dựng **FarmingGame** trên **Unity 6 (URP Forward+ / C#)** theo [ADR 0002](../decisions/0002-chuyen-sang-unity-3d-urp-csharp.md) nhằm mang lại trải nghiệm **3D góc nhìn thứ 3 xoay 360° kiểu GTA 5 / GTA 6**.
Người chơi tự do đi bộ, sử dụng nông cụ hoặc lái máy cày trên vùng đồng quê Việt Nam tả thực (`500m × 500m`) với hiệu năng tối ưu cho cả **PC** và **Mobile (iOS/Android)** theo thiết kế tại [design/dong-ruong-lua-nuoc.md](../../design/dong-ruong-lua-nuoc.md).

## Phạm vi

### Trong phạm vi (Bản Vertical Slice Thế giới mở 3D đầu tiên)
- **Khung dự án Unity 6 + `.NET` Core**: Thiết lập cấu trúc `app/` chuẩn Unity 6 URP (`Assets/_Project/`, `Packages/manifest.json`, `ProjectSettings/`) đi kèm `FarmingGame.sln` và `Tests~/` để kiểm thử C# tự động qua `scripts/tasks.sh`.
- **Thế giới mở & Ánh sáng PBR**: Địa hình thung lũng đồng lúa `500m × 500m` (`Unity Terrain`), kênh thủy lợi có cống dẫn nước, đường đê, sân nông trại, chu kỳ Ngày-Đêm kèm 2 cấu hình `URP Volume` (`PC_Ultra` & `Mobile_High`).
- **Camera & Nhân vật kiểu GTA**: Nhân vật 3D Humanoid góc nhìn thứ 3 (`Cinemachine 3` xoay `360°`), đi bộ, chạy nước rút, lội ruộng bùn và mở **Bánh xe Nông cụ (`Radial Tool Wheel`)** làm chậm thời gian.
- **Canh tác Lúa nước 3D Tả thực**: Lưới thửa ruộng PBR (đất khô -> luống bùn cày ướt -> ngập nước phản chiếu), hàng vạn khóm lúa `GPU Instanced` lay động theo gió qua 4 cấp sinh trưởng, gặt lúa đóng bao thóc.
- **Cơ giới hóa Đồng ruộng**: Lên/xuống **Máy cày 4 bánh + Rơ-moóc** (`F`), vật lý `WheelCollider` vượt bùn, hạ dàn cày (`G`) lật đất diện rộng và chở bao thóc về kho/trạm thu mua.
- **Giao diện & Công cụ Editor**: Radar Minimap xoay góc dưới trái, điều khiển cảm ứng tự đổi chế độ `Đi bộ / Lái xe` cho iOS/Android, và script `OpenWorldSceneBootstrapper` tự dựng cảnh mẫu trong Unity Editor.

### Ngoài phạm vi (Giai đoạn mở rộng tiếp theo)
- Hệ thống giao thông NPC dày đặc trên quốc lộ, cốt truyện nhiệm vụ nhiều chương và hội thoại lồng tiếng.
- Chế độ chơi mạng nhiều người (Co-op / Multiplayer).
- Bản đồ liên xã nhiều km² dùng `Addressables` streaming đa vùng.

## Lịch trình

1. **Giai đoạn 1 — Khởi tạo Khung Unity 6 URP & Lõi Mô phỏng C# (`FarmingGame.Core`)**:
   - Dọn bản mẫu Web cũ trong `app/` (sau khi duyệt), tạo cấu trúc Unity 6 URP, `Packages/manifest.json`, `.gitignore` chuẩn Unity và cấu hình `scripts/tasks.sh` chạy `.NET 8` (`dotnet build`, `dotnet test`, `dotnet format`).
   - Xây dựng hoàn chỉnh tầng `FarmingGame.Core` (mô phỏng đất/bùn/thủy lợi, 4 giai đoạn lúa, thời gian Ngày-Đêm, kho nông cụ, trạng thái máy cày & rơ-moóc, lưu/tải JSON) kèm bộ test `xUnit`.
2. **Giai đoạn 2 — Nhân vật Góc nhìn thứ 3, Camera `Cinemachine 360°` & Thế giới Ngày-Đêm**:
   - Viết bộ điều khiển `ThirdPersonFarmerController`, `GtaCameraRigController` (On-Foot & Vehicle Chase), `DayNightAtmosphereController` và cấu hình 2 profile đồ họa `PC_Ultra` / `Mobile_High`.
3. **Giai đoạn 3 — Thửa ruộng PBR, Thủy lợi & Đồng lúa GPU Instancing**:
   - Viết `PaddyParcelRenderer` (cập nhật độ ướt bùn PBR, mặt nước dâng khi mở cống, vẽ hàng vạn khóm lúa `Graphics.RenderMeshInstanced` lay động theo gió) và tích hợp thao tác 5 nông cụ.
4. **Giai đoạn 4 — Vật lý Máy cày Kiểu GTA, Radar Minimap, Mobile Touch & Editor Bootstrapper**:
   - Viết `TractorVehicleController` (`WheelCollider`, lên/xuống xe `F`, hạ lưỡi cày `G`, chất bao thóc lên rơ-moóc), `RadarMinimapUI`, `RadialToolWheelUI`, điều khiển cảm ứng iOS/Android và menu `FarmingGame -> Bootstrap Open-World MVP Scene`.

## Tài nguyên

- **Công nghệ**: Unity 6 LTS (`6000.0+`), Universal Render Pipeline (`com.unity.render-pipelines.universal`), `com.unity.cinemachine` (v3), `com.unity.inputsystem`, C# / `.NET 8 SDK` + `xUnit`.
- **Môi trường phối hợp**:
  - **Cloud / CLI**: Biên dịch, kiểm tra chuẩn code C# và chạy toàn bộ unit/integration test của `FarmingGame.Core` qua `./scripts/tasks.sh`.
  - **Máy cá nhân (PC/Mac)**: Mở thư mục `app/` bằng Unity Hub (Unity 6 LTS), chạy menu `FarmingGame -> Bootstrap Open-World MVP Scene` để dựng cảnh 3D, tinh chỉnh asset PBR và build bản chạy cho PC / iOS / Android.

## Rủi ro

- **Chênh lệch hiệu năng đồ họa giữa PC và iOS/Android**: Giảm thiểu bằng cách dùng `URP Forward+` thay vì HDRP, dùng `GPU Instancing` + `LOD Group` 3 cấp cho cây lúa và tách riêng 2 `URP Asset` (`PC_Ultra` vs `Mobile_High`).
- **Lỗi biên dịch kịch bản Unity khi viết code ngoài Editor**: Giảm thiểu bằng cách giữ logic phức tạp trong `FarmingGame.Core` (được biên dịch kiểm tra tức thì bởi `dotnet build`) và giữ lớp `MonoBehaviour` mỏng, rõ ràng, đúng chuẩn API Unity 6.
- **Vật lý máy cày bị lật hoặc kẹt ở bờ ruộng**: Hạ thấp trọng tâm `Rigidbody.centerOfMass` của máy kéo và bo vát collider bờ ruộng tự nhiên.

## Đánh giá

- `node scripts/check-structure.cjs`, `./scripts/tasks.sh lint`, `./scripts/tasks.sh test` và `./scripts/tasks.sh build` chạy xanh (`exit 0`) với bộ test `xUnit` bao phủ toàn bộ chu trình ruộng lúa, cống thủy lợi và cơ giới hóa.
- Mở thư mục `app/` trong Unity 6 Editor không phát sinh lỗi compile C#, chạy công cụ Bootstrap tạo ra cảnh thế giới mở hoàn chỉnh.
- Trải nghiệm trong cảnh đạt chuẩn góc nhìn thứ 3 `360°` kiểu GTA: đi bộ, mở bánh xe nông cụ, leo lên lái máy cày lật đất, mở cống dẫn nước, cấy lúa, thấy đồng lúa vàng rực lay động dưới nắng và gặt chở về kho đạt 60 FPS.
