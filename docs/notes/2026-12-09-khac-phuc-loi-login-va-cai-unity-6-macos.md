# Khắc phục lỗi không đăng nhập được Unity ID / Unity Hub & Tải thẳng Unity 6 trên macOS Intel

- **Ngày ghi nhận**: 2026-12-09
- **Môi trường**: MacBook Pro Intel 2018 (`x86_64`), macOS + Safari / Chrome / Brave.

## 1. Tải & cài thẳng Unity 6 (Intel) KHÔNG CẦN đăng nhập trên Web

Khi trang chủ Unity bắt đăng nhập mới cho tải hoặc vòng lặp login bị lỗi, bạn có thể tải thẳng bộ cài `.pkg` / `.dmg` chính chủ từ kho lưu trữ công khai:

1. Mở trang **Unity Download Archive**: `https://unity.com/releases/editor/archive` (trang này cho tải trực tiếp không cần đăng nhập).
2. Chọn tab **Unity 6 (6000.0)** -> ở bản LTS mới nhất bấm nút **See all**.
3. Kéo xuống mục **Manual installs -> macOS**:
   - Bấm tải **`Unity Editor (Mac Intel / x86_64)`** (lưu ý **không** chọn nhầm bản *Apple silicon / Arm64*).
   - Tải thêm **`iOS Build Support`** nếu muốn xuất ra iPhone/iPad.
4. Mở file vừa tải để cài thẳng vào `/Applications/Unity/...`, sau đó trong Unity Hub bấm **Installs -> Locate** trỏ tới `Unity.app` vừa cài.

## 2. Xử lý dứt điểm lỗi Login (`id.unity.com` -> Unity Hub) trên macOS

Trang `id.unity.com` trên Mac rất hay kẹt vòng lặp, báo *"Something went wrong"*, trang trắng hoặc không bật ngược lại được ứng dụng Unity Hub vì **4 nguyên nhân** sau:

### Bước A — Xóa trình duyệt chặn chuyển hướng & Đổi DNS (90% lỗi tại Việt Nam)
- **Tắt chặn theo dõi của Safari / Brave / AdBlock**:
  - Đừng dùng Safari bật *iCloud Private Relay* hoặc *Prevent cross-site tracking*, cũng đừng dùng Brave (Shields chặn script callback `unityhub://`).
  - Hãy đặt **Google Chrome sạch (tắt hết Extension AdBlock / uBlock)** làm trình duyệt mặc định tạm thời trong *System Settings -> Desktop & Dock -> Default web browser*.
- **Đổi DNS sang Cloudflare (`1.1.1.1`) hoặc Google (`8.8.8.8`)**:
  - Nhiều nhà mạng chặn/làm lỗi TLS tới `api.unity.com` và `id.unity.com`. Vào *Wi-Fi -> Details -> DNS*, thêm `1.1.1.1` và `8.8.8.8`.
- **Đồng bộ giờ hệ thống tự động**: Nếu đồng hồ Mac lệch dù chỉ vài phút, token OAuth của Unity sẽ báo lỗi ngay (*Set time and date automatically = ON*).

### Bước B — Nếu đăng nhập Web xong nhưng nó KHÔNG nhảy về Unity Hub
Khi trình duyệt đứng yên ở trang sau khi bấm Sign In:
1. Bấm chuột phải vào trang đó chọn **Inspect (Kiểm tra) -> tab Console / Network** (hoặc nút *Open Unity Hub* trên trang), tìm đường dẫn bắt đầu bằng `unityhub://login/?code=...`.
2. Copy toàn bộ đường dẫn `unityhub://...` đó, mở **Terminal** trên Mac và chạy:
   ```bash
   open "unityhub://login/?code=..."
   ```
   Lệnh này ép macOS truyền thẳng mã đăng nhập vào ứng dụng Unity Hub ngay lập tức.

### Bước C — Xóa cache hỏng của Unity Hub trên Mac (khi Hub bị đơ nút Sign In)
Thoát hoàn toàn Unity Hub (`Cmd + Q`), mở **Terminal** chạy lệnh dọn cache cấu hình lỗi rồi mở lại Hub:
```bash
rm -rf ~/Library/Application\ Support/UnityHub/Cache
rm -rf ~/Library/Application\ Support/UnityHub/Cookies
rm -f  ~/Library/Application\ Support/UnityHub/services-config.json
```
*(Mẹo nhỏ: Nếu bạn dùng nút "Sign in with Google / Apple" bị lỗi trang trắng, hãy bấm **"Forgot password"** trên `id.unity.com` với đúng email đó để đặt mật khẩu riêng, rồi đăng nhập trực tiếp bằng ô Email + Mật khẩu sẽ qua mượt hơn rất nhiều).*
