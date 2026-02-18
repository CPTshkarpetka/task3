namespace Program;

public class Gradebook
{
    private List<Student> _students;

    public Gradebook()
    {
        _students = new List<Student>();
    }
    
    public Gradebook(List<Student> students)
    {
        _students = students;
    }

    public void AddStudent(Student student)
    {
        _students.Add(student);
    }
    
    public int GetStudentCount =>  _students.Count();
    
    public Student FindStudentById(string id)
    {
        foreach (var student in _students)
        {
            if (student.StudentId == id)
            {
                return student;
            }
        }
        return null;
    }

    public Student GetTopStudent()
    {
        return _students.OrderByDescending(x => x.GetAverageGrade())
            .FirstOrDefault();
    }
}
