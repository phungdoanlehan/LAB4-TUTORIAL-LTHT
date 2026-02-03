using System;
using System.Threading.Tasks;

namespace LAB4_TUTORIAL_LTHT
{
    public class Question2
    {
        public static async Task Run()
        {
            Console.WriteLine("--- QUESTION 2: TASK COORDINATION ---");
            Console.WriteLine("Khoi tao 3 tasks voi thoi gian chay khac nhau...");

            Task t1 = SimulateWork("Task A (Clean Data)", 2000); // 2 giây
            Task t2 = SimulateWork("Task B (Fetch API)", 3000);  // 3 giây
            Task t3 = SimulateWork("Task C (Update UI)", 1000);  // 1 giây

            // Sử dụng Task.WhenAll để đợi tất cả xong
            Console.WriteLine(">> Main Thread: Dang doi cac task hoan thanh (Task.WhenAll)...");

            await Task.WhenAll(t1, t2, t3);

            Console.WriteLine(">> Main Thread: TAT CA DA XONG! Chuong trinh tiep tuc.");
        }

        static async Task SimulateWork(string name, int delayMs)
        {
            Console.WriteLine($"START: {name}");
            await Task.Delay(delayMs);
            Console.WriteLine($"DONE : {name}");
        }
    }
}