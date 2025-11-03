using HomeTask3;

Student[] students = new Student[0];
bool test = true;


while (test)
{
    Console.WriteLine("Movcud olan secimler:");
    Console.WriteLine("");
    Console.WriteLine("1.Telebe elave etmek.");
    Console.WriteLine("2.Telebeye qiymet elave etmek.");
    Console.WriteLine("3.Telebelerin hamisini gormek.");
    Console.WriteLine("4.Bir telebenin axtarisi.");
    Console.WriteLine("5.Proqrami sonlandirmaq.");
    Console.WriteLine("");
    Console.WriteLine("Seciminizi daxil edin(1/2/3/4/5)");
Sehv:
    Console.Write("Secimim:");
    int secim = Convert.ToInt32(Console.ReadLine());
    if (secim < 1 || secim > 5)
    {
        Console.WriteLine("Secimizini duzgun daxil edin(1/2/3/4/5)");
        goto Sehv;
    }
    Console.WriteLine("");
    switch (secim)
    {


        case 1:
            Console.WriteLine("Telebe melumatlarini daxil etmeyiniz zeruridir.(id/name/surname)");
        Error:
            Console.Write("Id:");
            int id = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < students.Length; i++)
            {
                if (students[i].Id == id)
                {
                    Console.WriteLine("ID tekrarlana bilmez basqa bir ID daxil edin.");
                    goto Error;
                }
            }
        Name:
            Console.Write("Name:");
            string name = Console.ReadLine();
            if (name == null || name == "")
            {
                Console.WriteLine("Melumati daxil etmeyiniz zeruridir.");
                goto Name;
            }
        Surname:
            Console.Write("Surname:");
            string surname = Console.ReadLine();
            if (surname == null || surname == "")
            {
                Console.WriteLine("Melumati daxil etmeyiniz zeruridir.");
                goto Surname;
            }
            Student newStudent = new Student(id, name, surname);
            Student[] newArray = new Student[students.Length + 1];
            for (int i = 0; i < students.Length; i++)
            {
                newArray[i] = students[i];
            }
            newArray[students.Length] = newStudent;
            students = newArray;
            Console.WriteLine("--------------------------------------------------");
            break;




        case 2:




            Console.WriteLine("Bal elave etmek istediyiniz telebenin ID-sini daxil edin");
        GEDORA:
            Console.Write("ID:");
            bool change = false;
            int num = Convert.ToInt32(Console.ReadLine());
            for (int i = 0; i < students.Length; i++)
            {
                if (num == students[i].Id)
                {
                    change = true;
                    break;
                }
            }
            if (change)
            {
                for (int i = 0; i < students.Length; i++)
                {
                    if (students[i].Id == num)
                    {
                        Console.WriteLine(students[i].Name + " " + students[i].Surname);
                        Console.WriteLine("Bal elave etmek istediyiniz telebe budurmu?(Y/N)");
                    GEBURA:
                        string some = Console.ReadLine();
                        if (some == "Y")
                        {
                            students[i].AddGrade();
                        }
                        else if (some == "N")
                        {
                            Console.WriteLine("Istediyiniz diger ID-nin daxil edin.");
                            goto GEDORA;
                        }
                        else
                        {
                            Console.WriteLine("Seciminizi duzgun edin(Y/N)");
                            goto GEBURA;
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Daxil etdiyiniz ID-e uygun telebe yoxdur,duzgun ID daxil edin.");
                goto GEDORA;
            }
            Console.WriteLine("--------------------------------------------------");
            break;





        case 3:
            if (students.Length == 0)
            {
                Console.WriteLine("Data Base de hecbir telebe yoxdur.");
                Console.WriteLine("");
            }
            else
            {
                for (int i = 0; i < students.Length; i++)
                {
                    Console.WriteLine(students[i]);
                }
            }
            Console.WriteLine("--------------------------------------------------");
            break;




        case 4:

            Console.WriteLine("Axtarmaq istediyiniz ID-ni daxil edin.");
        NESEVAR:
            Console.Write("ID:");
            bool found = false;
            int number = Convert.ToInt32(Console.ReadLine());
            if (students.Length == 0)
            {
                Console.WriteLine("DataBase-de hecbir telebe yoxdur.");
            }
            else
            {
                for (int i = 0; i < students.Length; i++)
                {
                    if (number == students[i].Id)
                    {
                        found = true;
                        break;
                    }
                }
                if (found)
                {
                    for (int i = 0; i < students.Length; i++)
                    {
                        if (students[i].Id == number)
                        {
                            students[i].ShowInfo();
                        }
                    }
                }
                else
                {
                    Console.WriteLine("Daxil etdiyiniz ID-e uygun telebe yoxdur.Duzgun daxil edin.");
                    goto NESEVAR;
                }
            }
            Console.WriteLine("--------------------------------------------------");
            break;



        case 5:
            test = false;
            break;
    }
}
