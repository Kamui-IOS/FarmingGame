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

## Công cụ kiểm thử

- Sử dụng các thư viện kiểm thử như Jest hoặc Mocha cho kiểm thử đơn vị.
- Sử dụng các công cụ tự động hóa kiểm thử cho kiểm thử tích hợp và hệ thống.

## Quy trình kiểm thử

1. Viết test case cho từng chức năng.
2. Chạy các bài kiểm thử và ghi lại kết quả.
3. Sửa lỗi nếu có và chạy lại kiểm thử.
4. Đảm bảo tất cả các bài kiểm thử đều thành công trước khi phát hành.

## Tài liệu tham khảo

- [Hướng dẫn kiểm thử](docs/testing/guidelines.md)
- [Kế hoạch kiểm thử](docs/plans/testing-plan.md)
