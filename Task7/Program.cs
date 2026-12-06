using System;
using System.Text;
struct STUDENT
{
    public string FullName;   // аты-жөні
    public int Group;         // топ нөмірі
    public int[] Grades;      // 5 баға
}
class Program
{
    const int N = 5;          // жазба саны
    const int GradesCount = 5; // баға саны

    // Бүтін сан енгізу: әріп енгізілсе, қайта сұрайды
    static int ReadInt(string message)
    {
        int value;
        Console.Write(message);
        while (!int.TryParse(Console.ReadLine(), out value))
            Console.Write("Сан енгізіңіз: ");
        return value;
    }
    // Баға 2..5 аралығында болуы керек
    static int ReadGrade(string message)
    {
        int g = ReadInt(message);
        while (g < 2 || g > 5)
            g = ReadInt("Баға 2-ден 5-ке дейін болуы керек: ");
        return g;
    }
    static void PrintTable(STUDENT[] students)
    {
        Console.WriteLine(new string('-', 62));
        Console.WriteLine("{0,-4}{1,-25}{2,-8}{3}", "№", "Аты-жөні", "Топ", "Бағалар");
        Console.WriteLine(new string('-', 62));
        for (int i = 0; i < students.Length; i++)
        {
            string grades = string.Join(" ", students[i].Grades);
            Console.WriteLine("{0,-4}{1,-25}{2,-8}{3}",
                i + 1, students[i].FullName, students[i].Group, grades);
        }
        Console.WriteLine(new string('-', 62));
    }
    
        // Көпіршікті сұрыптау: топ нөмірі бойынша өсу ретімен
    static void BubbleSort(STUDENT[] students)
    {
        for (int i = 0; i < students.Length - 1; i++)
        {
            for (int j = 0; j < students.Length - 1 - i; j++)
            {
                if (students[j].Group > students[j + 1].Group)
                {
                    STUDENT temp = students[j];
                    students[j] = students[j + 1];
                    students[j + 1] = temp;
                }
            }
        }
    }

    // Кем дегенде бір 2 бағасы бар студенттерді іздеу
    static void SearchTwos(STUDENT[] students)
    {
        bool found = false;
        Console.WriteLine("Кем дегенде бір 2 бағасы бар студенттер:");
        for (int i = 0; i < students.Length; i++)
        {
            bool hasTwo = false;
            for (int k = 0; k < students[i].Grades.Length; k++)
            {
                if (students[i].Grades[k] == 2)
                {
                    hasTwo = true;
                    break;
                }
            }
            if (hasTwo)
            {
                Console.WriteLine($"{students[i].FullName}, топ: {students[i].Group}");
                found = true;
            }
        }
        if (!found)
            Console.WriteLine("табылмады");
    }
        static void Main()
    {
        Console.OutputEncoding = Encoding.UTF8; // қазақ әріптері үшін
        Console.InputEncoding = Encoding.UTF8;
        STUDENT[] students = new STUDENT[N];
        for (int i = 0; i < students.Length; i++)
        {
            Console.WriteLine($"--- {i + 1}-студент ---");
            if (i == 0)
                Console.WriteLine("(Бұл жеке жазба: өз аты-жөніңіз бен тобыңызды енгізіңіз)");
            Console.Write("Аты-жөні: ");
            students[i].FullName = Console.ReadLine();

            students[i].Group = ReadInt("Топ нөмірі: ");

            students[i].Grades = new int[GradesCount];
            for (int k = 0; k < GradesCount; k++)
                students[i].Grades[k] = ReadGrade($"{k + 1}-баға: ");
        }
        Console.WriteLine();
        Console.WriteLine("Енгізілген жазбалар:");
        PrintTable(students);

                BubbleSort(students);
        Console.WriteLine();
        Console.WriteLine("Топ нөмірі бойынша сұрыпталған кесте:");
        PrintTable(students);

        Console.WriteLine();
        SearchTwos(students);
    }
}