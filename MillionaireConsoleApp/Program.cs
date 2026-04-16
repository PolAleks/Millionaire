namespace MillionaireConsoleApp
{
    public class Program
    {

        private static string[] optionLabels = { "A", "B", "C", "D" };

        static void Main(string[] args)
        {

            Console.WriteLine(new string('=', 50));
            Console.WriteLine("Кто хочет стать миллионером?");
            Console.WriteLine(new string('=', 50));

            Console.Write("Введите ваше имя: ");
            string playerName = (Console.ReadLine() ?? string.Empty).Trim();
            Console.WriteLine();

            Console.WriteLine($"Добро пожаловать, {playerName}!");
            Console.WriteLine("Введите A, B, C или D.");
            Console.WriteLine();

            var questions = QuestionBank.CreateDefaultQuestion();

            for (var questionIndex = 0; questionIndex < questions.Length; questionIndex++)
            {
                int questionNumber = questionIndex + 1;
                var question = questions[questionIndex];

                Console.WriteLine($"Вопрос {questionNumber} | Приз {question.PrizeAmount}");
                Console.WriteLine(question.Text);

                for (int i = 0; i < 4; i++)
                {
                    Console.WriteLine($"{optionLabels[i]}) {question.Options[i].Text}");

                }

                string userAnswer = Console.ReadLine().ToUpper();
                int userAnswerIndex = 0;

                switch (userAnswer)
                {
                    case "A": userAnswerIndex = 0; break;
                    case "B": userAnswerIndex = 1; break;
                    case "C": userAnswerIndex = 2; break;
                    case "D": userAnswerIndex = 3; break;
                }

                if (question.Options[userAnswerIndex].IsCorrect)
                {
                    Console.WriteLine("Верно");
                    Console.WriteLine($"Ваш текущий выигрыш: {question.PrizeAmount}");
                    Console.WriteLine();
                }
                else
                {
                    int correctAnswerIndex = Array.FindIndex(question.Options, op => op.IsCorrect);

                    Console.WriteLine($"Не верно, правильный ответ: {optionLabels[correctAnswerIndex]}");
                    Console.WriteLine("Игра окончена. Вы забираете 0 рублей.");
                    return;
                }
            }

            Console.WriteLine("Поздравлем! Вы прошли все вопросы.");
            Console.WriteLine("Вы выиграли 1 000 000 публей!");
        }
    }
}
