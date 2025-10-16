namespace Exam_oop
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Answer a1 = new Answer(1, "C#", false);
            Answer a2 = new Answer(2, "Java", true);
            Answer a3 = new Answer(3, "Python", false);

            MCQQuestion q1 = new MCQQuestion(
                "Question 1",
                "Which language is platform-independent?",
                5,
                new Answer[] { a1, a2, a3 },
                a2
            );

            TrueFalseQuestion q2 = new TrueFalseQuestion(
                "Question 2",
                "C# supports OOP concepts.",
                5,
                true
            );

            Question[] examQuestions = new Question[] { q1, q2 };

            FinalExam finalExam = new FinalExam(30, examQuestions.Length, examQuestions);

            Subject subject = new Subject(101, "OOP");
            subject.AssignExam(finalExam);

            subject.ShowSubjectExam();

            Console.WriteLine("\nExam Finished. Press any key to exit...");
            Console.ReadKey();

        }
    }
}
