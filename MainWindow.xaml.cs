using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;

namespace WpfProgrammingQuiz
{
    public partial class MainWindow : Window
    {
        // Класс для хранения вопроса и ответов
        public class Question
        {
            public string Text;
            public string[] Answers;
            public int CorrectAnswer;

            public Question(string text, string[] answers, int correct)
            {
                Text = text;
                Answers = answers;
                CorrectAnswer = correct;
            }
        }

        // Список вопросов для каждого языка
        private Dictionary<string, List<Question>> Tests = new Dictionary<string, List<Question>>();

        private string currentLanguage = "Python";

        private int questionIndex = 0;
        private int correctAnswers = 0;

        private bool answered = false;

        private int selectedAnswer = -1;

        public MainWindow()
        {
            InitializeComponent();

            // Вопросы по Python
            Tests["Python"] = new List<Question>()
            {
                new Question(
                    "Как вывести текст в Python?",
                    new string[] {"print()", "echo()", "write()"}, 0),

                new Question(
                    "Какой тип данных хранит целые числа?",
                    new string[] {"string", "int", "bool"}, 1),

                new Question(
                    "Как объявить функцию в Python?",
                    new string[] {"function", "def", "func"}, 1)
            };

            // Вопросы по PHP
            Tests["PHP"] = new List<Question>()
            {
                new Question(
                    "Как обозначается переменная в PHP?",
                    new string[] {"#", "$", "@"}, 1),

                new Question(
                    "Как открыть PHP-код?",
                    new string[] {"<php>", "<?php", "<script>"}, 1),

                new Question(
                    "Как вывести текст в PHP?",
                    new string[] {"echo", "printLine", "write"}, 0)
            };

            // Вопросы по C++
            Tests["C++"] = new List<Question>()
            {
                new Question(
                    "Какая функция запускает программу C++?",
                    new string[] {"start()", "Main()", "main()"}, 2),

                new Question(
                    "Как сравнить два значения?",
                    new string[] {"=", "==", "!="}, 1),

                new Question(
                    "Как подключить библиотеку iostream?",
                    new string[] {
                        "#include <iostream>",
                        "using iostream;",
                        "import iostream"
                    }, 0)
            };

            // При запуске подсвечиваем Python
            UpdateButtonColors(PythonButton);

            LoadQuestion();
        }

        // Сброс цвета всех кнопок
        private void ResetButtons()
        {
            Brush lightOrange =
                new SolidColorBrush(Color.FromRgb(255, 200, 117));

            PythonButton.Background = lightOrange;
            PHPButton.Background = lightOrange;
            CPPButton.Background = lightOrange;
            SettingsButton.Background = lightOrange;
        }

        // Подсветка выбранной кнопки
        private void UpdateButtonColors(Button selectedButton)
        {
            ResetButtons();

            selectedButton.Background = Brushes.Orange;
        }

        // Загрузка вопроса
        private void LoadQuestion()
        {
            List<Question> questions = Tests[currentLanguage];

            // Проверяем окончание теста
            if (questionIndex >= questions.Count)
            {
                QuestionNumber.Text = "Тест завершён";

                QuestionText.Text =
                    "Ваш результат: " +
                    correctAnswers + " из " + questions.Count;

                Answer1.Visibility = Visibility.Collapsed;
                Answer2.Visibility = Visibility.Collapsed;
                Answer3.Visibility = Visibility.Collapsed;

                ResultText.Text =
                    "Поздравляем с завершением теста!";

                SendButton.Content = "Начать заново";

                return;
            }

            Question q = questions[questionIndex];

            QuestionNumber.Text =
                "Вопрос №" + (questionIndex + 1);

            QuestionText.Text = q.Text;

            Answer1.Content = q.Answers[0];
            Answer2.Content = q.Answers[1];
            Answer3.Content = q.Answers[2];

            Answer1.Visibility = Visibility.Visible;
            Answer2.Visibility = Visibility.Visible;
            Answer3.Visibility = Visibility.Visible;

            Answer1.IsChecked = false;
            Answer2.IsChecked = false;
            Answer3.IsChecked = false;

            selectedAnswer = -1;
            answered = false;

            ResultText.Text = "";

            SendButton.Content = "Отправить";

            ScoreText.Text =
                "Правильных ответов: " + correctAnswers;
        }

        // Проверка ответа
        private void Send_Click(object sender, RoutedEventArgs e)
        {
            List<Question> questions = Tests[currentLanguage];

            // Если тест завершён, начинаем заново
            if (questionIndex >= questions.Count)
            {
                RestartTest();
                return;
            }

            // Проверяем выбранный вариант
            if (!answered)
            {
                if (Answer1.IsChecked == true)
                    selectedAnswer = 0;

                if (Answer2.IsChecked == true)
                    selectedAnswer = 1;

                if (Answer3.IsChecked == true)
                    selectedAnswer = 2;

                // Если ответ не выбран
                if (selectedAnswer == -1)
                {
                    ResultText.Text =
                        "Выберите один из вариантов ответа!";

                    return;
                }

                Question q = questions[questionIndex];

                // Проверяем правильность
                if (selectedAnswer == q.CorrectAnswer)
                {
                    correctAnswers++;

                    ResultText.Text = "Правильно!";
                }
                else
                {
                    ResultText.Text =
                        "Неправильно! Правильный ответ: " +
                        q.Answers[q.CorrectAnswer];
                }

                answered = true;

                ScoreText.Text =
                    "Правильных ответов: " + correctAnswers;

                SendButton.Content = "Следующий вопрос";
            }
            else
            {
                questionIndex++;

                LoadQuestion();
            }
        }

        // Перезапуск теста
        private void RestartTest()
        {
            questionIndex = 0;
            correctAnswers = 0;
            answered = false;
            selectedAnswer = -1;

            LoadQuestion();
        }

        // Переключение языка
        private void ChangeLanguage(string language, Button button)
        {
            currentLanguage = language;

            // Подсвечиваем выбранную кнопку
            UpdateButtonColors(button);

            // Перезапускаем тест
            RestartTest();
        }

        // Кнопка Python
        private void Python_Click(object sender, RoutedEventArgs e)
        {
            ChangeLanguage("Python", PythonButton);
        }

        // Кнопка PHP
        private void PHP_Click(object sender, RoutedEventArgs e)
        {
            ChangeLanguage("PHP", PHPButton);
        }

        // Кнопка C++
        private void CPP_Click(object sender, RoutedEventArgs e)
        {
            ChangeLanguage("C++", CPPButton);
        }

        // Кнопка настроек
        private void Settings_Click(object sender, RoutedEventArgs e)
        {
            // Подсвечиваем настройки
            UpdateButtonColors(SettingsButton);

            MessageBox.Show(
                "Тестирование на знание программирования.\n\n" +
                "Доступные языки: Python, PHP, C++.\n" +
                "Количество вопросов: 3.",
                "Настройки",
                MessageBoxButton.OK,
                MessageBoxImage.Information);
        }
    }
}