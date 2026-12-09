# Tài liệu kiểm thử

Tài liệu này mô tả quy trình và phương pháp kiểm thử cho dự án FarmingGame. 

## Mục tiêu kiểm thử

- Đảm bảo mã nguồn hoạt động đúng như mong đợi.
- Phát hiện và sửa lỗi trước khi phát hành sản phẩm.

## Các loại kiểm thử

1. **Kiểm thử đơn vị (Unit Testing)**: Kiểm tra từng phần nhỏ của mã nguồn để đảm bảo chúng hoạt động đúng.
2. **Kiểm thử tích hợp (Integration Testing)**: Kiểm tra sự tương tác giữa các module khác nhau.
3. **Kiểm thử hệ thống (System Testing)**: Kiểm tra toàn bộ hệ thống để đảm bảo nó đáp ứng yêu cầu.
4. **Kiểm thử chấp nhận (Acceptance Testing)**: Đảm bảo sản phẩm đáp ứng yêu cầu của người dùng cuối.

## Công cụ và Lệnh kiểm thử

- **Unit & Integration Test tầng Lõi (`FarmingGame.Core`)**: Dùng **xUnit** trên **.NET SDK** (`app/DotNet~/`) để kiểm thử tự động toàn bộ quy tắc đất, thủy lợi, sinh trưởng lúa, phương tiện máy cày và cấu hình phần cứng mà không cần bật giao diện đồ họa Unity Editor.
- **PlayMode / EditMode Test trên máy cá nhân**: Dùng **Unity Test Framework** trực tiếp trong Unity 6 Editor cho va chạm vật lý `WheelCollider`, `Cinemachine` và UI.
- **Lệnh chạy chuẩn từ thư mục gốc**:
  - `./scripts/tasks.sh test` — chạy bộ kiểm thử tự động tầng lõi.
  - `./scripts/tasks.sh lint` — kiểm tra cấu trúc dự án (`node scripts/check-structure.cjs`) và biên dịch C# nghiêm ngặt (`-warnaserror`).
  - `./scripts/tasks.sh build` — kiểm tra biên dịch toàn bộ solution C#.

## Quy trình kiểm thử

1. Mọi quy tắc canh tác, thủy lợi, thời gian và thông số phương tiện mới phải đặt ở `FarmingGame.Core` và có bài test tương ứng trong `app/DotNet~/FarmingGame.Core.Tests/`.
2. Khi sửa lỗi, tuân thủ quy trình ghi nguyên nhân gốc và viết test tái hiện lỗi trước khi sửa.
3. Đảm bảo `./scripts/tasks.sh lint` và `./scripts/tasks.sh test` đều đạt `0` lỗi trước khi chốt phiên.

## Tài liệu liên quan

- [Kiến trúc dự án Unity 3D trong `app/`](../architecture/README.md)
- [Kế hoạch Thế giới Mở 3D Tả thực kiểu GTA trên Unity 6 URP](../plans/2026-12-09-ke-hoach-3d-the-gioi-mo-unity.md)
