using System;
using System.IO;
using System.IO.Compression;
using System.Security.Cryptography;
using System.Text;

namespace LAB4_TUTORIAL_LTHT
{
    public class Question5
    {
        public static void Run()
        {
            Console.WriteLine("--- QUESTION 5: SECURE FILE STORAGE ---");

            string originalData = "Mat khau cua toi la 123456. " +
                                  "Lap lai: AAAAA BBBBB AAAAA BBBBB (De kiem tra hieu qua nen).";
            string fileName = "secret_data.dat";

            // Tạo khóa ngẫu nhiên cho phiên làm việc này
            using (Aes aes = Aes.Create())
            {
                // 1. Ghi: Mã hóa -> Nén -> Lưu file
                Console.WriteLine("Dang xu ly: Encrypt -> Compress -> Save...");
                SaveSecureData(originalData, fileName, aes.Key, aes.IV);

                // 2. Đọc: Đọc file -> Giải nén -> Giải mã
                Console.WriteLine("Dang xu ly: Load -> Decompress -> Decrypt...");
                string recoveredData = LoadSecureData(fileName, aes.Key, aes.IV);

                Console.WriteLine("\nKET QUA:");
                Console.WriteLine($"Goc      : {originalData}");
                Console.WriteLine($"Khoi phuc: {recoveredData}");
            }
        }

        static void SaveSecureData(string data, string filePath, byte[] key, byte[] iv)
        {
            // Stream chain: FileStream <- GZipStream (Compress) <- CryptoStream (Encrypt)
            // Lưu ý: Đề bài yêu cầu Encrypt data -> Compress data.
            // Code dưới đây thực hiện: Data đi qua Encryptor trước, kết quả Encrypt đi qua Compressor, rồi ghi ra file.

            using (FileStream fs = new FileStream(filePath, FileMode.Create))
            using (GZipStream gzip = new GZipStream(fs, CompressionMode.Compress))
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (ICryptoTransform encryptor = aes.CreateEncryptor())
                using (CryptoStream cs = new CryptoStream(gzip, encryptor, CryptoStreamMode.Write))
                using (StreamWriter sw = new StreamWriter(cs))
                {
                    sw.Write(data);
                }
            }
            Console.WriteLine(" -> Da luu file an toan.");
        }

        static string LoadSecureData(string filePath, byte[] key, byte[] iv)
        {
            // Quy trình ngược lại
            using (FileStream fs = new FileStream(filePath, FileMode.Open))
            using (GZipStream gzip = new GZipStream(fs, CompressionMode.Decompress))
            using (Aes aes = Aes.Create())
            {
                aes.Key = key;
                aes.IV = iv;

                using (ICryptoTransform decryptor = aes.CreateDecryptor())
                using (CryptoStream cs = new CryptoStream(gzip, decryptor, CryptoStreamMode.Read))
                using (StreamReader sr = new StreamReader(cs))
                {
                    return sr.ReadToEnd();
                }
            }
        }
    }
}