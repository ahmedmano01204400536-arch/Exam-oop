namespace Exam_oop
{
    public class TrueFalseQuestion : Question
    {
        public bool CorrectAnswer { get; set; }

        public TrueFalseQuestion(string? header, string? body, int mark, bool correctAnswer)
      : base(header, body, mark)
        {
            CorrectAnswer = correctAnswer;
        }

        public override void DisplayQuestion()
        {
            Console.WriteLine($"[True/False Question] {Header}");
            Console.WriteLine($"{Body}");
            Console.WriteLine("1) True");
            Console.WriteLine("2) False");
        }

    }
}
