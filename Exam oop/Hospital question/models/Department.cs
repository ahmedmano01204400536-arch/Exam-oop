using System.ComponentModel;

namespace Exam_oop.Hospital_question.models;
//Purpose: Represents a hospital department.

public class Department 
{
    public string DepartmentName { get; set; }
    public Doctor HeadDoctor { get; set; }
    List<Doctor> Doctors;
    List<Nurse> Nurses;

    public Department(string departmentName, Doctor headDoctor)
    {
        if (headDoctor is null) Console.WriteLine("you must have a head doctor for your department");

        DepartmentName = departmentName;
        HeadDoctor = headDoctor;
    }
    public void DisplayDepartmentDetails()
    {
        foreach (Doctor doctor in Doctors)
        Console.WriteLine($"department name {DepartmentName} his head doctor is {HeadDoctor} and his doctors help him is {doctor} ");
    }
    public void AddDoctor(Doctor doctor)
    {
        if (doctor is null) throw new Exception("you must add doctor");
        Doctors.Add(doctor);
    }
    public void AddNurse(Nurse nurse)
    {
        if (nurse is null) throw new Exception("you must add nurse");
        Nurses.Add(nurse);
    }

}
