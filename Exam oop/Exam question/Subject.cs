namespace Exam_oop;

public class Subject
{
  

    public int SubjectId { get; set; }
    public string? SubjectName { get; set; }
    public Exam? Exam { get; set; }
    public Subject(int subjectId, string? subjectName)
    {
        SubjectId = subjectId;
        SubjectName = subjectName;
        
    }
    public void AssignExam(Exam exam)
    {
        Exam = exam;
    }
    public void ShowSubjectExam()
    {
        Console.WriteLine($"Subject: {SubjectName} (ID: {SubjectId})");

        if (Exam == null)
            Console.WriteLine("No exam assigned yet!");
        else
            Exam.ShowExam();
    }

}
