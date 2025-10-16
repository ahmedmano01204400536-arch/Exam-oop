namespace Exam_oop.Hospital_question;

// Purpose: Represents a doctor in the hospital.

public sealed class Doctor : Person, IComparable<Doctor>
{
    public string? Specialization { get; set; }
    public decimal Salary { get; set; }
    public static int Count;
    public Doctor(string? specialization, decimal salary, string? id, string? name, int age, Gender gender)
        : base(id, name, age, gender)
    {
        if (salary <= 0)
        {
            throw new Exception("salary must be postive ");
        }
        Specialization = specialization;
        Salary = salary;
        Count++;
    }
    public override void DisplayInfo()
    {
        Console.WriteLine($"doctor Id {Id} \n doctor name {Name} \n doctor age {Age}\n doctor gender{Gender}\n doctor Specialization {Specialization}\ndoctor salary {Salary}\n ");
    }
    public override string GetRole()
    {
        return "Doctor";
    }
    public int CompareTo(Doctor? other)
    {
        if (other == null) return 1;
        if (this.Salary < other.Salary) return -1;
        if (this.Salary > other.Salary) return 1;
        if (this.Salary == other.Salary) return 0;
        return 0;
    }
    public static bool operator == (Doctor doctor1, Doctor doctor2)
    {
        if (doctor1 is null && doctor2 is null) return true;
        if (doctor1 is null || doctor2 is null ) return false;
        return doctor1.Id == doctor2.Id;
    }
    public static bool operator !=(Doctor doctor1, Doctor doctor2)
    {
        if (doctor1 is null&& doctor2 is null) return false;
        if (doctor1 is null || doctor2 is null) return true;
        return doctor1.Id != doctor2.Id;
    }



}
