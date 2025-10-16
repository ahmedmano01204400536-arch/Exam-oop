using System.Security.Cryptography;

namespace Exam_oop.Hospital_question.models;

public class Patient : Person 
{
    public string Disease { get; set; }
    public DateTime AdmissionDate  { get; set; }
    public DateTime  DischargeDate { get; private set; }
    public bool IsAdmitted { get; private set; }
    public int? RoomNumber { get; private set; }
    public Patient(string id, string name, int age, Gender gender, string disease): base(id, name,age, gender)
    {
        Disease = disease;
        IsAdmitted = false;
        RoomNumber = null;
        AdmissionDate =default(DateTime);
        DischargeDate =default(DateTime);
    }
    public override void DisplayInfo()
    {
        Console.WriteLine($"Patient  Id {Id} \n Patient name {Name} \n Patient age {Age}\n Patient gender{Gender}\n disease {Disease}\n AdmissionDate{AdmissionDate}\n  DischargeDate{DischargeDate}\n Is Admitted {IsAdmitted} \n Room Number {RoomNumber}\n days duration{CalculateStayDuration()} ");
    }
    public void Admit(DateTime date , int roomNumber)
    {
        AdmissionDate= date;
        IsAdmitted = true;
        RoomNumber =roomNumber;
    }
    public void Discharge(DateTime date)
    {
        if (!IsAdmitted)
        {
            Console.WriteLine("Patient is not currently admitted.");
            return;
        }
        if (date < AdmissionDate)
        {
            Console.WriteLine("Discharge date cannot be earlier than admission date.");
            return;
        }

        DischargeDate = date;
        IsAdmitted= false;
    }
    public int CalculateStayDuration()
    {
        if (IsAdmitted == true) throw new Exception("Patient is still admitted");
        if (AdmissionDate ==default) throw new Exception("Patient was never admitted");
        int days = (DischargeDate - AdmissionDate).Days;
        return days;
    }
    public Patient DeepClone()
    {
        var clone = new Patient(Id, Name, Age, Gender, Disease);
        clone.AdmissionDate = this.AdmissionDate;
        clone.RoomNumber = this.RoomNumber;
        clone.DischargeDate = this.DischargeDate;
        clone.IsAdmitted = this.IsAdmitted;
        return clone;
    }
    public class StayDurationComparer : IComparer<Patient>
    {
        public int Compare(Patient? p1, Patient? p2)
        {
            if (p1 is null || p2 is null) return 0;
            return p1.CalculateStayDuration().CompareTo(p2.CalculateStayDuration());
        }
    }
}
