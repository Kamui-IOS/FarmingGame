# 0001: Chọn TypeScript, Vite và Three.js cho nền tảng game 3D Low-poly

- **Ngày**: 2026-12-09
- **Trạng thái**: Đã thay thế bởi [ADR 0002](0002-chuyen-sang-unity-3d-urp-csharp.md)

## Bối cảnh

Dự án **FarmingGame** hướng tới trải nghiệm mô phỏng công việc đồng ruộng lúa nước Việt Nam trên bản đồ mở (open map) với phong cách đồ họa 3D low-poly góc nhìn từ trên xuống (top-down nghiêng).

Nhóm phát triển cần một bộ công nghệ đáp ứng đồng thời các yêu cầu:
- Chạy và chơi thử tức thì trên trình duyệt Web (máy tính và cảm ứng di động), dễ đóng gói sang ứng dụng iOS/Android về sau (qua Capacitor/WebView gốc).
- Tách bạch rõ ràng giữa logic mô phỏng đồng ruộng (có thể kiểm thử tự động nhanh không cần GPU) và tầng hiển thị 3D.
- Khởi tạo, build, lint, test tự động hoàn toàn qua CLI trong môi trường Linux cloud (`scripts/tasks.sh`).

## Quyết định

Chốt bộ công nghệ cốt lõi cho mã nguồn trong `app/`:
- **Ngôn ngữ**: TypeScript (strict mode).
- **Engine / Hiển thị 3D**: Three.js (WebGL, phong cách 3D low-poly dựng hình thủ tục kết hợp tài nguyên nhẹ).
- **Công cụ build & dev server**: Vite.
- **Giao diện HUD**: HTML5 + Vanilla CSS (không dùng CSS framework nặng).
- **Kiểm thử & Chất lượng mã**: Vitest cho unit/integration test của hệ thống mô phỏng; ESLint + TypeScript compiler (`tsc --noEmit`) cho lint.

## Lý do / Phương án đã cân nhắc

1. **TypeScript + Vite + Three.js (Được chọn)**:
   - Hiển thị không gian đồng ruộng 3D low-poly (mặt nước ruộng lúa, bờ đê, ánh sáng theo giờ trong ngày, độ cao địa hình) trực quan hơn 2D thuần.
   - Thời gian khởi động dev server và chạy Vitest dưới vài giây, thuận tiện cho quy trình kiểm thử liên tục.
   - Hỗ trợ sẵn cả bàn phím/chuột lẫn điều khiển chạm, dễ bọc sang iOS/Android bằng Capacitor khi lên bản phát hành.
2. **TypeScript + Vite + Phaser 3**:
   - Nhẹ và mạnh cho 2D tilemap, nhưng hạn chế khi muốn thể hiện chiều sâu không gian 3D low-poly, bóng đổ mặt trời và mặt nước ruộng bậc/mương tiêu.
3. **Flutter + Flame**:
   - Tốt cho ứng dụng di động 2D gốc, nhưng khả năng dựng cảnh 3D low-poly chưa chín muồi bằng Three.js.
4. **Godot 4 (GDScript)**:
   - Engine 3D hoàn chỉnh nhưng phụ thuộc nhiều vào trình biên tập đồ họa desktop, khó xem trước trực tiếp và kiểm thử nhanh trong môi trường cloud devbox.

## Hệ quả

- **Tích cực**: Có thể dựng ngay lát cắt dọc (vertical slice) 3D đồng ruộng lúa nước chơi được trên Web, có bộ unit test tự động cho máy trạng thái ruộng lúa.
- **Đánh đổi & Biện pháp**: Three.js là thư viện đồ họa thay vì game engine đóng gói sẵn vật lý/UI, do đó dự án phải tự tổ chức kiến trúc tách lớp (`core/`, `scene/`, `input/`, `ui/`) như quy định tại [docs/architecture/README.md](../architecture/README.md).
