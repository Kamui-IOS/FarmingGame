# Tài liệu kiến trúc dự án FarmingGame

Dưới đây là tổng quan về cấu trúc và các thành phần chính trong kiến trúc của dự án FarmingGame.

## 1. Tổng quan

Dự án FarmingGame được thiết kế với cấu trúc rõ ràng và phân chia hợp lý giữa các thành phần, giúp dễ dàng quản lý và phát triển.

## 2. Cấu trúc thư mục

- **.github**: Chứa các tài nguyên liên quan đến GitHub, bao gồm cấu hình cho agent, hook tùy chỉnh, hướng dẫn và các kỹ năng.
- **app**: Chứa mã nguồn sản phẩm chính của dự án.
- **assets**: Chứa tài nguyên gốc phục vụ cho dự án.
- **design**: Chứa tài liệu thiết kế giao diện và thương hiệu.
- **docs**: Chứa tài liệu dự án, bao gồm thông tin về agent, quyết định, ghi chú, kế hoạch, sản phẩm, phát hành, nghiên cứu, mẫu tài liệu và kiểm thử.
- **scripts**: Chứa các script và công cụ kiểm tra để hỗ trợ phát triển và kiểm thử.

## 3. Kiến trúc dự án Unity 3D trong `app/`

Theo [ADR 0002](../decisions/0002-chuyen-sang-unity-3d-urp-csharp.md), dự án trong `app/` là một Unity 6 (URP Forward+) project kết hợp `.NET` solution để vừa mở trực tiếp trên **Unity Editor (PC/Mac)** vừa chạy kiểm thử tự động trên **Linux Cloud / CI**:

- `app/Assets/_Project/Scripts/Core/` (`FarmingGame.Core.asmdef` — C# `netstandard2.1` thuần, **không** phụ thuộc `UnityEngine`):
  - Mô phỏng đất/bùn/mực nước thủy lợi, sinh trưởng cây lúa 4 giai đoạn, thời gian Ngày-Đêm, trạng thái kho thóc/bánh xe nông cụ, thông số phương tiện cơ giới và lưu/tải JSON.
- `app/Assets/_Project/Scripts/Gameplay/` (`FarmingGame.Gameplay.asmdef`):
  - Điều khiển nhân vật góc nhìn thứ 3 (`CharacterController` + `Animator` Humanoid IK), phát hiện vùng tương tác đồng ruộng và hiệu ứng lội nước/bùn.
- `app/Assets/_Project/Scripts/Camera/`:
  - Hệ thống camera kiểu GTA dùng `Cinemachine 3`: xoay `360°` sau lưng khi đi bộ, camera rượt đuổi theo vận tốc khi lái máy cày, chuyển góc nhìn (`V`).
- `app/Assets/_Project/Scripts/Vehicles/`:
  - Vật lý máy cày/rơ-moóc bằng `WheelCollider`, cơ chế mở cửa lên/xuống xe (`F`) và hạ dàn cày/dàn gặt (`G`) tương tác trực tiếp với lưới ô ruộng ở tầng `Core`.
- `app/Assets/_Project/Scripts/Rendering/`:
  - Điều phối ánh sáng Mặt trời/Bầu trời Ngày-Đêm, `URP Volume` (`PC_Ultra` & `Mobile_High`), GPU Instancing hàng vạn khóm lúa lay động theo gió và shader bùn ướt/mặt nước.
- `app/Assets/_Project/Scripts/UI/`:
  - Radar Minimap góc dưới trái, Bánh xe Nông cụ (`Radial Tool Wheel` làm chậm thời gian) và giao diện cảm ứng thích ứng cho iOS/Android.
- `app/Assets/_Project/Scripts/Editor/`:
  - Công cụ `MacEditorOptimizerAndBootstrapper` tối ưu Editor cho Mac 4GB VRAM và tự dựng cảnh thế giới mở Hộp xám ngay trong Unity Editor chỉ với một thao tác menu.
- `app/DotNet~/` (`FarmingGame.sln` + `FarmingGame.Core.Tests`):
  - Bộ unit/integration test `xUnit` chạy trên `.NET 8+` kiểm chứng toàn bộ `FarmingGame.Core` qua lệnh `./scripts/tasks.sh test` (hậu tố `~` giúp Unity Editor tự bỏ qua thư mục `bin/obj` của `.NET CLI`).

## 4. Nguyên tắc thiết kế

- **Độc lập Engine ở tầng Lõi**: Mọi quy tắc canh tác, thủy lợi, mùa vụ và trạng thái phương tiện nằm trong `FarmingGame.Core` để test 100% bằng `dotnet test` không cần mở giao diện đồ họa.
- **Phân tầng đồ họa (Scalable Rendering)**: Cùng một cảnh thế giới mở nhưng tự động áp dụng `URP Profile` tương ứng cho **PC Ultra** (bóng đổ xa, SSAO, phản chiếu, sương mù thể tích) và **Mobile High** (ASTC, APV, GPU Instancing 60 FPS).
