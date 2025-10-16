namespace Exam_oop.Hospital_question.models;
//Purpose: Represents a nurse working in a department.

public class Nurse : Person , IStaff
{
    
    public int ShiftHours {  get; set; }
    public Nurse( string? id, string? name, int age, Gender gender,int shiftHours) :base (id , name ,age,gender) 
    {
        ShiftHours = shiftHours;
    }
    public override string GetRole()
    {
        return "nurse";
    }
    public override void DisplayInfo()
    {
        Console.WriteLine($"Nurse name {Name} \n nurse Id {Id}\n age {Age} gender{Gender} total shift hours: {ShiftHours}nmonthly bonus: {CalculateMonthlyBonus()}");
    }
    public void PerformDuty()
    {
        Console.WriteLine($"nurse name {Name} was assisted patient... ");
    }
    public decimal CalculateMonthlyBonus()
    {
        if (ShiftHours > 160) return 1000;
        else return 500;
    }
}
