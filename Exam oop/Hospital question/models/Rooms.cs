namespace Exam_oop.Hospital_question.models;

public struct Room
{
    public int RoomNumber { get;  }
    public RoomType RoomType { get;}
    public bool IsOccupied { get;  }
    public Room(int roomNumber, RoomType roomType, bool isOccupied)
    {
        RoomNumber = roomNumber;
        RoomType = roomType;
        IsOccupied = isOccupied;
    }
    public Room Book()
    {
        return new Room(RoomNumber, RoomType, true);
    }
    public Room Release()
    {
        return new Room(RoomNumber, RoomType, false);
    }
    public override string ToString()
    {
        string status = IsOccupied ? "Occupied" : "Available";
        return $"Room {RoomNumber} - Type: {RoomType} - Status: {status}";
    }
}
