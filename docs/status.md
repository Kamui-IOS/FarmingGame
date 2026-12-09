# Dự án FarmingGame

## Trạng thái dự án

- **Tên dự án**: FarmingGame — Game Nông Trại Map Mở (Trải nghiệm Công việc Đồng Ruộng)
- **Mô tả**: Game map mở tập trung vào trải nghiệm các công việc đồng ruộng của nông dân (cày đất, gieo cấy, tưới tiêu, chăm sóc, thu hoạch...). Giai đoạn đầu xây dựng một phạm vi nhỏ hoạt động hoàn chỉnh trên map mở.
- **Công nghệ**: Unity 6 3D (`URP Forward+` cho PC & Mobile iOS/Android), C#, `Cinemachine 3`, `Input System`, `.NET 8 + xUnit` — xem [ADR 0002](decisions/0002-chuyen-sang-unity-3d-urp-csharp.md).
- **Trạng thái hiện tại (2026-12-09)**:
  - Đã merge PR #1 thiết lập môi trường cloud (`.agents/environment.json`).
  - **Định hướng lại sang 3D Thế giới mở Tả thực kiểu GTA 5 / GTA 6 trên Unity 6 URP**:
    - Ghi nhận quyết định chuyển từ bản mẫu Web Three.js ([ADR 0001](decisions/0001-chon-typescript-vite-threejs.md)) sang **Unity 6 URP + C#** tại [ADR 0002](decisions/0002-chuyen-sang-unity-3d-urp-csharp.md).
    - Cập nhật thiết kế góc nhìn thứ 3 `360°`, thế giới mở `500m × 500m`, lái máy cày kết hợp làm đồng, vật liệu PBR & Radar HUD tại [design/dong-ruong-lua-nuoc.md](../design/dong-ruong-lua-nuoc.md).
    - Cập nhật kiến trúc dự án Unity kiểm thử kép (`FarmingGame.Core` + `FarmingGame.Unity`) tại [docs/architecture/README.md](architecture/README.md).
    - Hoàn thành khảo sát các repo mã nguồn mở miễn phí (Unity 6 & UE5), tài nguyên PBR CC0 và quy trình ưu tiên làm game 3D hiện đại tại [docs/research/2026-12-09-khao-sat-repo-va-xu-huong-game-3d.md](research/2026-12-09-khao-sat-repo-va-xu-huong-game-3d.md).
    - Hoàn thành kế hoạch mới tại [docs/plans/2026-12-09-ke-hoach-3d-the-gioi-mo-unity.md](plans/2026-12-09-ke-hoach-3d-the-gioi-mo-unity.md).
    - Ghi hướng dẫn tải thẳng Unity 6 Intel & xử lý lỗi login Unity Hub trên Mac tại [docs/notes/2026-12-09-khac-phuc-loi-login-va-cai-unity-6-macos.md](notes/2026-12-09-khac-phuc-loi-login-va-cai-unity-6-macos.md).
  - **Hoàn thành Giai đoạn 1 (Khung Unity 6 URP & Lõi mô phỏng C#)**:
    - Đã dọn sạch bản mẫu Web cũ trong `app/` và dựng khung Unity 6 URP (`Packages/manifest.json`, `ProjectSettings/`, `.asmdef` tách 3 tầng `Core` / `Runtime` / `Editor`).
    - Hoàn thiện tầng C# thuần `FarmingGame.Core` (cấu hình `MacDevBalanced` an toàn `4 GB VRAM`, ruộng bùn PBR & vết lún bánh xe, cống thủy lợi, 4 giai đoạn lúa, Bánh xe Nông cụ làm chậm thời gian `0.25x` và cơ giới hóa Máy cày + Rơ-moóc).
    - Tạo menu Editor `MacEditorOptimizerAndBootstrapper` tối ưu 1-click cho MacBook Pro 2018 (`Radeon Pro 560X`) và dựng tự động cảnh 3D thế giới mở Hộp xám.
    - Cấu hình `scripts/tasks.sh` + `app/DotNet~/FarmingGame.sln` chạy xanh `setup`, `lint`, `test` (`3/3` bài xUnit), `build` (`0` cảnh báo, `0` lỗi).

## Các bước tiếp theo (Giai đoạn 2 — 4)

1. **Cài đặt & Mở dự án trên máy Mac cá nhân**: Tải bản cài `Mac Intel (x86_64)` theo hướng dẫn ở `docs/notes/`, mở thư mục `app/` và chạy menu `FarmingGame -> 2. Dung Canh 3D Open-World Greybox`.
2. **Giai đoạn 2**: Tích hợp điều khiển nhân vật góc nhìn thứ 3 (`Starter Assets` / `Cinemachine 3` xoay `360°`), chuyển động camera rượt đuổi xe máy cày và bầu trời Ngày-Đêm.
3. **Giai đoạn 3**: Viết `PaddyParcelRenderer` vẽ hàng vạn khóm lúa `GPU Instancing` lay động theo gió và shader bùn ướt/mặt nước phản chiếu.
4. **Giai đoạn 4**: Hoàn thiện vật lý `WheelCollider` cho máy cày + rơ-moóc, Radar Minimap góc dưới trái, Radial Tool Wheel UI và điều khiển cảm ứng iOS/Android.
