namespace Exam_oop.Hospital_question.models;

public interface IStaff
{
     int ShiftHours { get; set; }
    public void PerformDuty();
    public decimal CalculateMonthlyBonus();

}
