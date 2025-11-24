// See https://aka.ms/new-console-template for more information

using System.Collections.Concurrent;

//un-thread-safe
ConcurrentBag<int> numbers = new ConcurrentBag<int>();

object obj = new object();

await Parallel.ForAsync(0, 20, (index, token) =>
{
    numbers.Add(index);
    //lock (obj) { numbers.Add(index); }
    Console.WriteLine($"執行續編號:{Thread.CurrentThread.ManagedThreadId}, 輸出數字:{index}");

    return ValueTask.CompletedTask;
});

Console.WriteLine($"總資料筆數為:{numbers.Count}");
Console.WriteLine("迴圈完成!");