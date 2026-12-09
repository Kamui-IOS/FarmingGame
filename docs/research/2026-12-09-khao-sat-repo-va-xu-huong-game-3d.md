# Khảo sát Repo Mã nguồn mở & Xu hướng Làm Game 3D Thế giới mở / Nông trại (2026)

- **Ngày khảo sát**: 2026-12-09
- **Mục tiêu**: Tổng hợp các kho mã nguồn mở miễn phí (giấy phép sạch), tài nguyên 3D PBR miễn phí và quy trình ưu tiên của ngành game hiện đại trước khi bắt tay xây dựng **FarmingGame**.

## 1. Cách làm game 3D hiện đại đang ưu tiên điều gì?

Qua khảo sát các tựa game mô phỏng nông nghiệp 3D thành công gần đây (tiêu biểu là *Farming Simulator 25* với hơn 5 triệu bản cùng bản mở rộng trồng lúa nước châu Á, và dòng *Ranch Simulator* / *Medieval Dynasty*), quy trình hiện đại tuân thủ 4 nguyên tắc:

1. **Không tự viết lại nền tảng cơ bản (Lắp ghép từ khung mã nguồn mở)**:
   - Không tự code từ số 0 bộ điều khiển đi bộ góc nhìn thứ 3, vật lý nhún bánh xe hay shader cỏ/nước. Các nhóm dùng bộ khung chính chủ hoặc MIT/Apache-2.0 đã kiểm chứng, dành 80% thời gian cho **cơ chế đặc trưng của game** (lúa nước, thủy lợi, làng quê Việt Nam).
2. **Ưu tiên "3Cs" trong Hộp xám (Greybox) trước khi đắp đồ họa**:
   - Tuần đầu chỉ dùng địa hình thô để tinh chỉnh **3Cs (`Character`, `Camera`, `Controls`)**: góc nhìn 360° mượt, bước chân có trọng lượng, leo lên lái máy cày đầm tay. Hộp xám chơi phải cuốn thì thêm đồ họa PBR mới phát huy giá trị.
3. **Cảm giác xúc giác vật lý ("Tactile / ASMR Feedback") quyết định chất lượng**:
   - Người chơi hiện đại bị chinh phục bởi phản hồi vật lý tức thời trên mặt đất: bánh máy cày và bước chân để lại **rãnh bùn lún (Ground Deformation)**, đất khô đổi sang bùn ướt bóng khi mở cống nước, khóm lúa ngả rạp theo lưỡi gặt.
4. **Đường cong tiến triển "Từ Đôi Tay Trần đến Cơ Giới Hóa"**:
   - Bắt đầu bằng cuốc tay, gầu tát nước, cấy tay trên thửa ruộng nhỏ để thấm vị vất vả; sau vụ gặt đầu tiên mở khóa **máy cày tay / máy kéo cũ** lật cả thửa ruộng trong vài phút. Sự tương phản này tạo động lực chơi cực mạnh.

## 2. Danh mục Repo Mã nguồn mở & Starter Kit Miễn phí Đáng dùng Nhất

