namespace Program;

public class Student
{
    private string _name;
    private readonly string _studentId;
    private List<int> _grades;
    
    public string Name
    {
        get => _name;
        set
        {
            if (string.IsNullOrEmpty(value))
                throw new Exception("Name cannot be empty");
            _name = value;
        }
    }
    public string StudentId
    {
        get => _studentId;
    }
    
    public Student(string name, string studentId)
    {
        Name =  name;
        _studentId = studentId;
    }

    public void AddGrade(int grade)
    {
        if (grade >= 0 && grade <= 100)
        {
            _grades.Add(grade);
        }
        else
        {
            throw new Exception("Grade must be between 0 and 100");
        }
    }

    public double GetAverageGrade()
    {
        if (_grades.Count != 0)
        {
            return _grades.Sum() / _grades.Count;
        }
        else
        {
            return 0;
        }
    }

    public int GetGradeCount() => _grades.Count();
}