using System.Collections.Generic;

namespace Exam_oop.Hospital_question.models;
//Purpose: Holds all hospital data (acts as in-memory storage).

public static class Hospital
{
    public static List<Department> Departments;
    public static List<Doctor> Doctors;
    public static List<Nurse> Nurses;
    public static List<Patient> Patients;
    public static List<Room> Rooms;

    static Hospital()
    {
        Departments = new List<Department>();
        Doctors = new List<Doctor>();   
        Nurses = new List<Nurse>();
        Patients = new List<Patient>();
        Rooms = new List<Room>();
        Rooms.Add(new Room(101, RoomType.Single, false));
        Rooms.Add(new Room(102, RoomType.Double, false));
        Rooms.Add(new Room(103, RoomType.Single, false));
        Rooms.Add(new Room(104, RoomType.Double, false));
    }
    public static void AddDepartment(Department dep)
    {
        if (dep == null)
            throw new ArgumentNullException(nameof(dep), "Department cannot be null");

        Departments.Add(dep);
    }
    public static IEnumerable<Department> ListDepartments()
    {
        if (Departments.Count == 0)
            Console.WriteLine("No departments found.");

        return Departments;
    }
    public static int? BookAnyAvailableRoom(RoomType? preferred = null)
    {
        var availableRoom = Rooms.FirstOrDefault(r =>
            !r.IsOccupied && (preferred == null || r.RoomType == preferred));

        if (availableRoom.RoomNumber == 0)
            return null;

        var bookedRoom = availableRoom.Book();

        Rooms.Remove(availableRoom);
        Rooms.Add(bookedRoom);

        return bookedRoom.RoomNumber;
    }

}
