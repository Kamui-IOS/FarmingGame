# 0002: Chuyển sang Unity 3D (URP Forward+ / C#) cho đồ họa Thế giới mở kiểu GTA

- **Ngày**: 2026-12-09
- **Trạng thái**: Đã chấp thuận (thay thế [ADR 0001](0001-chon-typescript-vite-threejs.md))

## Bối cảnh

Sau khi trải nghiệm bản mẫu Web 3D low-poly góc nhìn từ trên xuống ([ADR 0001](0001-chon-typescript-vite-threejs.md)), định hướng hình ảnh và cảm giác chơi của **FarmingGame** được nâng cấp rõ rệt:
- Cần trải nghiệm **3D thế giới mở góc nhìn thứ 3 xoay 360° kiểu GTA 5 / GTA 6**: tầm nhìn xa tới đường chân trời, bầu trời khí quyển ngày-đêm và vật liệu PBR tả thực (bùn ướt, mặt nước phản chiếu, hàng vạn cây lúa lay động theo gió).
- Hỗ trợ nhân vật 3D có xương hoạt ảnh (Humanoid) kết hợp mở cửa leo lên cầm lái máy cày, xe nông nghiệp.
- Nền tảng mục tiêu: **PC** (đồ họa chất lượng cao) và **Mobile iOS/Android** (tối ưu mượt 60 FPS), người phát triển sẵn sàng mở **Unity Editor** trên máy cá nhân.

## Quyết định

Chuyển nền tảng công nghệ của `app/` sang **Unity 6 (Universal Render Pipeline — URP Forward+) và C#**:
- **Engine & Đồ họa**: Unity 6 LTS với **URP Forward+**, phân tách 2 cấu hình chất lượng (Quality Tiers):
  - `PC Ultra`: PBR 2K–4K, Cascaded Shadows tầm xa, SSAO, Screen-Space Reflections, Volumetric Fog, ACES Filmic Tone Mapping, GPU Resident Drawer cho đồng lúa dày đặc.
  - `Mobile High (iOS Metal / Android Vulkan)`: Nén texture ASTC, Adaptive Probe Volumes (APV), GPU Instancing cho cây lúa, Dynamic Resolution giữ ổn định 60 FPS.
- **Camera & Điều khiển**: Unity `Cinemachine 3` (camera góc nhìn thứ 3 sau lưng & camera rượt đuổi khi lái máy cày) + `Input System` (Bàn phím/Chuột, Tay cầm, Cảm ứng đa điểm).
- **Kiến trúc C# kiểm thử kép (Unity Editor + Cloud `.NET CLI`)**:
  - Tách phần lõi mô phỏng sang assembly thuần C# `FarmingGame.Core` (`netstandard2.1`, không phụ thuộc `UnityEngine`) kèm bộ test `xUnit` trên `.NET 8` ở `app/Tests~/` để chạy `dotnet build` / `dotnet test` ngay trên Linux Cloud và CI.

## Lý do / Phương án đã cân nhắc

1. **Unity 6 URP Forward+ & C# (Được chọn)**:
   - Đáp ứng đồng thời đồ họa PBR tả thực góc nhìn thứ 3 kiểu GTA trên PC và khả năng xuất bản gốc mượt mà lên **iOS/Android** (điểm mà HDRP không hỗ trợ).
   - Hệ sinh thái mạnh cho thế giới mở vừa và lớn: Unity Terrain, Cinemachine 3, WheelCollider cho xe cơ giới nông nghiệp, Shader Graph cho bùn/nước/lúa gió.
2. **Unity HDRP**:
   - Đẹp trên PC/Console nhưng **không hỗ trợ iOS/Android**, trái với mục tiêu đa nền tảng PC & Mobile của dự án.
3. **Unreal Engine 5**:
   - Đỉnh cao đồ họa PC AAA (Lumen/Nanite) nhưng bản build di động rất nặng và yêu cầu phần cứng máy phát triển khắt khe hơn nhiều so với Unity URP.
4. **Three.js / WebGL ([ADR 0001](0001-chon-typescript-vite-threejs.md))**:
   - Tiện xem nhanh trên trình duyệt nhưng bị giới hạn băng thông tài nguyên 3D, đổ bóng tầm xa, vật lý phương tiện và mật độ cây cỏ tả thực kiểu GTA.

## Hệ quả

- **Tích cực**: Mở khóa hoàn toàn chất lượng hiển thị 3D tả thực, góc nhìn thứ 3 điện ảnh, vật lý lái máy cày và khả năng phát hành thương mại lên App Store, Google Play và PC (Steam).
- **Đánh đổi & Biện pháp**: Môi trường Linux Cloud không chạy giao diện đồ họa Unity Editor; khắc phục bằng cách kiểm thử tự động toàn bộ C# Core qua `.NET SDK` trên cloud và cung cấp script `Editor/OpenWorldSceneBootstrapper.cs` để dựng cảnh 3D tự động khi mở Unity Editor trên máy cá nhân.
