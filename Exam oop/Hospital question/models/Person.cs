namespace Exam_oop.Hospital_question
{
    //Purpose: Base class for all people in the hospital.

    public abstract class Person
    {
        public string? Id { get; protected set; }
        public string? Name { get; protected set; }
        public int Age { get; protected set; }
        public Gender Gender { get; protected set; }

        static Person()
        {
            Console.WriteLine("Hospital System Starting...");
        }

        protected Person(string? id, string? name, int age, Gender gender)
        {
            if (age <= 0)
                throw new Exception("Age must be positive");

            Id = id;
            Name = name;
            Age = age;
            Gender = gender;
        }

        public abstract void DisplayInfo();

        public virtual string GetRole()
        {
            return "Person";
        }
    }
}
