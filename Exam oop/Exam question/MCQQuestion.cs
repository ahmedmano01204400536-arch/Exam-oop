namespace Exam_oop
{
    public class MCQQuestion : Question
    {
        public Answer[]? Answers { get; set; }
        public Answer? CorrectAnswer { get; set; }
        public MCQQuestion(string? header, string? body, int mark, Answer[]? answers, Answer? correctAnswer) : base(header, body, mark)
        {
            Answers = answers;
            CorrectAnswer = correctAnswer;
        }
        public override void DisplayQuestion()
        {
            Console.WriteLine($"[MCQ Question] {Header}");
            Console.WriteLine($"{Body}");

            foreach (var ans in Answers) 
            {
                Console.WriteLine($"({ans.AnswerId}) {ans.AnswerText}");
            }
        }

    }
}
