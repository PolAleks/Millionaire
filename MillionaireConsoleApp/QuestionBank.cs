namespace MillionaireConsoleApp
{
    public class QuestionBank
    {
        public static Question[] CreateDefaultQuestion()
        {
            return [
                new Question{
                    Text = "Что хранит тип int в C#?",
                    PrizeAmount = 100,
                    Options = [
                        new Option() { Text = "Дробное число", IsCorrect = false},
                        new Option() { Text = "Целое число", IsCorrect = true },
                        new Option() { Text = "Текст", IsCorrect = false },
                        new Option() { Text = "Логическое значение", IsCorrect = false }]
                    },
                new Question{
                    Text = "Что делает Console.WriteLine()?",
                    PrizeAmount = 200,
                    Options = [
                        new Option() { Text = "Очищает консоль", IsCorrect = false},
                        new Option() { Text = "Считывает строку", IsCorrect = false },
                        new Option() { Text = "Завершает программу", IsCorrect = false },
                        new Option() { Text = "Выводит строку и переводит курсор на новую строку", IsCorrect = true }]
                    },
                    new Question{
                    Text = "Что вернёт выражение 5 / 2 для типа int?",
                    PrizeAmount = 300,
                    Options = [
                        new Option() { Text = "2", IsCorrect = true},
                        new Option() { Text = "2.5", IsCorrect = false },
                        new Option() { Text = "3", IsCorrect = false },
                        new Option() { Text = "Ошибка компиляции", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что делает оператор == ?",
                    PrizeAmount = 500,
                    Options = [
                        new Option() { Text = "Присваивает значение", IsCorrect = false},
                        new Option() { Text = "Сравнивает два значения", IsCorrect = true },
                        new Option() { Text = "Склеивает строки", IsCorrect = false },
                        new Option() { Text = "Увеличивает число на 1", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что означает цикл for?",
                    PrizeAmount = 1_000,
                    Options = [
                        new Option() { Text = "Проверка условия", IsCorrect = false},
                        new Option() { Text = "Создание массива", IsCorrect = false },
                        new Option() { Text = "Описание функции", IsCorrect = false },
                        new Option() { Text = "Цикл с известным количеством повторений", IsCorrect = true }]
                    },
                    new Question{
                    Text = "Что делает метод Add у List?",
                    PrizeAmount = 2_000,
                    Options = [
                        new Option() { Text = "Удаляет элемент", IsCorrect = false},
                        new Option() { Text = "Добавляет элемент", IsCorrect = true },
                        new Option() { Text = "Сортирует список", IsCorrect = false },
                        new Option() { Text = "Печатает список", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что является первым индексом в списке List?",
                    PrizeAmount = 4_000,
                    Options = [
                        new Option() { Text = "1", IsCorrect = false},
                        new Option() { Text = "-1", IsCorrect = false },
                        new Option() { Text = "0", IsCorrect = true },
                        new Option() { Text = "Зависит от длины списка", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что произойдёт при обращении к list[100], если элемента нет?",
                    PrizeAmount = 8_000,
                    Options = [
                        new Option() { Text = "Вернётся null", IsCorrect = false},
                        new Option() { Text = "Автоматически добавится элемент", IsCorrect = false },
                        new Option() { Text = "Произойдёт ошибка (исключение)", IsCorrect = true },
                        new Option() { Text = "Ничего не произойдёт", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что делает break внутри цикла?",
                    PrizeAmount = 16_000,
                    Options = [
                        new Option() { Text = "Переходит к следующей итерации", IsCorrect = false},
                        new Option() { Text = "Выходит из цикла", IsCorrect = true },
                        new Option() { Text = "Перезапускает программу", IsCorrect = false },
                        new Option() { Text = "Останавливает метод навсегда", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что делает continue внутри цикла?",
                    PrizeAmount = 32_000,
                    Options = [
                        new Option() { Text = "Полностью завершает цикл", IsCorrect = false},
                        new Option() { Text = "Пропускает текущую итерацию", IsCorrect = true },
                        new Option() { Text = "Удаляет элемент списка", IsCorrect = false },
                        new Option() { Text = "Создаёт новый цикл", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что хранится в переменной типа string?",
                    PrizeAmount = 64_000,
                    Options = [
                        new Option() { Text = "Целое число", IsCorrect = false},
                        new Option() { Text = "Массив чисел", IsCorrect = false },
                        new Option() { Text = "Дата", IsCorrect = false },
                        new Option() { Text = "Текст", IsCorrect = true }]
                    },
                    new Question{
                    Text = "Что можно сделать, чтобы сравнить строки без учёта регистра?",
                    PrizeAmount = 125_000,
                    Options = [
                        new Option() { Text = "Сравнить через ToLower()/ToUpper() обе строки", IsCorrect = true},
                        new Option() { Text = "Сравнивать только по длине", IsCorrect = false },
                        new Option() { Text = "Преобразовать строки в int", IsCorrect = false },
                        new Option() { Text = "Удалить пробелы и сравнить", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что лучше использовать для хранения пар ключ-значение?",
                    PrizeAmount = 250_000,
                    Options = [
                        new Option() { Text = "List", IsCorrect = false},
                        new Option() { Text = "Queue", IsCorrect = false },
                        new Option() { Text = "Dictionary", IsCorrect = true },
                        new Option() { Text = "Stack", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что делает метод Trim() у строки?",
                    PrizeAmount = 500_000,
                    Options = [
                        new Option() { Text = "Добавляет пробелы в начало", IsCorrect = false},
                        new Option() { Text = "Удаляет пробелы в начале и в конце", IsCorrect = true },
                        new Option() { Text = "Переводит строку в верхний регистр", IsCorrect = false },
                        new Option() { Text = "Заменяет все пробелы на точки", IsCorrect = false }]
                    },
                    new Question{
                    Text = "Что возвращает метод с типом void?",
                    PrizeAmount = 1_000_000,
                    Options = [
                        new Option() { Text = "0", IsCorrect = false},
                        new Option() { Text = "Пустую строку", IsCorrect = false },
                        new Option() { Text = "Ничего", IsCorrect = true },
                        new Option() { Text = "false", IsCorrect = false }]
            }];
        }
    }
}
