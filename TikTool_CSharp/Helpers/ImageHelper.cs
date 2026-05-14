using System;
using System.Drawing;
using System.IO;

namespace TikTool_CSharp.Helpers
{
    public static class ImageHelper
    {
        /// <summary>
        /// Chuyển đổi mảng byte thành đối tượng Image
        /// </summary>
        public static Image? ByteArrayToImage(byte[] byteArray)
        {
            if (byteArray == null || byteArray.Length == 0) return null;
            try
            {
                using var ms = new MemoryStream(byteArray);
                return Image.FromStream(ms);
            }
            catch
            {
                return null;
            }
        }

        /// <summary>
        /// Lưu ảnh vào thư mục tạm để kiểm tra nếu cần
        /// </summary>
        public static void SaveImageDebug(Image image, string fileName)
        {
            try
            {
                string path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "debug_images");
                if (!Directory.Exists(path)) Directory.CreateDirectory(path);
                image.Save(Path.Combine(path, fileName));
            }
            catch { }
        }
    }
}
