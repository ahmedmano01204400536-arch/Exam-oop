namespace Exam_oop
{
    public class PracticalExam : Exam
    {
        public PracticalExam(int time, int numberOfQuestions, Question[]? questions)
            : base(time, numberOfQuestions, questions) { }
        
        public override void ShowExam()
        {
            Console.WriteLine(" Practical Exam ");
            Console.WriteLine($"Exam Duration: {Time} minutes");
            Console.WriteLine($"Number of Questions: {NumberOfQuestions}");

            if (Questions ==null || Questions.Length == 0)
            {
                Console.WriteLine("No questions found!");
                return;
            }

            int questionNumber = 1;

            foreach (var q in Questions)
            {
                Console.WriteLine($"Question {questionNumber++}:");
                q.DisplayQuestion();
                Console.Write("Your Answer: ");
                string? studentAnswer = Console.ReadLine();

                
                if (q is TrueFalseQuestion tf)
                {
                    Console.WriteLine($"✔ Correct Answer: {(tf.CorrectAnswer?"True" : "False")}\n");
                }
                else if (q is MCQQuestion mcq)
                {
                    Console.WriteLine($"✔ Correct Answer: {mcq.CorrectAnswer?.AnswerText}\n");
                }
                
            }

            Console.WriteLine("End of Practical Exam ");
        }
    }
}