### Nhánh A — Hệ sinh thái Unity 6 (URP Forward+ / C# — Tốt cho PC + iOS/Android)
- **Kiến trúc Thế giới mở mẫu**: [`UnityTechnologies/open-project-1`](https://github.com/UnityTechnologies/open-project-1) (`6.1k+ ⭐`, `Apache-2.0`):
  Dự án mở *Chop Chop* chính chủ Unity với `ScriptableObject Event Channels`, `Cinemachine` góc nhìn thứ 3, máy trạng thái, túi đồ và quản lý cảnh lớn.
- **Điều khiển góc nhìn thứ 3 chính chủ**: **Unity Official Starter Assets — Third Person Controller** (Miễn phí trên Asset Store, đã cập nhật cho Unity 6.x URP, tích hợp sẵn `Cinemachine`, `Input System` và cần điều khiển cảm ứng Mobile).
- **Đồng lúa / Cỏ hàng triệu cây 60 FPS**: [`ColinLeung-NiloCat/UnityURP-MobileDrawMeshInstancedIndirectExample`](https://github.com/ColinLeung-NiloCat/UnityURP-MobileDrawMeshInstancedIndirectExample) (`1.7k+ ⭐`, `MIT`):
  Vẽ hàng triệu khóm cỏ/lúa bằng GPU Indirect Instancing chạy mượt cả trên điện thoại lẫn PC.
- **Mặt nước ruộng phản chiếu & Sương mù nắng sớm**:
  - [`ColinLeung-NiloCat/UnityURP-MobileScreenSpacePlanarReflection`](https://github.com/ColinLeung-NiloCat/UnityURP-MobileScreenSpacePlanarReflection) (`1.2k+ ⭐`, `MIT`) — Phản chiếu mặt nước phẳng thời gian thực nhẹ cho URP.
  - [`aniruddhahar/URP-WaterShaders`](https://github.com/aniruddhahar/URP-WaterShaders) (`330+ ⭐`, `MIT`) — Shader mặt nước gợn sóng cho URP.
  - [`CristianQiu/Unity-URP-Volumetric-Light`](https://github.com/CristianQiu/Unity-URP-Volumetric-Light) (`950+ ⭐`, `MIT`) — Tia nắng sương sớm thể tích hỗ trợ Unity 6 Render Graph.
- **Vật lý Máy cày / Xe cơ giới & Vết bánh bùn**:
  - [`adrenak/tork`](https://github.com/adrenak/tork) (`440+ ⭐`, `MIT`) và [`Jermesa-Studio/JRS_Vehicle_Physics_Controller`](https://github.com/Jermesa-Studio/JRS_Vehicle_Physics_Controller) (`220+ ⭐`, `MIT`, hỗ trợ cả phím & cảm ứng Mobile).
  - [`Nition/UnitySkidmarks`](https://github.com/Nition/UnitySkidmarks) (`260+ ⭐`) — Tạo vệt lốp xe in lên mặt đất/bùn.

### Nhánh B — Hệ sinh thái Unreal Engine 5 (Tối ưu nếu ưu tiên đồ họa PC AAA kiểu GTA 6)
- **Chuyển động nhân vật AAA (Motion Matching)**: **Epic Game Animation Sample Project (GASP — UE 5.5–5.8)** (Miễn phí thương mại trên Fab) — Bộ hơn 500 hoạt ảnh đi, chạy, dừng quán tính, leo bờ tường mượt chuẩn GTA.
- **Cầm nắm nông cụ trên nền GASP / ALS**:
  - [`PolygonHive/GASPALS`](https://github.com/PolygonHive/GASPALS) (`1.2k+ ⭐`) — Ghép hệ thống lớp tay cầm đồ vật (Overlay Layering) vào bộ GASP Motion Matching của UE5.
  - [`Sixze/ALS-Refactored`](https://github.com/Sixze/ALS-Refactored) (`1.5k+ ⭐`, `MIT`) — Bản C++ sạch và tối ưu của Advanced Locomotion System cho UE5.
- **Kiến trúc C++ Góc nhìn thứ 3 mẫu**: [`tomlooman/ActionRoguelike`](https://github.com/tomlooman/ActionRoguelike) (`4.6k+ ⭐`) — Mẫu chuẩn về hệ thống tương tác vật thể, lưu game, UI và `GameplayTags` trong UE5.

### Nhánh C — Cầu nối AI trực tiếp vào Editor (Quy trình AI Game Dev 2025–2026)
- **Unity MCP**: [`CoplayDev/unity-mcp`](https://github.com/CoplayDev/unity-mcp) (`16.5k+ ⭐`, `MIT`) hoặc [`IvanMurzak/Unity-MCP`](https://github.com/IvanMurzak/Unity-MCP) (`4.8k+ ⭐`, `Apache-2.0`):
  Cho phép AI Agent điều khiển trực tiếp Unity Editor trên máy cá nhân (tạo Scene, chỉnh Terrain, gắn Material, chạy Play test).
- **Unreal MCP**: [`chongdashu/unreal-mcp`](https://github.com/chongdashu/unreal-mcp) (`2.1k+ ⭐`) — Tương tự cho Unreal Engine 5.

## 3. Nguồn Tài nguyên 3D Tả thực (PBR) Miễn phí Bản quyền Thương mại

- **Vật liệu PBR Đất bùn, Đường làng, Bầu trời HDRI (`CC0` — miễn phí 100%)**: [Poly Haven](https://polyhaven.com/) và [AmbientCG](https://ambientcg.com/) (texture 2K–8K có sẵn Normal, Roughness, Displacement cho bùn ướt/khô).
- **Hoạt ảnh Nhân vật Nông dân**: [Adobe Mixamo](https://www.mixamo.com/) (miễn phí — có sẵn hoạt ảnh Humanoid cuốc đất, gieo trồng, thu hoạch, bước lên xe lái máy cày, dùng chung được cho cả Unity và UE5).
- **Cây cối, Bờ cỏ, Đá tự nhiên quét 3D**: Kho tài nguyên miễn phí trên [Fab](https://www.fab.com/) (kế thừa Quixel Megascans / Epic Marketplace).

## 4. Kết luận Áp dụng cho Dự án FarmingGame

1. **Đứng trên vai người khổng lồ**: Thay vì tự viết bộ điều khiển nhân vật, shader nước/lúa hay vật lý xe từ đầu, dự án sẽ kế thừa trực tiếp các gói MIT/Apache-2.0 ở Mục 2:
   Kết hợp `Starter Assets Third Person`, `GPU Indirect Grass/Rice Instancing`, `Planar Water Reflection` và `Tork/JRS Vehicle`.
2. **Thứ tự triển khai thực dụng**:
   - **Bước A (Greybox 3Cs + Biến dạng bùn nước)**: Làm thật sướng cảm giác đi bộ xoay camera 360°, lái máy cày và nhìn mặt đất đổi từ khô sang luống bùn ngập nước bóng loáng.
   - **Bước B (Vòng lặp "Tay trần -> Cơ giới")**: 1 thửa nhỏ làm tay để mua/mở khóa chiếc máy cày đầu tiên ngay trong 15 phút đầu trải nghiệm.
   - **Bước C (Đắp tài nguyên PBR CC0 & Tối ưu)**: Đưa vật liệu Poly Haven, hoạt ảnh Mixamo và ánh sáng sương sớm/hoàng hôn vào sau khi gameplay hộp xám đã mượt.
