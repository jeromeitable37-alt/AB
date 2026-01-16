using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace finalab
{
    internal class Program
    {
      
            static Random rnd = new Random();

        // PATHS 

           static string ProjectRoot =
              Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName;

           static string QuizFilesPath =
            Path.Combine(ProjectRoot, "QuizFiles");

        static void Main(string[] args)
        {
            // Create folders para sa mga files (OUTSIDE DEBUG)
            Directory.CreateDirectory(QuizFilesPath);

            // mag crecreate ng csv with header
            CreateCsv(Path.Combine(QuizFilesPath, "Logs.csv"), "DateTime,Action");
            CreateCsv(Path.Combine(QuizFilesPath, "Users.csv"), "Name,StudentNumber,YearLevel,Date");
            CreateCsv(Path.Combine(QuizFilesPath, "Scores.csv"), "Name,StudentNumber,YearLevel,Subject,Score(20 Items),Date");
            CreateCsv(Path.Combine(QuizFilesPath, "Errors.csv"), "DateTime,ErrorMessage");

            LogActivity("Program started");

            // Quiz title
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================================================================================================");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("                                     WELCOME TO THE CLI QUIZ SYSTEM");
            Console.ResetColor();
            Console.ForegroundColor = ConsoleColor.Cyan;
            Console.WriteLine("========================================================================================================================");
            Console.ResetColor();

            // USER INPUT
            //Insert Try and Catch
            Console.Write("Enter Full Name: ");
            string name = Console.ReadLine();

            Console.Write("Enter Student Number: ");
            string studentNumber = Console.ReadLine();

            Console.Write("Enter Year Level: ");
            string yearLevel = Console.ReadLine();

            SaveUser(name, studentNumber, yearLevel);

            Console.Write("\nDo you want to take a quiz? (YES/NO): ");
            if (!IsYes(Console.ReadLine()))
            {
                EndProgram();
                return;
            }

            ShowInstructions();

            Dictionary<int, string> subjects = new Dictionary<int, string>
            {
                {1, "Programming"},
                {2, "Platform Technology"},
                {3, "Living in the IT Era"},
                {4, "Math Applications"},
                {5, "Introduction to Computing"}
            };

            HashSet<int> taken = new HashSet<int>();// hashnet for collection of  data para d maduplicate or maulit 

            while (taken.Count < subjects.Count)
            {
                Console.Clear();
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("AVAILABLE SUBJECTS:\n");
                Console.ResetColor();

                foreach (var s in subjects)
                    if (!taken.Contains(s.Key))
                        Console.WriteLine($"{s.Key}. {s.Value}");

                Console.Write("\nChoose subject number: ");
                if (!int.TryParse(Console.ReadLine(), out int choice) ||
                    !subjects.ContainsKey(choice) || taken.Contains(choice))
                {
                    Console.WriteLine("Invalid choice. Press any key...");
                    Console.ReadKey();
                    continue;
                }

                taken.Add(choice);
                RunQuiz(subjects[choice], name, studentNumber, yearLevel);

                if (taken.Count == subjects.Count) break;

                Console.Write("\nTake another quiz? (YES/NO): ");
                if (!IsYes(Console.ReadLine()))
                    break;
            }

            EndProgram();
        }

        // ================= QUIZ =================
        static void RunQuiz(string subject, string name, string studentNumber, string yearLevel)
        {
            Console.Clear(); // RESET SCREEN PER SUBJECT

            Console.WriteLine($"===== {subject.ToUpper()} QUIZ =====\n");

            List<Question> questions = QuestionBank.GetQuestions(subject);

            if (questions.Count == 0)
            {
                Console.WriteLine("No questions found.");
                LogError($"No questions for {subject}");
                Console.ReadKey();
                return;
            }

            // Randomize and take 20 (no repeat)
            questions = questions.OrderBy(q => rnd.Next())
                                 .Take(Math.Min(20, questions.Count))
                                 .ToList();

            int score = 0;
            int num = 1; //RESET NUMBER HERE

            foreach (var q in questions)
            {
                Console.WriteLine($"{num}. {q.Text}");

                if (q.Options != null && q.Options.Count > 0)


                {
                    foreach (var opt in q.Options)
                        Console.WriteLine("   " + opt);
                }

                Console.Write("Answer: ");
                string ans = Console.ReadLine().Trim();

                if (!string.IsNullOrEmpty(q.CorrectAnswer) &&
                    ans.Equals(q.CorrectAnswer, StringComparison.OrdinalIgnoreCase))
                {
                    score++;
                }

                Console.WriteLine();
                num++;
            }
            //Display all subject taken 
            DisplayResult(score);

            SaveScore(name, studentNumber, yearLevel, subject, score); // CSV
            SaveResult(
                name,
                studentNumber,
                yearLevel,
                subject,
                score,
                questions.Count
            ); // TXT 

            LogActivity($"{name} finished {subject}");
        }

        static void SaveResult(
            string name,
            string studentNumber,
            string yearLevel,
            string subject,
            int score,
            int totalQuestions
        )
        {
            try
            {
                string safeName = name.Replace(" ", "_");
                string date = DateTime.Now.ToString("yyyy-MM-dd");

                string fileName = Path.Combine(
                    QuizFilesPath,
                    $"{safeName}_{studentNumber}_{yearLevel}_{date}_Set{totalQuestions}.txt"
                );

                using (StreamWriter sw = new StreamWriter(fileName, false))
                {
                    sw.WriteLine("CLI QUIZ RESULT");
                    sw.WriteLine("======================================");
                    sw.WriteLine($"Name           : {name}");
                    sw.WriteLine($"Student Number : {studentNumber}");
                    sw.WriteLine($"Year Level     : {yearLevel}");
                    sw.WriteLine($"Subject        : {subject}");
                    sw.WriteLine($"Score          : {score}/{totalQuestions}");
                    sw.WriteLine($"Date Taken     : {DateTime.Now}");
                    sw.WriteLine("======================================");
                }
            }
            catch (Exception ex)
            {
                LogError("Failed to save quiz result: " + ex.Message);
            }
        }

        //  DISPLAY
        static void DisplayResult(int score)
        {
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine($"SCORE: {score}/20");

            if (score == 20) Console.WriteLine("Outstanding – Perfect!");
            else if (score >= 17) Console.WriteLine("Excellent");
            else if (score >= 14) Console.WriteLine("Very Good");
            else if (score >= 10) Console.WriteLine("Good");
            else Console.WriteLine("Better Luck Next Time");

            Console.ResetColor();
        }

        // CSV HELPERS
        static void CreateCsv(string path, string header)
        {
            if (!File.Exists(path))
                File.WriteAllText(path, header + Environment.NewLine);
        }

        static void SaveUser(string name, string studentNumber, string yearLevel)
        {
            File.AppendAllText(
                Path.Combine(QuizFilesPath, "Users.csv"),
                $"{name},{studentNumber},{yearLevel},{DateTime.Now:yyyy-MM-dd}\n");
        }

        static void SaveScore(string name, string studentNumber, string yearLevel, string subject, int score)
        {
            File.AppendAllText(
                Path.Combine(QuizFilesPath, "Scores.csv"),
                $"{name},{studentNumber},{yearLevel},{subject},'{score}/20,{DateTime.Now:yyyy-MM-dd}\n");
        }

        public static void LogActivity(string message)
        {
            File.AppendAllText(
                Path.Combine(QuizFilesPath, "Logs.csv"),
                $"{DateTime.Now},{message}{Environment.NewLine}");
        }

        public static void LogError(string message)
        {
            File.AppendAllText(
                Path.Combine(QuizFilesPath, "Errors.csv"),
                $"{DateTime.Now},{message}{Environment.NewLine}");
        }

        static bool IsYes(string input)
        {
            string v = input.Trim().ToUpper();
            return v == "Y" || v == "YES";
        }

        static void ShowInstructions()
        {
            Console.Clear();
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("================ INSTRUCTIONS ================");
            Console.ResetColor();
            Console.WriteLine("• This is a CLI-based quiz simulation.");
            Console.WriteLine("• Each quiz contains randomized questions.");
            Console.WriteLine("• Answer carefully each item");
            Console.WriteLine("• No going back to the previous question.");
            Console.WriteLine("• Your score will be recorded automatically.");
            Console.ForegroundColor = ConsoleColor.Yellow;
            Console.WriteLine("==============================================");
            Console.ResetColor();
            Console.WriteLine("Press any key to continue...");
            Console.ReadKey();
        }

        static void EndProgram()
        {
            Console.WriteLine("\nThank you for taking an interest in this Quiz Taking Program. ");
            Console.WriteLine("Created By:");
            Console.WriteLine("     Jerome Itable");
            Console.WriteLine("     Marjorie Pinto");
            Console.WriteLine("     Cielo Ramirez");
            Console.WriteLine("     Shaira Gale");
            Console.WriteLine("     Abby Clarion");
            Console.WriteLine("");
            Console.WriteLine("Submitted to: Jairuz Paulo Saure");
            Console.WriteLine("Press any key to exit...");
            Console.ReadKey();
            LogActivity("Program ended");
        }
    }

    // QUESTION MODEL
    class Question
    {
        public string Text { get; set; }
        public List<string> Options { get; set; } = new List<string>();
        public string CorrectAnswer { get; set; }
    }

    // QUESTION BANK 
    static class QuestionBank
    {
        static Random rnd = new Random();

        public static List<Question> GetQuestions(string subject)
        {
            List<Question> list = new List<Question>();

            // FIXED PATH (OUTSIDE DEBUG)
            string path = Path.Combine(
                Directory.GetParent(AppDomain.CurrentDomain.BaseDirectory).Parent.Parent.FullName,
                "DATA",
                "Questionaire.csv"
            );

            try
            {
                using (StreamReader sr = new StreamReader(path))
                {
                    sr.ReadLine(); // skip header

                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        if (string.IsNullOrWhiteSpace(line))
                            continue;

                        var parts = ParseCsvLine(line);

                        if (parts.Count != 7)
                            continue;

                        if (!parts[0].Trim().Equals(subject, StringComparison.OrdinalIgnoreCase))
                            continue;

                        var options = new List<(string key, string text)>();

                        if (!string.IsNullOrWhiteSpace(parts[2])) options.Add(("A", parts[2]));
                        if (!string.IsNullOrWhiteSpace(parts[3])) options.Add(("B", parts[3]));
                        if (!string.IsNullOrWhiteSpace(parts[4])) options.Add(("C", parts[4]));
                        if (!string.IsNullOrWhiteSpace(parts[5])) options.Add(("D", parts[5]));

                        if (options.Count > 0)
                        {
                            options = options.OrderBy(x => rnd.Next()).ToList();

                            char letter = 'A';
                            string correct = "";
                            List<string> display = new List<string>();

                            foreach (var opt in options)
                            {
                                display.Add($"{letter}. {opt.text}");
                                if (opt.key.Equals(parts[6].Trim(), StringComparison.OrdinalIgnoreCase))
                                    correct = letter.ToString();
                                letter++;
                            }

                            list.Add(new Question
                            {
                                Text = parts[1].Trim(),
                                Options = display,
                                CorrectAnswer = correct
                            });
                        }
                        else
                        {
                            list.Add(new Question
                            {
                                Text = parts[1].Trim(),
                                Options = new List<string>(),
                                CorrectAnswer = parts[6].Trim()
                            });
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                Program.LogError(ex.Message);
            }

            return list;
        }

        private static List<string> ParseCsvLine(string line)
        {
            List<string> result = new List<string>();
            bool inQuotes = false;
            string value = "";

            foreach (char c in line)
            {
                if (c == '"')
                    inQuotes = !inQuotes;
                else if (c == ',' && !inQuotes)
                {
                    result.Add(value);
                    value = "";
                }
                else
                    value += c;
            }

            result.Add(value);
            return result;
        }
    }
}