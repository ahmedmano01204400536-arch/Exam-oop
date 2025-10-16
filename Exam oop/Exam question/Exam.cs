namespace Exam_oop
{
    public abstract class Exam
    {
       
        public int Time { get; set; }
        public int NumberOfQuestions { get; set; }
        public Question[]? Questions { get; set; }
        protected Exam(int time, int numberOfQuestions, Question[]? questions)
        {
            Time = time;
            NumberOfQuestions = numberOfQuestions;
            Questions = questions;
        }


        public abstract void ShowExam();
    }
}
