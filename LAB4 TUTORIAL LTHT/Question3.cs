using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;

namespace LAB4_TUTORIAL_LTHT
{
    public class Question3
    {
        private static readonly object fileLock = new object();
        private static string filePath = "log_result.txt";

        public static void Run()
        {
            Console.WriteLine("--- QUESTION 3: THREAD-SAFE FILE ACCESS ---");

            // Xóa file cũ để test sạch sẽ
            if (File.Exists(filePath)) File.Delete(filePath);

            Console.WriteLine("1. Chay KHONG dong bo (Unsafe) - Co the gay loi hoac mat du lieu:");
            try
            {
                // Parallel.For chạy đa luồng
                Parallel.For(0, 20, i =>
                {
                    // Cố tình ghi không khóa -> Thường sẽ throw IOException
                    try
                    {
                        File.AppendAllText(filePath, $"Unsafe Write {i}\n");
                    }
                    catch { /* Bỏ qua lỗi để chương trình không crash */ }
                });
                Console.WriteLine("   -> Da chay xong (kiem tra file de thay du lieu bi thieu hoac loi).");
            }
            catch (Exception ex) { Console.WriteLine($"   -> Loi he thong: {ex.Message}"); }

            // Xóa làm lại cho phần Safe
            if (File.Exists(filePath)) File.Delete(filePath);
            Console.WriteLine("\n2. Chay CO dong bo (Safe with Lock):");

            Parallel.For(0, 20, i =>
            {
                WriteLogSafe($"Log entry from Task ID {Task.CurrentId}, Loop {i}");
            });

            Console.WriteLine($"   -> Ghi log thanh cong. Vui long mo file '{filePath}' de kiem tra.");
        }

        static void WriteLogSafe(string message)
        {
            // Lock giúp chỉ 1 luồng được mở file và ghi tại 1 thời điểm
            lock (fileLock)
            {
                try
                {
                    File.AppendAllText(filePath, $"{DateTime.Now:HH:mm:ss.fff}: {message}{Environment.NewLine}");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Write Error: {ex.Message}");
                }
            }
        }
    }
}