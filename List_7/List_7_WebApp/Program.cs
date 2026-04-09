using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;

Task1();
System.Console.WriteLine("=========================================");
Task2();
System.Console.WriteLine("=========================================");
Task2(genderSplit: true);
System.Console.WriteLine("=========================================");
Task3();
System.Console.WriteLine("=========================================");
Task4();

static void Task1(int groupSize=3)
{
    if(groupSize < 0)
    {
        System.Console.WriteLine("Group size must be >0. Reverting to default groupSize");
        groupSize = 3;
    }

    var resStuds = Generator.GenerateStudentsWithTopicsEasy()
        .OrderBy(s => s.Name)
        .ThenBy(s => s.Index)
        .Select((s, pos) => new
        {
            value = s,
            groupId = pos / groupSize
        })
        .GroupBy(u => u.groupId);

    foreach (var group in resStuds)
    {
        group.ToList().ForEach(s => System.Console.WriteLine(s.value));
        System.Console.WriteLine("==================");
    }
}

static void Task2(bool genderSplit=false)
{
    if (!genderSplit)
    {
        var resTopics = Generator.GenerateStudentsWithTopicsEasy()
            .SelectMany(s => s.Topics)
            .GroupBy(t => t)
            .Select(g => new
            {
                name = g.Key,
                size = g.Count()
            })
            .OrderBy(g => g.size);
        foreach (var topic in resTopics)
        {
            System.Console.WriteLine($"{topic.name}: {topic.size}");
        }
    }
    else
    {
        var resTopics = Generator.GenerateStudentsWithTopicsEasy()
            .GroupBy(s => s.Gender)
            .Select(genderGroup => new
            {
                gender = genderGroup.Key,
                topicList = genderGroup
                    .SelectMany(s => s.Topics)
                    .GroupBy(t => t)
                    .Select(g => new
                    {
                        name = g.Key,
                        size = g.Count()
                    })
                    .OrderBy(g => g.size)
            });

        foreach (var genderGroup in resTopics)
        {
            System.Console.WriteLine($"{genderGroup.gender}:");
            foreach (var topic in genderGroup.topicList)
            {
                System.Console.WriteLine($"{topic.name}: {topic.size}");
            }
        }
    }
}

static void Task3()
{
    List<StudentWithTopics> generatedStudents = Generator.GenerateStudentsWithTopicsEasy();
    TransformToStudent(generatedStudents);
    System.Console.WriteLine("=========================================");
    TransformToStudentToTopic(generatedStudents);
}

static void Task4()
{
    Assembly currentAssembly = typeof(Program).Assembly;
    string asmbString = currentAssembly.GetName().Name;
    string typeString = "Adder";

    Type adderType = currentAssembly.GetType(typeString);

    object adder1 = Activator.CreateInstance(assemblyName: asmbString, typeName: typeString).Unwrap(); // need to unwrap, because CreateInstance(string, string) returns an object handle that needs to be unwrapped

    MethodInfo addMethod = adderType.GetMethod("Add", new Type[] {typeof(int), typeof(int)});
    object[] parameters = new object[] {9, 10};
    object addResult = addMethod.Invoke(adder1, parameters);

    System.Console.WriteLine($"Sum result: {addResult}");
}

static void TransformToStudent(List<StudentWithTopics> students)
{
    List<string> topicNames = students
        .SelectMany(s => s.Topics)
        .Distinct()
        .ToList();

    List<Topic> topicList = topicNames
        .Select((t, pos) => new Topic(pos, t))
        .ToList();

    System.Console.WriteLine("Topics with ids:");
    topicList.ForEach(System.Console.WriteLine);
    System.Console.WriteLine("=============");
    
    //generating dict for fast topic retrieval by index
    Dictionary<string, int> topicDict  = topicList
        .ToDictionary(t => t.Name, t => t.Id);

    List<Student> transformedStudents = students
        .Select(s => new Student(
            s.Id,
            s.Index,
            s.Name,
            s.Gender,
            s.Active,
            s.DepartmentId,
            s.Topics
                .Select(t => topicDict[t])
                .ToList()
        ))
        .ToList();
    
    transformedStudents.ForEach(System.Console.WriteLine);
}

static void TransformToStudentToTopic(List<StudentWithTopics> students)
{
    List<string> topicNames = students
        .SelectMany(s => s.Topics)
        .Distinct()
        .ToList();
    
    List<Topic> topicList = topicNames
        .Select((t, pos) => new Topic(pos, t))
        .ToList();

    Dictionary<string, int> topicDict = topicList
        .ToDictionary(t => t.Name, t => t.Id);

    Dictionary<int, string> topicIdDict = topicList
        .ToDictionary(t => t.Id, t => t.Name);

    List<Student> newStudents = students
        .Select(s => new Student(
            s.Id,
            s.Index,
            s.Name,
            s.Gender,
            s.Active,
            s.DepartmentId,
            new List<int>() // the students' topics will be stored in StudentsToTopics
        ))
        .ToList();

    Dictionary<int, Student> newStudDict = students
        .ToDictionary(s => s.Id, s => new Student(
            s.Id,
            s.Index,
            s.Name,
            s.Gender,
            s.Active,
            s.DepartmentId,
            new List<int>()
        ));
    
    List<StudentToTopic> studentTopics = students
        .SelectMany(s => s.Topics,
            (stud, topicName) => new StudentToTopic(stud.Id, topicDict[topicName])    
        )
        .OrderBy(stt => stt.StudentId) // to ensure students are listed in order
        .ToList();

    foreach (StudentToTopic stt in studentTopics)
    {
        System.Console.WriteLine($"{newStudDict[stt.StudentId]} - {topicIdDict[stt.TopicId]}");
    }
}
public enum Gender
{
    Female,
    Male
}

