# Dự án FarmingGame

## Trạng thái dự án

- **Tên dự án**: FarmingGame — Game Nông Trại Map Mở (Trải nghiệm Công việc Đồng Ruộng)
- **Mô tả**: Game map mở tập trung vào trải nghiệm các công việc đồng ruộng của nông dân (cày đất, gieo cấy, tưới tiêu, chăm sóc, thu hoạch...). Giai đoạn đầu xây dựng một phạm vi nhỏ hoạt động hoàn chỉnh trên map mở.
- **Công nghệ**: Chưa chốt (cần nghiên cứu & ghi ADR ở Giai đoạn 1).
- **Trạng thái hiện tại (2026-12-09)**:
  - Khởi tạo khung dự án sạch từ bộ khung Base (`node scripts/check-structure.cjs` pass).
  - Tạo repository mới: `Kamui-IOS/FarmingGame`.
  - Chưa có mã nguồn game trong `app/`.

## Mục tiêu Giai đoạn 1 (Khởi động)

1. **Chốt công nghệ & nền tảng**: So sánh engine phù hợp (Unity / Godot / Flutter Flame / HTML5...) và ghi ADR `docs/decisions/0001-...md`.
2. **Thiết kế vòng lặp đồng ruộng cốt lõi**: Xác định phạm vi khu vực map mở đầu tiên (1 mảnh ruộng mẫu) và chuỗi hành động nông dân (cày, cấy, chăm sóc, thu hoạch).
3. **Lập kế hoạch MVP**: Viết kế hoạch chi tiết tại `docs/plans/yyyy-mm-dd-mvp-dong-ruong.md` trước khi bắt đầu code trong `app/`.
4. **Dựng khung `app/` & cấu hình `scripts/tasks.sh`**: Thiết lập lệnh `setup`, `build`, `test`, `lint`, `run` theo engine đã chọn.
