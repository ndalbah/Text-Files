using System;
namespace prjConCsTexteFiles
{
	public static class StructureExercices
	{
        // declare the structure as global for all functions in this class
        struct Student
        {
            public string Name;
            public Int32 YearBorn;
            public Single Grade;
        }

        public static void Exercice1()
		{
            // lets declare variables and arrays
            Int32 nbStud, i = 0, choice = 0;
            Student[] tabStuds = new Student[25];
            //Single maxGrade, minGrade;
            //string search;

            Console.WriteLine("\tLASALLE COLLEGE");
            Console.WriteLine("\t---------------");

            StreamReader myfile = new StreamReader("TheStudents.txt");

            while (myfile.EndOfStream == false)
            {
                tabStuds[i].Name = myfile.ReadLine();
                i++;
            }
            nbStud = i;
            myfile.Close();

            //int age = DateTime.Today.Year - tabStuds[i].YearBorn;

            //string result = tabStuds[i].Grade >= 60 ? "Pass" : "Fail";

            while (choice != 3)
            {
                Console.WriteLine("1 - Display All Students");
                Console.WriteLine("2 - Add a new Student");
                Console.WriteLine("3 - Quit the Program");
                do
                {
                    Console.Write("Enter your choice: ");
                    choice = Convert.ToInt32(Console.ReadLine());
                } while (choice < 1 || choice > 3);

                if (choice == 1)
                {
                    Console.WriteLine("Student Names\tYears\tGrades\tAges\tResults");
                    Console.WriteLine("-------------\t-----\t------\t----\t-------");
                    for (Int16 j = 0; j < nbStud; j++)
                    {
                        Console.WriteLine(tabStuds[i].Name);
                    }
                    
                }
                else if (choice == 2)
                {
                    if (nbStud <= 25)
                    {
                        Console.WriteLine(" ADDING new Student");
                        Console.Write("Name: ");
                        tabStuds[nbStud].Name = Console.ReadLine();
                        Console.Write("Year born: ");
                        tabStuds[nbStud].YearBorn = Convert.ToInt16(Console.ReadLine());
                        Console.Write("Grade: ");
                        tabStuds[nbStud].Grade = Convert.ToSingle(Console.ReadLine());
                        nbStud++;
                    }
                    else
                    {
                        Console.WriteLine("Error, You reach the maximum of students!");
                    }
                }
                
            }
            StreamWriter myfile2 = new StreamWriter("TheStudents.txt");
            for (Int16 I = 0; I < nbStud; I++)
            {
                myfile2.WriteLine(tabStuds[I]);
            }
            myfile2.Close();

            Console.WriteLine("\nEnd of program \nBye bye");
            // Display Title
            //    Console.WriteLine("\tLASALLE COLLEGE");
            //Console.WriteLine("\t- - - - - - - -");

            // Read Number of students
            //do
            //{
            //    Console.Write("Enter the number of students: ");
            //    nbStud = Convert.ToInt16(Console.ReadLine());
            //} while (!(nbStud >= 2 && nbStud <= 25));

            //for(int i = 0; i < nbStud; i++)
            //{
            //    Console.WriteLine("\nStudent " + (i + 1));

            //    do
            //    {
            //        Console.Write("    Name: ");
            //        tabStuds[i].Name = Console.ReadLine();
            //    } while (tabStuds[i].Name == "");

            //    do
            //    {
            //        Console.Write("    Year of Birth: ");
            //        tabStuds[i].YearBorn = Convert.ToInt32(Console.ReadLine());
            //    } while (tabStuds[i].YearBorn > 2007 || tabStuds[i].YearBorn < 1955);

            //    do
            //    {
            //        Console.Write("    Grade: ");
            //        tabStuds[i].Grade = Convert.ToSingle(Console.ReadLine());
            //    } while (!(tabStuds[i].Grade >= 0 && tabStuds[i].Grade <= 100));


            //}

            // initialize the max and min with the value of the first grade
            //maxGrade = minGrade = tabStuds[0].Grade;

            //Console.WriteLine("\nThe class");
            //Console.WriteLine("Students\tYears\tAges\tGrades\tResults");
            //Console.WriteLine("--------\t-----\t----\t------\t-------");

            //// Display all infos about students
            //for (int i = 0; i < nbStud; i++)
            //{
            //    int age = DateTime.Today.Year - tabStuds[i].YearBorn;

            //    string result = tabStuds[i].Grade >= 60 ? "Pass" : "Fail";

            //    //if (tabStuds[i].Grade >= 60)
            //    //{
            //    //    result = "Pass";
            //    //}
            //    //else
            //    //{
            //    //    result = "Fail";
            //    //}

            //    Console.WriteLine(tabStuds[i].Name + "\t" + tabStuds[i].YearBorn + "\t" + age + "\t" + tabStuds[i].Grade + "\t" + result);

            //    // find max and min grade
            //    if (tabStuds[i].Grade > maxGrade)
            //    {
            //        maxGrade = tabStuds[i].Grade;
            //    }
            //    if (tabStuds[i].Grade < minGrade)
            //    {
            //        minGrade = tabStuds[i].Grade;
            //    }
            //}

            //Console.WriteLine("\nThe Best Students");
            //for(int i = 0; i < nbStud; i++)
            //{
            //    if (tabStuds[i].Grade == maxGrade)
            //    {
            //        Console.WriteLine(tabStuds[i].Name + "\t" + tabStuds[i].Grade);
            //    }
            //}

            //Console.WriteLine("\nThe Worst Students");
            //for(int i = 0; i < nbStud; i++)
            //{
            //    if (tabStuds[i].Grade == minGrade)
            //    {
            //        Console.WriteLine(tabStuds[i].Name + "\t" + tabStuds[i].Grade);
            //    }
            //}

            ////// Display best students
            ////for(int i = 0; i < nbStud; i++)
            ////{
            ////    if (tabStuds[i].Grade > best)
            ////    {
            ////        best = tabStuds[i].Grade;
            ////    }
            ////    if (tabStuds[i].Grade < worst)
            ////    {
            ////        worst = tabStuds[i].Grade;
            ////    }
            ////}

            ////Console.WriteLine("\nThe best students: ");
            ////for(int i = 0; i < nbStud; i++)
            ////{
            ////    if (tabStuds[i].Grade == best)
            ////    {
            ////        Console.WriteLine(tabStuds[i].Name + "\t" + tabStuds[i].Grade);
            ////    }
            ////}

            ////// Display worst students
            ////Console.WriteLine("\nThe worst students:");
            ////for(int i = 0; i < nbStud; i++)
            ////{
            ////    if (tabStuds[i].Grade == worst)
            ////    {
            ////        Console.WriteLine(tabStuds[i].Name + "\t" + tabStuds[i].Grade);
            ////    }
            ////}

            //// Find by result
            //Console.Write("\nEnter the result to find: ");
            //search = Console.ReadLine();

            //for (int i = 0; i < nbStud; i++)
            //{
            //    string result = tabStuds[i].Grade >= 60 ? "Pass" : "Fail";
            //    if (result == search)
            //    {
            //        Console.WriteLine(tabStuds[i].Name + "\t" + tabStuds[i].Grade);
            //    }
            //}
        }
	}
}

