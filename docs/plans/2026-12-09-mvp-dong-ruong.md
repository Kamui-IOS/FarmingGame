# Kế hoạch MVP: Lát cắt Đồng ruộng Lúa nước trên Map mở 3D (2026-12-09)

## Mục tiêu

Xây dựng bản MVP đầu tiên chơi được trọn vẹn trên trình duyệt (máy tính và cảm ứng di động) theo bộ công nghệ tại [ADR 0001](../decisions/0001-chon-typescript-vite-threejs.md).
Người chơi tự do đi lại trên vùng đồng quê mở 3D low-poly và hoàn tất vòng lặp trồng lúa nước theo thiết kế tại [design/dong-ruong-lua-nuoc.md](../../design/dong-ruong-lua-nuoc.md).

## Phạm vi

### Trong phạm vi (MVP Giai đoạn 1–2)
- Khởi tạo khung ứng dụng `app/` với TypeScript, Vite, Three.js, Vitest, ESLint và kết nối đầy đủ 5 lệnh trong `scripts/tasks.sh` (`setup`, `build`, `test`, `lint`, `run`).
- Khu vực map mở mẫu `24m × 20m` gồm: bờ cỏ đường làng, mương tưới tiêu có cầu gỗ, chòi nghỉ & bồ thóc, cụm `12` ô ruộng lúa nước (`4 × 3`) có bờ bao.
- Nhân vật nông dân đội nón lá 3D low-poly di chuyển tự do (bàn phím `WASD`/mũi tên và chạm/click đi tới điểm đích).
- Chu trình canh tác lúa nước 5 bước với 5 nông cụ: Cuốc cày đất -> Múc nước ở mương & Tưới ruộng -> Cấy mạ -> Nhổ cỏ & Giữ nước qua các giai đoạn sinh trưởng -> Gặt lúa chín bằng liềm thu thóc vào kho.
- Cơ chế thời gian (sinh trưởng theo nhịp thời gian thực kết hợp nghỉ qua buổi tại chòi để hồi thể lực và đẩy nhanh chu kỳ mùa vụ).
- Giao diện HUD Vanilla CSS tiếng Việt rõ ràng, đáp ứng màn hình desktop & mobile.
- Bộ unit test tự động bằng Vitest kiểm chứng máy trạng thái ruộng lúa và quy tắc nông cụ.

### Ngoài phạm vi (để dành các giai đoạn sau)
- Hệ thống mua bán, tiền tệ, cửa hàng hạt giống đa loại, chăn nuôi gia súc.
- Mở rộng nhiều vùng bản đồ (làng xóm, chợ quê, đồi chè) và hệ thống NPC hội thoại.
- Đóng gói bản native Capacitor lên App Store / Google Play và âm thanh đa lớp.

## Lịch trình

1. **Bước 1 — Chốt nền tảng & Tài liệu (Hoàn thành trong Giai đoạn 1)**:
   - Ghi [ADR 0001](../decisions/0001-chon-typescript-vite-threejs.md), thiết kế [dong-ruong-lua-nuoc.md](../../design/dong-ruong-lua-nuoc.md) và cập nhật kiến trúc [docs/architecture/README.md](../architecture/README.md).
2. **Bước 2 — Dựng khung `app/` & Mô hình nghiệp vụ `core/`**:
   - Cấu hình `package.json`, `tsconfig.json`, `vite.config.ts`, `eslint.config.js` và `scripts/tasks.sh`.
   - Cài đặt máy trạng thái ô ruộng, mương nước, chòi nghỉ, thể lực và viết unit test Vitest.
3. **Bước 3 — Không gian 3D Low-poly, Điều khiển & HUD**:
   - Dựng cảnh 3D Three.js (địa hình mở, mương nước động, cây lúa 4 giai đoạn, cỏ dại, nông dân, ánh sáng theo buổi).
   - Kết nối điều khiển bàn phím + chạm/chuột và HUD Vanilla CSS.
4. **Bước 4 — Kiểm định & Nghiệm thu**:
   - Chạy `node scripts/check-structure.cjs` và `./scripts/tasks.sh setup|lint|test|build`.

## Tài nguyên

- **Công nghệ**: TypeScript 5, Vite, Three.js (`three`, `@types/three`), Vitest, ESLint (`typescript-eslint`).
- **Module chính**: `app/src/core/`, `app/src/scene/`, `app/src/input/`, `app/src/ui/`, `app/tests/`, `scripts/tasks.sh`.

## Rủi ro

- **Hiệu năng WebGL trên thiết bị di động tầm trung**: Giảm thiểu bằng hình học low-poly ít đa giác, gộp vật liệu dùng chung, giới hạn tỷ lệ pixel (`Math.min(devicePixelRatio, 2)`) và bóng đổ kích thước vừa phải.
- **Logic game dính chặt vào Three.js gây khó test**: Giảm thiểu bằng cách giữ toàn bộ quy tắc canh tác trong `app/src/core/` thuần TypeScript không import Three.js.
- **Thời gian chờ lúa chín quá lâu khi chơi thử**: Kết hợp cả tốc độ lớn theo giây hợp lý (~25–35 giây đủ nước/sạch cỏ) lẫn thao tác "Nghỉ qua buổi" tại chòi để đẩy nhanh ngay lập tức.

## Đánh giá

- `node scripts/check-structure.cjs` đạt `0` lỗi; mọi file `.md` dưới 300 dòng, mỗi dòng không quá 300 ký tự.
- `./scripts/tasks.sh setup`, `./scripts/tasks.sh lint`, `./scripts/tasks.sh test`, `./scripts/tasks.sh build` đều thoát với mã `0`.
- Unit test bao phủ đầy đủ chu trình: cày đất -> múc nước -> tưới -> cấy mạ -> làm cỏ -> lúa chín -> gặt lúa -> thu thóc & quay về gốc rạ.
- Mở game trên trình duyệt hiển thị mượt cánh đồng 3D low-poly, điều khiển được nông dân hoàn tất ít nhất 1 vụ lúa trọn vẹn.
