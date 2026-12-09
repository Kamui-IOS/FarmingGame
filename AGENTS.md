# FarmingGame

Loại: game. Khởi tạo 2026-12-09 từ bộ khung Base. Quy tắc chung (ngôn ngữ, an toàn lệnh, bảo mật, test) ở instruction cá nhân; mục Ranh giới là bản rút gọn cho agent khác.

Công nghệ: Unity 6 3D (URP Forward+ cho PC & iOS/Android), C#, Cinemachine 3, Input System, .NET 8 + xUnit cho test lõi ([ADR 0002](docs/decisions/0002-chuyen-sang-unity-3d-urp-csharp.md)).

## Bản đồ

```
docs/      mọi tài liệu; mỗi thư mục con có README.md làm mục lục
design/    giao diện, thương hiệu, UI, gameplay design (kỹ thuật ở docs/architecture)
assets/    tài nguyên gốc (sprite, tilemap, âm thanh) và giấy phép
app/       mã nguồn game; bố cục bên trong tùy engine được chọn
scripts/   lệnh chuẩn (tasks.sh) và công cụ kiểm tra
.github/   agents, skills, instructions, hooks, prompts
```

## Cách tìm nhanh

| Câu hỏi | Đọc |
|---|---|
| Đang làm gì, còn gì? | [docs/status.md](docs/status.md) |
| Sản phẩm là gì, cho ai? | [docs/product](docs/product/README.md) |
| Vì sao chọn X? | [docs/decisions](docs/decisions/README.md) |
| Hệ thống tổ chức thế nào? | [docs/architecture](docs/architecture/README.md) |
| Kế hoạch, tiêu chí nghiệm thu? | [docs/plans](docs/plans/README.md) |
| Kiểm thử thế nào? | [docs/testing](docs/testing/README.md) |
| Số đo, so sánh công nghệ? | [docs/research](docs/research/README.md) |
| Bẫy đã gặp, xử lý sự cố? | [docs/notes](docs/notes/README.md) |
| Phát hành, bàn giao? | [docs/release](docs/release/README.md) |
| Agent, skill nào làm gì? | [docs/agents/catalog.md](docs/agents/catalog.md) |
| Hình ảnh, UI, màn hình? | [design](design/README.md) |
| Tài nguyên gốc, giấy phép? | [assets](assets/README.md) |
| Code ở đâu? | [app](app/README.md) |

## Lệnh chuẩn

- `./scripts/tasks.sh setup|build|test|lint|run` (việc chưa cấu hình sẽ báo rõ; xem [scripts](scripts/README.md)).
- `node scripts/check-structure.cjs`: kiểm tra cấu trúc.

## Trước khi làm

- Tính năng mới hoặc đổi: đọc `docs/architecture` và `docs/plans`; viết kế hoạch theo mẫu trước khi code.
- Đổi công nghệ, cấu trúc, quy ước: ghi quyết định ở `docs/decisions`, cập nhật dòng `Công nghệ`.
- Sửa lỗi: đọc `docs/notes` (nếu có); ghi nguyên nhân gốc kèm bằng chứng; viết test tái hiện rồi mới sửa.

## Ranh giới

- Luôn: chạy `node scripts/check-structure.cjs` và test liên quan trước khi báo xong.
- Hỏi trước: xóa hoặc ghi đè file; thêm phụ thuộc; đổi công nghệ hoặc cấu trúc chuẩn; commit (git chỉ cục bộ).
- Không bao giờ: push hoặc đổi remote khi chưa được phép; ghi bí mật vào code hay tài liệu; sửa tay file sinh tự động.

## Luật cứng

- Đầu phiên đọc `docs/status.md`, cuối phiên cập nhật. Chỉ đọc thêm đúng thư mục cần.
- Mỗi thông tin một chỗ; chỗ khác chỉ liên kết.
- Giới hạn: `AGENTS.md` 4 KB; file `.md` 300 dòng, mỗi dòng 300 ký tự.
- Tài liệu mới: Quyết định `docs/decisions/NNNN-ten.md`. Kế hoạch `docs/plans/yyyy-mm-dd-ten.md`. Tên file không dấu, chữ thường.
- Thư mục mới trong `docs/` phải có `README.md`.
