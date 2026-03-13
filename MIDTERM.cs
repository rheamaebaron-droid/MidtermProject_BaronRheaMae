using System;
using System.IO;
using System.Collections.Generic;
using System.Text.Json;

enum Menu
{
    RegisterStudent = 1,
    EnrollStudentSubjects,
    EnterGrades,
    ShowGradeByStudent,
    Exit
}

class Student
{
    public string FirstName { get; set; }
    public string MiddleInitial { get; set; }
    public string LastName { get; set; }
    public string Birthdate { get; set; }
    public int Age { get; set; }
    public string Address { get; set; }
    public string ContactNumber { get; set; }
    public string Course { get; set; }
    public int Year { get; set; }
    public List<Subject> Subjects { get; set; } = new List<Subject>();
}

class Subject
{
    public string SubjectID { get; set; }
    public string SubjectName { get; set; }
    public decimal? Grade { get; set; }
}

class Program
{
    static string folderPath = @"C:\Users\Rhea Mae Baron\OneDrive\Desktop\MidterProject";
    static string jsonFile = Path.Combine(folderPath, "students.json");
    static List<Student> students = new List<Student>();

    static void Main()
    {
        EnsureFolderExists();
        LoadData();

        while (true)
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║               MAIN MENU               ║");
            Console.WriteLine("╠═══════════════════════════════════════╣");
            Console.WriteLine("║     1 - Register Student              ║");
            Console.WriteLine("║     2 - Enroll Student Subjects       ║");
            Console.WriteLine("║     3 - Enter Grades                  ║");
            Console.WriteLine("║     4 - Show Grade by Student         ║");
            Console.WriteLine("║     5 - Exit                          ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");
            Console.Write("Enter Choice: ");

            string input = Console.ReadLine();
            int choice = 0;

            while (!int.TryParse(input, out choice) || choice < 1 || choice > 5)
            {
                Console.Write("Invalid input! Enter number between 1-5: ");
                input = Console.ReadLine();
            }

            ExecuteMenu(choice);

            if (choice == (int)Menu.Exit)
                break;
        }
    }

    static void ExecuteMenu(int choice)
    {
        while (choice == (int)Menu.RegisterStudent)
        {
            RegisterStudent();
            break;
        }

        while (choice == (int)Menu.EnrollStudentSubjects)
        {
            EnrollSubjects();
            break;
        }

        while (choice == (int)Menu.EnterGrades)
        {
            EnterGrades();
            break;
        }

        while (choice == (int)Menu.ShowGradeByStudent)
        {
            ShowGrades();
            break;
        }

        while (choice == (int)Menu.Exit)
        {
            Console.WriteLine("Program Closed.");
            break;
        }
    }

    static void EnsureFolderExists()
    {
        if (!Directory.Exists(folderPath))
        {
            Directory.CreateDirectory(folderPath);
        }
    }

    static void LoadData()
    {
        if (File.Exists(jsonFile))
        {
            string json = File.ReadAllText(jsonFile);
            students = JsonSerializer.Deserialize<List<Student>>(json) ?? new List<Student>();
        }
    }

    static void SaveData()
    {
        string json = JsonSerializer.Serialize(students, new JsonSerializerOptions { WriteIndented = true });
        File.WriteAllText(jsonFile, json);
    }

    static bool LettersAndSpaces(string input) => !string.IsNullOrWhiteSpace(input) && System.Text.RegularExpressions.Regex.IsMatch(input, @"^[.a-zA-Z ]+$");
    static bool NumbersOnly(string input) => !string.IsNullOrWhiteSpace(input) && System.Text.RegularExpressions.Regex.IsMatch(input, @"^\d+$");
    static bool BirthdateFormat(string input) => DateTime.TryParse(input, out _);
    static bool StudentExists(string lastName) => students.Exists(s => s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));

    static void RegisterStudent()
    {
        char again = 'Y';
        while (again == 'Y')
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║           Register Student            ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");

            Student student = new Student();

            do { Console.Write("Enter Last Name: "); student.LastName = Console.ReadLine(); } while (!LettersAndSpaces(student.LastName));
            do { Console.Write("Enter First Name: "); student.FirstName = Console.ReadLine(); } while (!LettersAndSpaces(student.FirstName));
            do { Console.Write("Enter Middle Initial: "); student.MiddleInitial = Console.ReadLine(); } while (!LettersAndSpaces(student.MiddleInitial));
            do { Console.Write("Enter Birthdate (yyyy-mm-dd): "); student.Birthdate = Console.ReadLine(); } while (!BirthdateFormat(student.Birthdate));

            string temp;
            do { Console.Write("Enter Age: "); temp = Console.ReadLine(); } while (!NumbersOnly(temp));
            student.Age = int.Parse(temp);

            Console.Write("Enter Address: ");
            student.Address = Console.ReadLine();

            do { Console.Write("Enter Contact Number: "); student.ContactNumber = Console.ReadLine(); } while (!NumbersOnly(student.ContactNumber) || student.ContactNumber.Length < 11);
            do { Console.Write("Enter Course: "); student.Course = Console.ReadLine(); } while (!LettersAndSpaces(student.Course));
            do { Console.Write("Enter Year: "); temp = Console.ReadLine(); } while (!NumbersOnly(temp));
            student.Year = int.Parse(temp);

            students.Add(student);
            SaveData();

            Console.WriteLine("\nStudent Registered Successfully!");
            Console.Write("\nDo you want to add another student? (Y/N): ");
            again = char.ToUpper(Console.ReadLine()[0]);
        }
    }

    static void EnrollSubjects()
    {
        char again = 'Y';
        while (again == 'Y')
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════╗");
            Console.WriteLine("║          Enroll Subject           ║");
            Console.WriteLine("╚═══════════════════════════════════╝");

            Console.Write("Enter Student Last Name: ");
            string lastName = Console.ReadLine();

            Student student = students.Find(s => s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));
            if (student == null)
            {
                Console.WriteLine("Student not found! Press any key to continue...");
                Console.ReadKey();
                return;
            }

            for (int i = 1; i <= 9; i++)
            {
                Subject subj = new Subject();
                Console.WriteLine($"\n====Subject{i}====");
                Console.Write("Enter Subject ID: "); subj.SubjectID = Console.ReadLine();
                Console.Write("Enter Subject Name: "); subj.SubjectName = Console.ReadLine();
                student.Subjects.Add(subj);
            }

            SaveData();
            Console.WriteLine("\nSubjects Enrolled Successfully!");
            Console.Write("\nDo you want to enroll another student? (Y/N): ");
            again = char.ToUpper(Console.ReadLine()[0]);
        }
    }

    static void EnterGrades()
    {
        char again = 'Y';
        while (again == 'Y')
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════════╗");
            Console.WriteLine("║             Enter Grade               ║");
            Console.WriteLine("╚═══════════════════════════════════════╝");

            Console.Write("Student Last Name: ");
            string lastName = Console.ReadLine();

            Student student = students.Find(s => s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));
            if (student == null)
            {
                Console.WriteLine("Student not found! Press any key to continue...");
                Console.ReadKey();
                return;
            }

            foreach (var subj in student.Subjects)
            {
                decimal grade;
                while (true)
                {
                    Console.Write($"{subj.SubjectID}-{subj.SubjectName} =========================== ");
                    string input = Console.ReadLine();
                    if (decimal.TryParse(input, out grade))
                    {
                        subj.Grade = grade;
                        break;
                    }
                    Console.WriteLine("Invalid grade! Enter number.");
                }
            }

            SaveData();
            Console.WriteLine("\nAll Grades Saved Successfully!");
            Console.Write("\nDo you want to enter grade for another student? (Y/N): ");
            again = char.ToUpper(Console.ReadLine()[0]);
        }
    }

    static void ShowGrades()
    {
        char again = 'Y';
        while (again == 'Y')
        {
            Console.Clear();
            Console.WriteLine("╔═══════════════════════════════════╗");
            Console.WriteLine("║        SHOW STUDENT GRADES        ║");
            Console.WriteLine("╚═══════════════════════════════════╝");

            Console.Write("\nEnter Student Last Name: ");
            string lastName = Console.ReadLine();

            Student student = students.Find(s => s.LastName.Equals(lastName, StringComparison.OrdinalIgnoreCase));
            if (student == null)
            {
                Console.WriteLine("Student not found!");
            }
            else
            {
                Console.WriteLine($"\n{student.LastName}, {student.FirstName} {student.MiddleInitial}.");
                Console.WriteLine($"{student.Course}-{student.Year}\n");
                foreach (var subj in student.Subjects)
                {
                    string grade = subj.Grade.HasValue ? subj.Grade.ToString() : "N/A";
                    Console.WriteLine($"{subj.SubjectID}-{subj.SubjectName} =========================== {grade}");
                }
            }

            Console.Write("\nDo you want to show another student grade? (Y/N): ");
            again = char.ToUpper(Console.ReadLine()[0]);
        }
    }
}