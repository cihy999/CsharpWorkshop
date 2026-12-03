namespace YieldTutorial;

internal static class RepeatedEnumeration
{
    private static int computeCount = 0;

    public static void Run()
    {
        Console.WriteLine("情境 1：固定輸入，同一個序列列舉兩次");
        computeCount = 0;
        List<int> fixedNumbers = new List<int> { 1, 2, 3 };
        IEnumerable<int> fixedSquares = Squares(fixedNumbers);
        PrintAll("第 1 次", fixedSquares);
        PrintAll("第 2 次", fixedSquares);
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");

        Console.WriteLine("情境 2：兩次列舉之間改變輸入");
        computeCount = 0;
        List<int> numbers = new List<int> { 1, 2, 3 };
        IEnumerable<int> squares = Squares(numbers);
        PrintAll("第 1 次", squares);
        Console.WriteLine("[消費端] 兩次列舉之間：numbers.Add(4)");
        numbers.Add(4);
        PrintAll("第 2 次", squares);
        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");

        Console.WriteLine("情境 3：同一個序列取得兩個列舉器");
        computeCount = 0;
        IEnumerable<int> shared = Squares(new List<int> { 1, 2, 3 });
        using (IEnumerator<int> first = shared.GetEnumerator())
        {
            Advance("first", first);
            Advance("first", first);

            using (IEnumerator<int> second = shared.GetEnumerator())
            {
                Advance("second", second);
            }

            Advance("first", first);
        }

        Console.WriteLine("對照：列舉期間修改 List（另一種情境）");
        computeCount = 0;
        List<int> source = new List<int> { 1, 2, 3 };
        try
        {
            foreach (int value in Squares(source))
            {
                Console.WriteLine("[消費端] 取得 " + value + "，在列舉期間執行 source.Add(99)");
                source.Add(99);
            }
        }
        catch (InvalidOperationException)
        {
            Console.WriteLine("[消費端] 要求下一個元素時擲出 InvalidOperationException");
        }
    }

    public static void RunExerciseAnswer()
    {
        computeCount = 0;
        List<int> numbers = new List<int> { 1, 2, 3 };
        IEnumerable<int> squares = Squares(numbers);
        PrintAll("第 1 次", squares);

        Console.WriteLine("練習 A：numbers.Remove(2)，再 numbers.Add(5)");
        numbers.Remove(2);
        numbers.Add(5);
        PrintAll("第 2 次", squares);

        Console.WriteLine("練習 B：numbers = new List<int> { 7 }");
        numbers = new List<int> { 7 };
        PrintAll("第 3 次", squares);

        Console.WriteLine("[消費端] 累計計算 " + computeCount + " 次");
    }

    private static void PrintAll(string label, IEnumerable<int> sequence)
    {
        Console.WriteLine("[消費端] " + label + "列舉");
        foreach (int value in sequence)
        {
            Console.WriteLine("[消費端] 取得 " + value);
        }
    }

    private static void Advance(string name, IEnumerator<int> enumerator)
    {
        bool moved = enumerator.MoveNext();
        if (moved)
        {
            Console.WriteLine("[消費端] " + name + ".MoveNext() = True，Current = " + enumerator.Current);
        }
        else
        {
            Console.WriteLine("[消費端] " + name + ".MoveNext() = False，序列結束");
        }
    }

    private static IEnumerable<int> Squares(List<int> source)
    {
        Console.WriteLine("[產生端] 開始一次新的走訪");
        foreach (int n in source)
        {
            computeCount++;
            Console.WriteLine("[產生端] 計算 " + n + " 的平方（第 " + computeCount + " 次計算）");
            yield return n * n;
        }
    }
}
