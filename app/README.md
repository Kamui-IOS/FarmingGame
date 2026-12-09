# Mã nguồn sản phẩm — FarmingGame (Unity 6 URP & C# Core)

Thư mục `app/` là gốc dự án **Unity 6 (URP Forward+)** kết hợp `.NET` solution theo [ADR 0002](../docs/decisions/0002-chuyen-sang-unity-3d-urp-csharp.md) và kiến trúc tại [docs/architecture/README.md](../docs/architecture/README.md).

## Cấu trúc chính

- `Assets/_Project/Scripts/Core/` (`FarmingGame.Core.asmdef`): Lõi mô phỏng C# thuần (`noEngineReferences: true`) cho ruộng lúa nước, bùn PBR, vết lún bánh xe/bước chân, cống thủy lợi, chu kỳ Ngày-Đêm, Bánh xe Nông cụ làm chậm thời gian và cơ giới hóa Máy cày + Rơ-moóc.
- `Assets/_Project/Scripts/Runtime/` (`FarmingGame.Runtime.asmdef`): Cầu nối Unity 6 (`WorldSimulationBridge`) áp dụng cấu hình `MacDevBalanced` (an toàn cho `4 GB VRAM`) và điều khiển ánh sáng Mặt trời 24h.
- `Assets/_Project/Scripts/Editor/` (`FarmingGame.Editor.asmdef`): Menu công cụ Unity Editor tối ưu cho MacBook Pro Intel (`Radeon Pro 560X 4GB`) và dựng tự động cảnh 3D thế giới mở Hộp xám chỉ với 1 cú nhấp chuột.
- `Packages/manifest.json` & `ProjectSettings/`: Khai báo gói `URP`, `Cinemachine 3`, `Input System`, `Vehicles` của Unity 6 LTS.
- `DotNet~/`: Solution `.NET` độc lập (`FarmingGame.sln` + bộ kiểm thử `xUnit` trên `.NET 8`). Hậu tố `~` giúp Unity Editor tự động bỏ qua thư mục `bin/obj` của CLI để không xung đột DLL.

## Cách mở trên máy Mac của bạn

1. Mở thư mục `app/` trong **Unity 6 LTS (bản Intel x86_64)**.
2. Trên thanh menu trên cùng của Unity Editor, bấm:
   - `FarmingGame -> 1. Toi uu Editor cho Mac 2018 (Radeon 560X 4GB)`
   - `FarmingGame -> 2. Dung Canh 3D Open-World Greybox (GTA Camera)`

## Lệnh kiểm thử từ thư mục gốc dự án

- `./scripts/tasks.sh setup`: Khôi phục gói NuGet cho solution kiểm thử `.NET`.
- `./scripts/tasks.sh test`: Chạy bộ kiểm thử tự động `xUnit` cho `FarmingGame.Core`.
- `./scripts/tasks.sh lint`: Kiểm tra cấu trúc dự án và biên dịch C# nghiêm ngặt (`-warnaserror`).
- `./scripts/tasks.sh build`: Biên dịch bản Release của tầng lõi C#.
- `./scripts/tasks.sh run`: Mở nhanh dự án trong Unity Editor trên macOS (nếu đã cài).
