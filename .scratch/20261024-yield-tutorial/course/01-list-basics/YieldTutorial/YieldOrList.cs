namespace YieldTutorial;

internal static class YieldOrList
{
    private static int computeCount = 0;

    public static void Run()
    {
        List<int> source = new List<int> { 1, 2, 3, 4 };

        Console.WriteLine("比較 1：只取第 1 個元素（部分消費）");

        Console.WriteLine("版本 A：yield 逐項提供");
        computeCount = 0;
        IEnumerable<int> yieldOnlyFirst = MultiplyByTenYield(source);
        foreach (int value in yieldOnlyFirst)
        {
            Console.WriteLine("[消費端] 取得 " + value + "，提前 break");
            break;
        }
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");

        Console.WriteLine("版本 B：先建立 List 再回傳");
        computeCount = 0;
        List<int> listOnlyFirst = MultiplyByTenList(source);
        foreach (int value in listOnlyFirst)
        {
            Console.WriteLine("[消費端] 取得 " + value + "，提前 break");
            break;
        }
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");

        Console.WriteLine("比較 2：完整走訪兩次（重複使用）");

        Console.WriteLine("版本 A：同一個 yield 序列走訪兩次");
        computeCount = 0;
        IEnumerable<int> yieldTwice = MultiplyByTenYield(source);
        PrintAll("第 1 次列舉", yieldTwice);
        PrintAll("第 2 次列舉", yieldTwice);
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");

        Console.WriteLine("版本 B：先 ToList() 保存結果，再走訪兩次");
        computeCount = 0;
        List<int> saved = MultiplyByTenYield(source).ToList();
        Console.WriteLine("[消費端] ToList() 完成，已保存 " + saved.Count + " 個結果，目前累計計算 " + computeCount + " 次");
        PrintAll("第 1 次列舉", saved);
        PrintAll("第 2 次列舉", saved);
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");

        Console.WriteLine("比較 3：ToList() 保存整數結果後，再修改來源清單");
        computeCount = 0;
        List<int> mutableSource = new List<int> { 1, 2, 3 };
        List<int> snapshot = MultiplyByTenYield(mutableSource).ToList();
        Console.WriteLine("[消費端] 來源執行 mutableSource.Add(4)");
        mutableSource.Add(4);
        PrintAll("走訪已保存的 snapshot", snapshot);
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");
    }

    public static void RunExerciseAnswer()
    {
        computeCount = 0;
        List<int> numbers = new List<int> { 1, 2, 3 };

        // 原本直接把 yield 序列走訪兩次；改為先用 ToList() 保存結果
        List<int> saved = MultiplyByTenYield(numbers).ToList();
        Console.WriteLine("[消費端] 已保存 " + saved.Count + " 個結果，第 1 個是 " + saved[0]);

        int sum = 0;
        foreach (int value in saved)
        {
            sum += value;
        }
        Console.WriteLine("[消費端] 總和 = " + sum);

        Console.WriteLine("[消費端] 兩次使用之間：numbers.Add(4)");
        numbers.Add(4);

        PrintAll("第 2 次使用 saved", saved);
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");
    }

    private static void PrintAll(string label, IEnumerable<int> sequence)
    {
        Console.WriteLine("[消費端] " + label);
        foreach (int value in sequence)
        {
            Console.WriteLine("[消費端] 取得 " + value);
        }
    }

    private static IEnumerable<int> MultiplyByTenYield(List<int> source)
    {
        Console.WriteLine("[產生端] yield：開始一次新的走訪");
        foreach (int n in source)
        {
            computeCount++;
            Console.WriteLine("[產生端] yield：計算 " + n + " * 10（第 " + computeCount + " 次計算）");
            yield return n * 10;
        }
    }

    private static List<int> MultiplyByTenList(List<int> source)
    {
        Console.WriteLine("[產生端] List：建立結果清單並一次算完");
        List<int> results = new List<int>();
        foreach (int n in source)
        {
            computeCount++;
            Console.WriteLine("[產生端] List：計算 " + n + " * 10（第 " + computeCount + " 次計算）");
            results.Add(n * 10);
        }
        return results;
    }
}
