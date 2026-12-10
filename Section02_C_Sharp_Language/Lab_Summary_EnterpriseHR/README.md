# Lab Tổng Hợp: EnterpriseHR — Toàn Bộ Kiến Thức C# (Lab 01 → Lab 06)

Solution này gộp toàn bộ kiến thức cốt lõi từ 6 Lab của `Section02_C_Sharp_Language` vào **1 Solution duy nhất** theo chủ đề **Quản lý Nhân sự & Lương (EnterpriseHR)**, đã loại bỏ phần trùng lặp giữa các bài và chú thích hoàn toàn bằng **tiếng Việt** để ôn tập nhanh.

---

## 1. Cấu trúc Solution

* **`HrCoreLib` (Class Library - `.dll`):** Chứa nghiệp vụ và mô hình dữ liệu dùng chung:
  * `HrPolicyHelper.cs`: Hàm `static`, Expression-Bodied (`=>`), tham số mặc định và tài liệu XML (`///`).
  * `NhanVien.cs`: Class chuẩn C# (`_camelCase` fields, constructor, methods) dùng cho cả bài OOP và bài Null/Aliasing.
  * `Templates/ThongBaoNhanSu.cs`: Namespace con (`HrCoreLib.Templates`) và chuỗi verbatim nhiều dòng (`@"..."`).
* **`HrApp` (Console App - `.exe`):** Tham chiếu tới `HrCoreLib` qua **Project Reference**, chia làm 6 chuyên đề tuần tự trong `Program.cs`.

---

## 2. Bản đồ kiến thức 6 Chuyên đề

1. **Chuyên đề 01 (Lab 01):** Class Library (`.dll`), Project Reference, Expression-Bodied (`=>`), XML Docs (`///`), và `var` (Type Inference).
2. **Chuyên đề 02 (Lab 02):** `void` vs. `return`, hằng số `const`, công thức Gauss tự tính `Expected`, vòng lặp `for`, lọc điều kiện (`i % 2 == 0`), và mẫu tích lũy (Accumulator).
3. **Chuyên đề 03 (Lab 03):** Cơ chế truyền tham số với Value Type: **Pass by Value**, **`in`** (chỉ đọc), **`out`** (trả nhiều giá trị trong 1 vòng lặp), và **`ref`** (tham chiếu 2 chiều).
4. **Chuyên đề 04 (Lab 04):** Class/Object trên **Stack** & **Managed Heap**, quy ước `_camelCase`, và **`in` với Reference Type** (cấm đổi địa chỉ tham chiếu, nhưng vẫn sửa được trạng thái bên trong object trên Heap).
5. **Chuyên đề 05 (Lab 05):** Format chuỗi (`+`, `{0}`, `$""`), Verbatim (`@`, `$@`) cho đường dẫn Windows & SQL Connection String, và gọi class từ namespace khác.
6. **Chuyên đề 06 (Lab 06):** Biến chưa gán (`CS0165`) vs `null` (`0x00`), `is null`, Null-Conditional (`?.`), Value vs Reference Aliasing + tách tham chiếu (`null!`), Null-Coalescing (`??`), và Toán tử 3 ngôi (`? :`).
