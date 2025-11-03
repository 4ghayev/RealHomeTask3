
namespace HomeTask3;
public class Student
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Surname { get; set; }
    public int[] Grades { get; set; } = new int[0];

    public Student(int id, string name, string surname)
    {
        Id = id;
        Name = name;
        Surname = surname;
    }

    public void AddGrade()
    {
        int[] newArray = new int[Grades.Length + 1];
        for (int i = 0; i < Grades.Length; i++)
        {
            newArray[i] = Grades[i];
        }
    TEKRAR:
        Console.Write("Yeni qiymeti daxil et: ");
        int newGrade = Convert.ToInt32(Console.ReadLine());
        if (newGrade < 0)
        {
            Console.WriteLine("Bal menfi ola bilmez.");
            goto TEKRAR;
        }
        Console.WriteLine("Bal ugurla elave edildi.");
        newArray[Grades.Length] = newGrade;
        Grades = newArray;
    }
    public double GetAverage()
    {
        if (Grades.Length==0)
        {
            return 0;
        }
        double sum = 0;
        for (int i = 0; i < Grades.Length; i++)
        {
            sum += Grades[i];
        }
        return sum / Grades.Length;
    }

    public void ShowInfo()
    {
        string gradesText = "";
        if (Grades.Length == 0)
        {
            gradesText = "Qiymet yoxdur";
        }
        else
        {
            for (int i = 0; i < Grades.Length; i++)
            {
                gradesText += Grades[i];
                if (i < Grades.Length - 1)
                {
                    gradesText += ",";
                }
            }
        }
            Console.WriteLine($"\nID:{Id}\nAdı:{Name}\nSoyadı:{Surname}\nQiymetler:{gradesText}\nOrtalama balı:{GetAverage()}\n");
    }

    public override string ToString()
    {
        string gradesText = "";
        if (Grades.Length == 0)
        {
            gradesText = "Qiymet yoxdur\n";
        }
        else
        {
            for (int i = 0; i < Grades.Length; i++)
            {
                gradesText += Grades[i];
                if (i < Grades.Length - 1)
                {
                    gradesText += ",";
                }
            }
        }
        return $"\nID:{Id},\nAd:{Name},\nSoyad:{Surname},\nQiymetler:{gradesText}\nOrtalama balı:{GetAverage()}\n";
    }
}
