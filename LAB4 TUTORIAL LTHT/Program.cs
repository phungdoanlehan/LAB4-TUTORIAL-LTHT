using System;
using System.Threading.Tasks;

namespace LAB4_TUTORIAL_LTHT
{
    class Program
    {
        // Lưu ý: Main cần là async Task để gọi được các hàm async
        static async Task Main(string[] args)
        {
            while (true)
            {
                Console.Clear();
                Console.WriteLine("========================================");
                Console.WriteLine("   MODULE 4: THREAD SAFETY & CONCURRENCY");
                Console.WriteLine("========================================");
                Console.WriteLine("1. Question 1: Race Conditions (Lock vs Interlocked)");
                Console.WriteLine("2. Question 2: Task Coordination (Task.WhenAll)");
                Console.WriteLine("3. Question 3: Thread-Safe File Access");
                Console.WriteLine("4. Question 4: File Monitoring (FileSystemWatcher)");
                Console.WriteLine("5. Question 5: Secure Storage (Encrypt & Compress)");
                Console.WriteLine("0. Exit");
                Console.WriteLine("----------------------------------------");
                Console.Write("Nhap lua chon cua ban (0-5): ");

                string choice = Console.ReadLine();
                Console.WriteLine();

                try
                {
                    switch (choice)
                    {
                        case "1":
                            await Question1.Run();
                            break;
                        case "2":
                            await Question2.Run();
                            break;
                        case "3":
                            Question3.Run(); // Bài này chạy đồng bộ (Parallel.For chặn luồng chính)
                            break;
                        case "4":
                            Question4.Run(); // Bài này cần loop chờ người dùng
                            break;
                        case "5":
                            Question5.Run();
                            break;
                        case "0":
                            return;
                        default:
                            Console.WriteLine("Lua chon khong hop le!");
                            break;
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Da xay ra loi: {ex.Message}");
                }

                Console.WriteLine("\nNhan Enter de quay lai menu...");
                Console.ReadLine();
            }
        }
    }
}