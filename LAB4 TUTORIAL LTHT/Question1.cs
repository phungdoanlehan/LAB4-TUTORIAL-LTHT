using System;
using System.Threading;
using System.Threading.Tasks;

namespace LAB4_TUTORIAL_LTHT
{
    public class Question1
    {
        private static int sharedCounter = 0;
        private static readonly object lockObject = new object();

        public static async Task Run()
        {
            Console.WriteLine("--- QUESTION 1: RACE CONDITIONS ---");

            // 1. Trường hợp Lỗi (Không đồng bộ)
            sharedCounter = 0;
            Task[] tasks = new Task[5];
            for (int i = 0; i < 5; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        // Race condition: Đọc - Tăng - Ghi bị xen kẽ
                        sharedCounter++;
                    }
                });
            }
            await Task.WhenAll(tasks);
            Console.WriteLine($"[Unsafe] Ket qua (Mong doi 5000): {sharedCounter} -> SAI (Do Race Condition)");

            // 2. Fix bằng 'lock'
            sharedCounter = 0;
            for (int i = 0; i < 5; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        lock (lockObject)
                        {
                            sharedCounter++;
                        }
                    }
                });
            }
            await Task.WhenAll(tasks);
            Console.WriteLine($"[Lock]   Ket qua (Mong doi 5000): {sharedCounter} -> DUNG");

            // 3. Fix bằng 'Interlocked' (Hiệu năng cao hơn cho số học)
            sharedCounter = 0;
            for (int i = 0; i < 5; i++)
            {
                tasks[i] = Task.Run(() =>
                {
                    for (int j = 0; j < 1000; j++)
                    {
                        Interlocked.Increment(ref sharedCounter);
                    }
                });
            }
            await Task.WhenAll(tasks);
            Console.WriteLine($"[Interlocked] Ket qua (Mong doi 5000): {sharedCounter} -> DUNG");
        }
    }
}