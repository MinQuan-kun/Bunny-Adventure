<div align="center">

<img src="Assets/Scenery/Logo.png" alt="Bunny Adventure" width="550" />

### *Một chú thỏ nhỏ, 136 củ cà rốt giòn tan, và 4 vùng đất từ bình minh đến ánh trăng*

[![Chơi ngay trên itch.io](https://img.shields.io/badge/▶%20Chơi%20ngay%20trên%20Web-itch.io-FA5C5C?style=for-the-badge&logo=itch.io&logoColor=white)](https://lkkun.itch.io/bunny-adventure)
![Platform](https://img.shields.io/badge/Nền%20tảng-Web%20%7C%20Windows-4A90E2?style=for-the-badge)
![Unity](https://img.shields.io/badge/Unity-6000.4.0f1-222222?style=for-the-badge&logo=unity&logoColor=white)

👉 **Chơi trực tiếp trên trình duyệt (không cần cài đặt):** **[lkkun.itch.io/bunny-adventure](https://lkkun.itch.io/bunny-adventure)**

</div>

---

## 🐰 Chào mừng đến với Bunny Adventure

**Bunny Adventure** là tựa game đi cảnh 2D (2D Platformer) phong cách cổ điển, nơi bạn đồng hành cùng chú thỏ tinh nghịch băng qua những bờ cỏ đầy nắng, tầng mây lơ lửng, thác hoàng hôn cho tới con đèo dưới ánh trăng.

Nhảy qua vực sâu, bật vút trên đệm lò xo, cưỡi bè gỗ vượt khe núi, hạ gục lũ quái cản đường và gom trọn **136 củ cà rốt** để ghi danh kỷ lục! Hoàn thành mỗi màn sẽ tự động mở khóa chặng tiếp theo và lưu điểm cà rốt cao nhất ngay trên máy — chọn **Play Again** bất cứ lúc nào để thử phá kỷ lục của chính mình.

---

## 🗺️ Hành trình 4 vùng đất

| Chặng | Vùng đất | Cà rốt | Thử thách đang chờ |
| :---: | :--- | :---: | :--- |
| ☀️ **1** | **Sunny Banks** | `29` 🥕 | Khởi động trên đồng cỏ nắng sớm: nhảy qua hố, giẫm quái và chạm cờ đỏ về đích |
| ☁️ **2** | **Cloud Crossing** | `30` 🥕 | Cưỡi bè vượt vực sâu giữa biển mây và truy tìm chìa khóa vàng |
| 🌅 **3** | **Sunset Springs** | `36` 🥕 | Dùng đệm bật vàng vút lên cao và săn chìa khóa trên bệ phía trên bãi gai |
| 🌙 **4** | **Moonlit Pass** | `41` 🥕 | Chặng quyết định: kết hợp bè, đệm bật, nhảy đôi và né gai để mở cánh cửa cuối |

---

## 🎮 Điều khiển

Game hỗ trợ đầy đủ **bàn phím** trên máy tính và **nút cảm ứng** trên điện thoại/máy tính bảng. Bạn cũng có thể chọn **How to Play** ở menu chính để xem hướng dẫn minh họa trực quan.

| Hành động | Bàn phím | Màn hình cảm ứng |
| :--- | :--- | :--- |
| **Di chuyển** | `A` / `D` hoặc `←` / `→` | Hai nút điều hướng trái / phải |
| **Nhảy & Nhảy đôi** | `Space`, `W` hoặc `↑` | Nút `JUMP` |
| **Tạm dừng / Menu** | `Esc` | Nút tạm dừng trên màn hình |

> 💡 **Mẹo nhảy chuẩn:** Nhả nút sớm để nhảy thấp, giữ lâu hơn để nhảy cao, và nhấn thêm một lần nữa khi đang trên không để **nhảy đôi**.

---

## 🎒 Vật phẩm & Quy tắc sinh tồn

- 🥕 **Cà rốt:** Thu thập để tính điểm và phá kỷ lục ở từng màn.
- 🔑 **Chìa khóa vàng:** Xuất hiện ở màn 2–4 — tìm chìa khóa rồi chạm vào cánh cửa để về đích.
- ❤️ **3 Tim sinh mạng:** Chạm ngang quái, trúng gai hoặc rơi xuống hố sẽ mất 1 tim *(rơi hố vẫn giữ lại vật phẩm đã nhặt)*. Hết cả 3 tim thì chơi lại màn từ đầu.
- 🚩 **Cờ lưu vị trí:** Chạm vào cờ xanh dương để chuyển sang xanh lá và lưu điểm hồi sinh.
- 🧪 **Bình đỏ:** Hồi 1 tim ngay lập tức khi đang thiếu máu.
- 🟠 **Bình cam:** Tặng thêm 1 lần nhảy trên không, giữ hiệu lực cho tới khi bạn sử dụng trong màn.
- 🐾 **Kỹ năng thỏ:** Có thể nhảy xuyên từ dưới lên qua các bệ treo; đáp thẳng lên đầu quái để hạ gục nó.

---

<details>
<summary>🛠️ Dành cho lập trình viên (chạy dự án Unity & chỉnh sửa màn chơi)</summary>

- **Chạy từ Unity (`6000.4.0f1`):** Mở `Assets/Scenes/Main Menu.unity`, bấm **Play** rồi chọn **Start**.
- **Chỉnh sửa màn chơi:** Mỗi scene đặt Tilemap trong `Terrain/Ground`. Các `BoxCollider2D` con tên `Bank` và `Ledge` lần lượt xác định mặt đất và bệ xuyên một chiều — khi sửa địa hình cần chỉnh đồng thời cả ô tile và collider. Các vật phẩm trong nhóm `Carrots` được đếm tự động; giới hạn cuối camera được đặt bằng `Goal X` trên `Main Camera`.
- **Xuất bản Windows:** Dùng menu **Build → Bunny Adventure for Windows** để xuất vào `Builds/BunnyAdventure`.

</details>
