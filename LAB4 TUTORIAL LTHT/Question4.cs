using System;
using System.IO;
using System.IO.Compression;
using System.Threading;

namespace LAB4_TUTORIAL_LTHT
{
    public class Question4
    {
        // Đường dẫn tương đối trong thư mục bin/Debug...
        private static string watchFolder = Path.Combine(Environment.CurrentDirectory, "InFolder");
        private static string outputFolder = Path.Combine(Environment.CurrentDirectory, "OutFolder");

        public static void Run()
        {
            Console.WriteLine("--- QUESTION 4: FILE MONITORING ---");

            // Tạo thư mục nếu chưa có
            Directory.CreateDirectory(watchFolder);
            Directory.CreateDirectory(outputFolder);

            using (FileSystemWatcher watcher = new FileSystemWatcher())
            {
                watcher.Path = watchFolder;
                watcher.Filter = "*.txt"; // Chỉ bắt file .txt

                // Đăng ký sự kiện
                watcher.Created += OnFileCreated;
                watcher.EnableRaisingEvents = true;

                Console.WriteLine($"Dang giam sat thu muc:\n   -> {watchFolder}");
                Console.WriteLine($"File nen se duoc luu tai:\n   -> {outputFolder}");
                Console.WriteLine("\n[HUONG DAN]: Hay vao thu muc 'InFolder' va tao mot file .txt moi.");
                Console.WriteLine("Nhan Enter de ket thuc giam sat...");
                Console.ReadLine();
            }
        }

        private static void OnFileCreated(object sender, FileSystemEventArgs e)
        {
            Console.WriteLine($"[Detected] Phat hien file moi: {e.Name}");

            // Xử lý nén file trên một luồng riêng để không chặn Watcher
            ThreadPool.QueueUserWorkItem((state) =>
            {
                if (WaitForFile(e.FullPath))
                {
                    CompressFile(e.FullPath);
                }
            });
        }

        private static void CompressFile(string inputPath)
        {
            try
            {
                string fileName = Path.GetFileName(inputPath);
                string outputPath = Path.Combine(outputFolder, fileName + ".gz");

                using (FileStream sourceStream = new FileStream(inputPath, FileMode.Open, FileAccess.Read))
                using (FileStream targetStream = new FileStream(outputPath, FileMode.Create))
                using (GZipStream compressionStream = new GZipStream(targetStream, CompressionMode.Compress))
                {
                    sourceStream.CopyTo(compressionStream);
                }
                Console.WriteLine($"[Success] Da nen xong: {fileName} -> {fileName}.gz");
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Error] Khong the nen file: {ex.Message}");
            }
        }

        // Helper: Thử mở file cho đến khi file sẵn sàng (không bị lock bởi OS/Explorer)
        private static bool WaitForFile(string fullPath)
        {
            for (int i = 0; i < 10; i++) // Thử 10 lần
            {
                try
                {
                    using (FileStream fs = File.Open(fullPath, FileMode.Open, FileAccess.Read, FileShare.None))
                    {
                        return true;
                    }
                }
                catch (IOException)
                {
                    Thread.Sleep(500); // Đợi 0.5s rồi thử lại
                }
            }
            Console.WriteLine("[Timeout] File bi khoa qua lau.");
            return false;
        }
    }
}