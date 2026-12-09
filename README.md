# Dự án FarmingGame

**FarmingGame** là game mô phỏng nông trại map mở, tập trung tái hiện chân thực các công việc đồng ruộng của người nông dân (cày bừa, làm đất, gieo cấy, chăm sóc, thu hoạch...). Giai đoạn đầu tập trung hoàn thiện một phạm vi nhỏ trên bản đồ mở để người chơi trải nghiệm trọn vẹn vòng lặp làm ruộng.

## Cấu trúc thư mục

- **.github**: Tài nguyên quy trình phát triển (`agents`, `hooks`, `instructions`, `prompts`, `skills`).
- **app**: Mã nguồn sản phẩm game.
- **assets**: Tài nguyên gốc (sprite, tilemap, âm thanh) và giấy phép.
- **design**: Tài liệu thiết kế gameplay, UI và thương hiệu.
- **docs**: Tài liệu dự án (`status.md`, `product`, `architecture`, `decisions`, `plans`, `testing`, `notes`, `research`, `release`, `templates`).
- **scripts**: Script kiểm tra cấu trúc (`check-structure.cjs`) và tác vụ chuẩn (`tasks.sh`).
- **AGENTS.md**: Bản đồ và quy tắc làm việc cho AI agent.

## Bắt đầu nhanh

- Kiểm tra cấu trúc dự án: `node scripts/check-structure.cjs`
- Xem trạng thái hiện tại và mục tiêu: [docs/status.md](docs/status.md)
