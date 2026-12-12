namespace YieldTutorial
{
    internal static class RoundFactsIntegration
    {
        private enum BattleResult
        {
            Draw,
            Win,
            Lose
        }

        private static class QuestVariableDefines
        {
            public const int RoundFactSelfLose = 101;
            public const int RoundFactSelfWin = 102;
            public const int RoundFactSelfPerfect = 103;
            public const int RoundFactOpponentRingOut = 104;
            public const int RoundFactTimeUp = 105;

            public static string GetName(int fact)
            {
                switch (fact)
                {
                    case RoundFactSelfLose:
                        return "RoundFactSelfLose";
                    case RoundFactSelfWin:
                        return "RoundFactSelfWin";
                    case RoundFactSelfPerfect:
                        return "RoundFactSelfPerfect";
                    case RoundFactOpponentRingOut:
                        return "RoundFactOpponentRingOut";
                    case RoundFactTimeUp:
                        return "RoundFactTimeUp";
                    default:
                        return "Unknown(" + fact + ")";
                }
            }
        }

        private sealed class FightingRoomBattleRoundData
        {
            public BattleResult Result { get; }
            public int CurrentHp { get; }
            public int MaxHp { get; }
            public bool OpponentRingOut { get; }
            public bool TimeUp { get; }

            public FightingRoomBattleRoundData(
                BattleResult result,
                int currentHp,
                int maxHp,
                bool opponentRingOut = false,
                bool timeUp = false)
            {
                if (maxHp <= 0)
                {
                    throw new ArgumentOutOfRangeException(nameof(maxHp), "MaxHp 必須大於 0。");
                }

                if (currentHp < 0 || currentHp > maxHp)
                {
                    throw new ArgumentOutOfRangeException(nameof(currentHp), "CurrentHp 必須介於 0 與 MaxHp 之間。");
                }

                Result = result;
                CurrentHp = currentHp;
                MaxHp = maxHp;
                OpponentRingOut = opponentRingOut;
                TimeUp = timeUp;
            }
        }

        public static void Run()
        {
            FightingRoomBattleRoundData drawRound = new FightingRoomBattleRoundData(
                BattleResult.Draw,
                currentHp: 50,
                maxHp: 100);

            FightingRoomBattleRoundData loseRound = new FightingRoomBattleRoundData(
                BattleResult.Lose,
                currentHp: 0,
                maxHp: 100);

            FightingRoomBattleRoundData perfectWinRound = new FightingRoomBattleRoundData(
                BattleResult.Win,
                currentHp: 100,
                maxHp: 100);

            FightingRoomBattleRoundData perfectRingOutWinRound = new FightingRoomBattleRoundData(
                BattleResult.Win,
                currentHp: 100,
                maxHp: 100,
                opponentRingOut: true);

            CompareRound("案例 1（0 個事實）：平手且未場外", drawRound, EnumerateRoundFacts, CollectRoundFacts);
            CompareRound("案例 2（1 個事實）：一般落敗", loseRound, EnumerateRoundFacts, CollectRoundFacts);
            CompareRound("案例 3（2 個事實）：滿血獲勝（未場外）", perfectWinRound, EnumerateRoundFacts, CollectRoundFacts);
            CompareRound("案例 4（3 個事實，原案例情境）：滿血獲勝且對手場外", perfectRingOutWinRound, EnumerateRoundFacts, CollectRoundFacts);
        }

        public static void RunExerciseAnswer()
        {
            FightingRoomBattleRoundData timeUpDraw = new FightingRoomBattleRoundData(
                BattleResult.Draw,
                currentHp: 50,
                maxHp: 100,
                opponentRingOut: false,
                timeUp: true);

            FightingRoomBattleRoundData timeUpPerfectWin = new FightingRoomBattleRoundData(
                BattleResult.Win,
                currentHp: 100,
                maxHp: 100,
                opponentRingOut: false,
                timeUp: true);

            FightingRoomBattleRoundData timeUpLose = new FightingRoomBattleRoundData(
                BattleResult.Lose,
                currentHp: 20,
                maxHp: 100,
                opponentRingOut: false,
                timeUp: true);

            CompareRound("練習案例 1（1 個事實）：平手且時間到", timeUpDraw, EnumerateRoundFactsWithTimeUp, CollectRoundFactsWithTimeUp);
            CompareRound("練習案例 2（3 個事實）：滿血獲勝且時間到", timeUpPerfectWin, EnumerateRoundFactsWithTimeUp, CollectRoundFactsWithTimeUp);
            CompareRound("練習案例 3（2 個事實）：落敗且時間到", timeUpLose, EnumerateRoundFactsWithTimeUp, CollectRoundFactsWithTimeUp);
        }

        private static IEnumerable<int> EnumerateRoundFacts(FightingRoomBattleRoundData round)
        {
            if (round.Result == BattleResult.Lose)
            {
                yield return QuestVariableDefines.RoundFactSelfLose;
            }
            else if (round.Result == BattleResult.Win)
            {
                yield return QuestVariableDefines.RoundFactSelfWin;
                if (round.CurrentHp == round.MaxHp)
                {
                    yield return QuestVariableDefines.RoundFactSelfPerfect;
                }
            }

            if (round.OpponentRingOut)
            {
                yield return QuestVariableDefines.RoundFactOpponentRingOut;
            }
        }

        private static List<int> CollectRoundFacts(FightingRoomBattleRoundData round)
        {
            List<int> facts = new List<int>();

            if (round.Result == BattleResult.Lose)
            {
                facts.Add(QuestVariableDefines.RoundFactSelfLose);
            }
            else if (round.Result == BattleResult.Win)
            {
                facts.Add(QuestVariableDefines.RoundFactSelfWin);
                if (round.CurrentHp == round.MaxHp)
                {
                    facts.Add(QuestVariableDefines.RoundFactSelfPerfect);
                }
            }

            if (round.OpponentRingOut)
            {
                facts.Add(QuestVariableDefines.RoundFactOpponentRingOut);
            }

            return facts;
        }

        private static IEnumerable<int> EnumerateRoundFactsWithTimeUp(FightingRoomBattleRoundData round)
        {
            if (round.Result == BattleResult.Lose)
            {
                yield return QuestVariableDefines.RoundFactSelfLose;
            }
            else if (round.Result == BattleResult.Win)
            {
                yield return QuestVariableDefines.RoundFactSelfWin;
                if (round.CurrentHp == round.MaxHp)
                {
                    yield return QuestVariableDefines.RoundFactSelfPerfect;
                }
            }

            if (round.OpponentRingOut)
            {
                yield return QuestVariableDefines.RoundFactOpponentRingOut;
            }

            if (round.TimeUp)
            {
                yield return QuestVariableDefines.RoundFactTimeUp;
            }
        }

        private static List<int> CollectRoundFactsWithTimeUp(FightingRoomBattleRoundData round)
        {
            List<int> facts = new List<int>();

            if (round.Result == BattleResult.Lose)
            {
                facts.Add(QuestVariableDefines.RoundFactSelfLose);
            }
            else if (round.Result == BattleResult.Win)
            {
                facts.Add(QuestVariableDefines.RoundFactSelfWin);
                if (round.CurrentHp == round.MaxHp)
                {
                    facts.Add(QuestVariableDefines.RoundFactSelfPerfect);
                }
            }

            if (round.OpponentRingOut)
            {
                facts.Add(QuestVariableDefines.RoundFactOpponentRingOut);
            }

            if (round.TimeUp)
            {
                facts.Add(QuestVariableDefines.RoundFactTimeUp);
            }

            return facts;
        }

        private static void CompareRound(
            string title,
            FightingRoomBattleRoundData round,
            Func<FightingRoomBattleRoundData, IEnumerable<int>> yieldVersion,
            Func<FightingRoomBattleRoundData, List<int>> listVersion)
        {
            Console.WriteLine(title);

            List<int> yieldResults = new List<int>();
            Console.Write("  yield 版本：");
            foreach (int fact in yieldVersion(round))
            {
                yieldResults.Add(fact);
            }
            Console.WriteLine(FormatFacts(yieldResults));

            List<int> listResults = listVersion(round);
            Console.Write("  List  版本：");
            Console.WriteLine(FormatFacts(listResults));

            Console.WriteLine("  兩版本值序列相同：" + yieldResults.SequenceEqual(listResults));
        }

        private static string FormatFacts(List<int> facts)
        {
            if (facts.Count == 0)
            {
                return "（無事實）";
            }

            List<string> labels = new List<string>();
            foreach (int fact in facts)
            {
                labels.Add(QuestVariableDefines.GetName(fact) + " (" + fact + ")");
            }
            return string.Join(", ", labels);
        }
    }
}
