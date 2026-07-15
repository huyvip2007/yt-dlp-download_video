# Video Downloader (yt-dlp)

Một ứng dụng Desktop tải video mạnh mẽ, được xây dựng bằng C# WinForms (.NET 8) sử dụng core là `yt-dlp` và `ffmpeg`.

## Tính năng nổi bật
- **Hỗ trợ đa nền tảng**: Tải video từ hàng nghìn trang web khác nhau (YouTube, Bilibili, Facebook, TikTok, Twitter/X, SoundCloud, v.v.).
- **Tải Playlist / Channel**: Nhận diện thông minh các link playlist hoặc kênh (đặc biệt hỗ trợ tốt cho Bilibili Space). Quét toàn bộ video và hiển thị dưới dạng danh sách (ListView) để bạn có thể chọn tải từng video mình muốn.
- **Tải theo Hàng Đợi (Queue)**: Tránh quá tải mạng bằng cách tải lần lượt từng video với thanh tiến trình hiển thị rõ ràng.
- **Tự động quản lý Dependencies**: Không cần cài đặt rườm rà. Lần chạy đầu tiên, ứng dụng sẽ tự động tải phiên bản mới nhất của `yt-dlp` và `ffmpeg` về máy.
- **Giao diện Hiện đại (Midnight Cyan)**: Giao diện Single-Window đẹp mắt, thân thiện với người dùng, kết hợp bảng màu Slate & Sky cực kỳ hiện đại.

## Yêu cầu hệ thống
- Hệ điều hành: Windows 10 / Windows 11 (64-bit)
- Runtime: .NET 8 Desktop Runtime (hoặc bạn có thể tải bản build Self-Contained)

## Hướng dẫn Build / Đóng gói
Để đóng gói phần mềm thành 1 file `.exe` duy nhất có thể chạy trên mọi máy Windows mà không cần cài đặt .NET, bạn hãy mở Terminal tại thư mục gốc của dự án và chạy:

```bash
dotnet publish -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true
```

File thành phẩm sẽ được đặt tại:
`bin\Release\net8.0-windows\win-x64\publish\taiVideo.exe`

## Hướng dẫn sử dụng
1. Copy đường link video/playlist/kênh bạn muốn tải.
2. Dán vào ô "Dán link video vào đây".
3. Lựa chọn định dạng (Video MP4 / Audio MP3) và Chất lượng.
4. Chọn thư mục lưu trữ.
5. (Đối với playlist): Tích chọn các video bạn muốn tải.
6. Bấm **Tải Video Ngay**.

## Công nghệ sử dụng
- **C# / WinForms**: UI Framework chính.
- **yt-dlp**: Core xử lý tải video và trích xuất dữ liệu.
- **ffmpeg**: Xử lý, ghép và chuyển đổi định dạng âm thanh/video.

## Đóng góp
Feel free to open issues or submit pull requests!
