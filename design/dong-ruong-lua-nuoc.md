# Thiết kế Thế giới Mở 3D Tả thực (Phong cách Camera & Thế giới kiểu GTA)

## 1. Tầm nhìn hình ảnh & Cảm giác chơi

Trò chơi tái hiện đời sống đồng ruộng lúa nước Việt Nam trong không gian **3D thế giới mở góc nhìn thứ 3 điện ảnh (kiểu GTA 5 / GTA 6)** trên nền **Unity 6 URP Forward+**:
- **Tầm nhìn chân trời thực**: Camera đặt sau lưng nhân vật ở độ cao ngang tầm mắt, xoay tự do `360°`, nhìn xuyên suốt từ thửa ruộng bùn ướt ra bờ đê, rặng tre, sông mương và dãy núi mờ sương ở đường chân trời (`1.5km+`).
- **Vật liệu PBR & Ánh sáng động**: Đất phù sa ướt bóng phản xạ nắng, mặt nước ruộng phản chiếu bầu trời mây trôi, hàng vạn khóm lúa 3D uốn lượn theo luồng gió GPU, chu kỳ Ngày – Đêm liên tục từ sương sớm bình minh tới hoàng hôn và đêm đèn pha máy cày.
- **Tự do chuyển đổi Đi bộ & Lái xe cơ giới**: Kết hợp lao động tay chân tỉ mỉ của nhà nông với cảm giác leo lên cầm lái **máy cày, máy kéo rơ-moóc chở thóc** băng qua đường làng lầy lội.

## 2. Không gian Thế giới Mở Đầu tiên (`500m × 500m` — Thung lũng Đồng Lúa)

Bản đồ liền mạch không màn hình chờ, dựng trên `Unity Terrain` có cao độ tự nhiên:
- **Nhà nông trại & Gara nông cụ (`Farmstead`)**: Sân gạch phơi thóc, nhà kho, giường nghỉ qua đêm và mái che đậu máy cày/rơ-moóc.
- **Trục đường đê làng & Kênh thủy lợi chính**: Kênh nước lớn chảy dọc thung lũng, cầu bê tông cho xe cơ giới qua kênh, trạm cống xoay điều tiết nước dẫn vào mương nội đồng.
- **Khu cánh đồng lúa phân thửa (`Paddy Parcels`)**: Các thửa ruộng rộng ngăn bằng bờ cỏ tự nhiên; mặt bùn lưu lại vết chân lội và vết bánh lốp máy cày.
- **Trạm thu mua & Hợp tác xã đầu làng**: Điểm tập kết nơi người chơi lái xe chở bao thóc vừa gặt tới cân và nhận giống/nhiên liệu.

## 3. Hệ thống Camera & Điều khiển Kiểu GTA (PC & Mobile)

- **Camera Đi bộ (`Cinemachine 3 FreeLook / Over-Shoulder`)**:
  - Xoay `360°` bằng chuột (PC) hoặc vuốt nửa phải màn hình (iOS/Android).
  - Tự mở rộng góc nhìn (`FOV`) nhẹ khi chạy nước rút (`Shift` / kéo hết cần analog) và thu gần vai khi thao tác nông cụ chính xác.
- **Camera Phương tiện (`Vehicle Chase Rig`)**:
  - Khi nhấn `F` (hoặc nút `Lên xe`) mở cửa leo lên máy cày, camera tự lùi ra sau đuôi xe có độ trễ quán tính theo tốc độ và góc đánh lái; phím `V` đổi giữa góc nhìn sau xe, góc nhìn rộng toàn ruộng và góc nhìn buồng lái thứ nhất.
- **Bánh xe Nông cụ (`Radial Tool Wheel` kiểu Weapon Wheel GTA)**:
  - Giữ `Tab` (PC) hoặc giữ nút nông cụ (Mobile) để mở vòng tròn chọn nhanh 5 nhóm dụng cụ kèm hiệu ứng làm chậm thời gian (`0.25x time-scale`).

## 4. Vòng lặp Công việc Đồng ruộng (Thủ công & Cơ giới)

1. **Làm đất & Cày bừa**: Dùng `Cuốc chim` xới góc ruộng hẹp hoặc lái **Máy cày hạ lưỡi cày (`G`)** lật đất bùn PBR thành từng luống dài.
2. **Thủy lợi & Dẫn nước**: Xoay van cống mương hoặc dùng xẻng khơi rãnh bờ ruộng để nước từ kênh tràn ngập mặt ruộng (`0% -> 100%`), tạo mặt nước phản chiếu thực.
3. **Gieo sạ / Cấy mạ**: Mang khay mạ lội ruộng cấy từng hàng mạ non xanh mướt xuống lớp bùn ngập nước (`>= 25%` mực nước).
4. **Chăm sóc mùa vụ**: Theo dõi độ ẩm ruộng theo nắng gió, nhổ cỏ dại / phun dưỡng chất để lúa chuyển qua 4 cấp mô hình 3D: `Mạ non` -> `Lúa đẻ nhánh` -> `Lúa trổ đòng` -> `Lúa chín vàng uốn câu`.
5. **Thu hoạch & Vận chuyển**: Gặt tay bằng `Liềm` (hoặc cơ giới) đóng thành **Bao thóc**, chất lên thùng rơ-moóc sau máy kéo và lái về sân phơi / trạm thu mua.

## 5. Giao diện HUD Điện ảnh Tối giản

- **Khung hình trung tâm sạch 100%**: Không đặt thanh công cụ dày che mặt đất hay chân trời.
- **Radar Minimap góc dưới trái (chuẩn GTA)**: Bản đồ xoay theo hướng nhìn camera, đánh dấu địa hình, kênh nước, biểu tượng máy cày, trạng thái thửa ruộng và thanh mảnh **Thể lực** sát mép dưới radar.
- **Thông báo ngữ cảnh & Đồng hồ góc trên phải**: Chỉ hiện tinh gọn giờ trong ngày, lượng thóc trên xe và tự mờ đi khi không thay đổi.
- **Cảm ứng Mobile thích ứng**: Tự động chuyển đổi mượt giữa bộ nút `Đi bộ / Làm đồng` và bộ nút `Vô-lăng / Ga – Phanh / Hạ lưỡi cày` khi người chơi lên xuống máy cày.