public class Department(int id, string name)
{
    public int Id { get; set; } = id;
    public String Name { get; set; } = name;

    public override string ToString()
    {
        return $"{Id,2}), {Name,16}";
    }

}

public class Adder
{
    private int _result;
    
    public Adder()
    {
        _result = 0;
        System.Console.WriteLine("Created instance of adder");
    }
    public int Add(int a, int b)
    {
        _result = a+b;
        return _result;
    }
    public override string ToString()
    {
        return $"{_result}";
    }
}

public class Topic(int id, string name)
{
    public int Id {get; set;} = id;
    public string Name {get; set;} = name;
    public override string ToString()
    {
        string result = $"Topic: {Name}, id: {id}";
        return result;
    }
}

public class Student(int id, int index, string name, Gender gender, bool active, int departmentId, List<int> topicIds)
{
    public int Id {get; set; } = id;
    public int Index {get; set;} = index;
    public string Name {get; set;} = name;
    public Gender Gender {get; set;} = gender;
    public bool Active {get; set;} = active;
    public int DepartmentId {get; set;} = departmentId;
    public List<int> Topics = topicIds;
    public override string ToString()
    {
        var result = $"{Id,2}) {Index,5}, {Name,11}, {Gender,6},{(Active ? "active" : "no active"),9},{DepartmentId,2}, topics: ";
        foreach (var topicId in Topics)
            result += topicId + ", ";
        return result;
    }
}

public class StudentToTopic(int studentId, int topicId)
{
    public int StudentId {get; set;} = studentId;
    public int TopicId {get; set;} = topicId;
}

public class StudentWithTopics(int id, int index, string name, Gender gender, bool active,
    int departmentId, List<string> topics)
{
    public int Id { get; set; } = id;
    public int Index { get; set; } = index;
    public string Name { get; set; } = name;
    public Gender Gender { get; set; } = gender;
    public bool Active { get; set; } = active;
    public int DepartmentId { get; set; } = departmentId;

    public List<string> Topics { get; set; } = topics;

    public override string ToString()
    {
        var result = $"{Id,2}) {Index,5}, {Name,11}, {Gender,6},{(Active ? "active" : "no active"),9},{DepartmentId,2}, topics: ";
        foreach (var str in Topics)
            result += str + ", ";
        return result;
    }
}
public static class Generator
{
    public static int[] GenerateIntsEasy()
    {
        return [5, 3, 9, 7, 1, 2, 6, 7, 8];
    }

    public static int[] GenerateIntsMany()
    {
        var result = new int[10000];
        Random random = new ();
        for (int i = 0; i < result.Length; i++)
            result[i] = random.Next(1000);
        return result;
    }

    public static List<string> GenerateNamesEasy()
    {
        return [
            "Nowak",
            "Kowalski",
            "Schmidt",
            "Newman",
            "Bandingo",
            "Miniwiliger",
            "Showner",
            "Neumann",
            "Rocky",
            "Bruno"
        ];
    }
    public static List<StudentWithTopics> GenerateStudentsWithTopicsEasy()
    {
        return [
        new StudentWithTopics(1,12345,"Nowak", Gender.Female,true,1,
                ["C#","PHP","algorithms"]),
        new StudentWithTopics(2, 13235, "Kowalski", Gender.Male, true,1,
                ["C#","C++","fuzzy logic"]),
        new StudentWithTopics(3, 13444, "Schmidt", Gender.Male, false,2,
                ["Basic","Java"]),
        new StudentWithTopics(4, 14000, "Newman", Gender.Female, false,3,
                ["JavaScript","neural networks"]),
        new StudentWithTopics(5, 14001, "Bandingo", Gender.Male, true,3,
                ["Java","C#"]),
        new StudentWithTopics(6, 14100, "Miniwiliger", Gender.Male, true,2,
                ["algorithms","web programming"]),
        new StudentWithTopics(11,22345,"Nowaczyk", Gender.Female,true,2,
                ["C#","PHP","web programming"]),
        new StudentWithTopics(12, 23235, "Newton", Gender.Male, false,1,
                ["C#","C++","fuzzy logic"]),
        new StudentWithTopics(13, 23444, "Showner", Gender.Male, true,2,
                ["Basic","C#"]),
        new StudentWithTopics(14, 24000, "Neumann", Gender.Female, false,3,
                ["JavaScript","neural networks"]),
        new StudentWithTopics(15, 24001, "Rocky", Gender.Male, true,2,
                ["fuzzy logic","C#"]),
        new StudentWithTopics(16, 24100, "Bruno", Gender.Female, false,2,
                ["algorithms","web programming"]),
        ];
    }

    public static List<Department> GenerateDepartmentsEasy()
    {
        return [
        new Department(1,"Computer Science"),
        new Department(2,"Electronics"),
        new Department(3,"Mathematics"),
        new Department(4,"Mechanics")
        ];
    }

}
