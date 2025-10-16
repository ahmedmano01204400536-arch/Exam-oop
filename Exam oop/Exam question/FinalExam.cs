namespace Exam_oop;

public class FinalExam : Exam
{
    public FinalExam(int time, int numberOfQuestions, Question[]? questions) : base(time, numberOfQuestions, questions)  { }

    public override void ShowExam()
    {
        Console.WriteLine(" final Exam ");
        Console.WriteLine($"Exam Duration: {Time} minutes");
        Console.WriteLine($"Number of Questions: {NumberOfQuestions}");

        if (Questions == null || Questions.Length == 0) 
        {
            Console.WriteLine("no question found");
            return; 
        }

        int question = 1;
        int totalScore = 0;
        int obtainedScore = 0;

        foreach (var q in Questions)
        {
            Console.WriteLine($"question {question++}");
            Console.WriteLine("you answer :");
            string?  studentAnswer = Console.ReadLine();
            totalScore += q.Mark;
            if (q is TrueFalseQuestion tf)
            {
                bool stAnswer = studentAnswer?.ToLower() == "true";
                if (stAnswer == tf.CorrectAnswer)
                {
                    obtainedScore += tf.Mark;
                }
                
                Console.WriteLine($"✔ Correct Answer: {(tf.CorrectAnswer ? "True" : "False")}\n");
                
            }
            else if (q is MCQQuestion mcq)
            {
                if (studentAnswer == mcq.CorrectAnswer?.AnswerId.ToString())
                    obtainedScore += mcq.Mark;

                Console.WriteLine($"✔ Correct Answer: {mcq.CorrectAnswer?.AnswerText}\n");
            }
        }
        Console.WriteLine($"Your Score: {obtainedScore}/{totalScore}");
    }
}
