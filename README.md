# Bunny Adventure

Game đi cảnh 2D trên Unity 6000.4.0f1. Mở `Assets/Scenes/Main Menu.unity`, bấm Play rồi chọn Start. Người chơi mới bắt đầu từ màn 1. Về đích sẽ mở khóa màn tiếp theo và lưu kỷ lục cà rốt trên máy.

| Màn | Cà rốt | Thử thách |
| --- | ---: | --- |
| Sunny Banks | 29 | Nhảy qua hố, giẫm quái và chạm cờ đỏ |
| Cloud Crossing | 30 | Đi bè qua vực và nhặt chìa khóa |
| Sunset Springs | 36 | Dùng đệm vàng để lên cao và tìm chìa trên bệ phía trên gai |
| Moonlit Pass | 41 | Kết hợp bè, đệm bật, nhảy đôi và né gai để tới cửa cuối |

## Điều khiển

- Di chuyển bằng A/D, phím trái/phải hoặc hai nút điều hướng trên màn hình cảm ứng.
- Nhấn Space, W, mũi tên lên hoặc JUMP. Nhả sớm để nhảy thấp, giữ để nhảy cao. Nhấn lần nữa trên không để nhảy đôi.
- Nhấn Esc hoặc nút tạm dừng trên màn hình cảm ứng để mở menu.
- Có thể xuyên qua các bệ treo khi nhảy lên. Đáp xuống đầu quái để hạ nó. Chạm ngang hoặc trúng gai sẽ mất tim.
- Cờ xanh dương chuyển sang xanh lá khi lưu vị trí. Rơi xuống hố mất một tim và giữ lại vật phẩm đã nhặt. Hết ba tim thì chơi lại màn.
- Bình đỏ hồi một tim khi đang thiếu máu. Bình cam cho thêm một lần nhảy trên không, dùng được đến khi tiêu hao trong màn.
- Cà rốt dùng để tính điểm. Ở màn 2–4, lấy chìa vàng rồi chạm vào cửa. Chọn Play Again để thử phá kỷ lục.

## Chỉnh màn và xuất game

Mỗi scene có Tilemap trong `Terrain/Ground`. Các BoxCollider2D con tên Bank và Ledge xác định mặt đất và bệ xuyên một chiều. Khi sửa địa hình hãy chỉnh cả ô hình và collider. Các vật phẩm trong nhóm Carrots được đếm tự động. Điểm cuối camera được đặt bằng Goal X trên Main Camera.

Dùng menu **Build → Bunny Adventure for Windows** để xuất vào `Builds/BunnyAdventure`. Chọn **How to Play** trên menu chính để xem hướng dẫn minh họa cho bàn phím hoặc màn hình cảm ứng.

## Bản web

1. Cài Web Build Support cho Unity 6000.4.0f1. Chuyển sang nền tảng Web trong Build Profiles rồi chọn **Build → Bunny Adventure for Web**. Kết quả nằm trong `Builds/BunnyAdventure-Web`.
2. Tại thư mục gốc dự án, chạy `py Tools/package_web.py` với Python 3. Tập lệnh kiểm tra gzip và tạo hai file ZIP có `index.html` ở thư mục gốc, cùng trang tải game 16∶9.
3. Trên itch.io, chọn loại HTML, tải `Builds/BunnyAdventure-ItchIO.zip`, bật **This file will be played in the browser**. Đặt khung 960 × 540 và bật chế độ ngang trên thiết bị di động.
4. Với Netlify, dùng `Builds/BunnyAdventure-Netlify.zip`. Nếu dùng Netlify Drop yêu cầu thư mục, giải nén rồi kéo cả thư mục chứa `index.html`, `Build`, `Logo.png` và `_headers` vào vùng triển khai. Tệp `_headers` cấu hình gzip và MIME cho WebAssembly.
5. Để thử trên máy, giải nén ZIP rồi chạy `py -m http.server 8000 --bind 127.0.0.1` trong thư mục chứa `index.html`. Mở `http://127.0.0.1:8000` trong trình duyệt hỗ trợ WebGL 2.
