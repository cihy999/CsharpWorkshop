namespace ConcurrencyBasicsTutorial
{
    internal class Program
    {
        static void Main(string[] args)
        {
            // 共用入口：後續單元在此加入選項，各單元的程式放在自己的檔案中。
            string lesson = args.Length == 0 ? "01" : args[0];

            switch (lesson)
            {
                case "01":
                    CapturedVariables.Run();
                    break;
                case "01-answer":
                    CapturedVariables.RunExerciseAnswer();
                    break;
                case "02":
                    ConcurrencyModelsAndContextSwitching.Run();
                    break;
                case "02-answer":
                    ConcurrencyModelsAndContextSwitching.RunExerciseAnswer();
                    break;
                case "03":
                    RaceConditionAndCriticalSection.Run();
                    break;
                case "03-answer":
                    RaceConditionAndCriticalSection.RunExerciseAnswer();
                    break;
                case "04":
                    LockAndAntipatterns.Run();
                    break;
                case "04-answer":
                    LockAndAntipatterns.RunExerciseAnswer();
                    break;
                case "05":
                    MonitorAndDotnetLock.Run();
                    break;
                case "05-answer":
                    MonitorAndDotnetLock.RunExerciseAnswer();
                    break;
                case "06":
                    DeadlockAndIntegration.Run();
                    break;
                case "06-exercise":
                    DeadlockAndIntegrationExercise.Run();
                    break;
                case "06-answer":
                    DeadlockAndIntegration.RunExerciseAnswer();
                    break;
                default:
                    Console.Error.WriteLine("可用選項：01、01-answer、02、02-answer、03、03-answer、04、04-answer、05、05-answer、06、06-exercise、06-answer");
                    Environment.ExitCode = 1;
                    break;
            }
        }
    }
}
