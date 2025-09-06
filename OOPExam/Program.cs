
using System;
namespace OOPExam
{
    class Program
    {
        static void Main(string[] args)
        {

            Console.WriteLine("===== Create Your Exam =====");
            Console.Write("Enter number of questions: ");
            int numQuestions = int.Parse(Console.ReadLine());

            Question[] examQuestions = new Question[numQuestions];

            for (int i = 0; i < numQuestions; i++)
            {
                Console.WriteLine($"\nEnter details for Question {i + 1}:");
                Console.Write("Enter question type (1 = MCQ, 2 = True/False): ");
                int type = int.Parse(Console.ReadLine());

                Console.Write("Enter Header: ");
                string header = Console.ReadLine();

                Console.Write("Enter Body: ");
                string body = Console.ReadLine();

                Console.Write("Enter Mark: ");
                int mark = int.Parse(Console.ReadLine());

                if (type == 1) // MCQ
                {
                    Console.Write("Enter number of answers: ");
                    int numAnswers = int.Parse(Console.ReadLine());

                    Answer[] answers = new Answer[numAnswers];

                    for (int j = 0; j < numAnswers; j++)
                    {
                        Console.Write($"Enter text for answer {j + 1}: ");
                        string ansText = Console.ReadLine();
                        answers[j] = new Answer(j + 1, ansText);
                    }

                    Console.Write("Enter correct answer id: ");
                    int rightId = int.Parse(Console.ReadLine());
                    Answer right = Array.Find(answers, a => a.AnswerId == rightId);

                    examQuestions[i] = new MCQQuestion(header, body, mark, answers, right);
                }
                else if (type == 2) // True/False
                {
                    Console.Write("Enter correct answer (1 = True, 2 = False): ");
                    int right = int.Parse(Console.ReadLine());
                    Answer rightAnswer = new Answer(right, right == 1 ? "True" : "False");

                    examQuestions[i] = new TrueFalseQuestion(header, body, mark, rightAnswer);
                }
                else
                {
                    Console.WriteLine("Invalid type, skipping question...");
                }
            }

            Console.WriteLine("\n===== Exam Preview =====");
            foreach (var q in examQuestions)
            {
                q.ShowQuestion();
                Console.WriteLine();
            }
        }
    }
}