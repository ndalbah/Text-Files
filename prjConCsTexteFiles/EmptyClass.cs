using System;
namespace prjConCsTexteFiles
{
	public static class EmptyClass
	{
        struct Student
		{
			public string name;
			public Int16 yob;
			public Single grade;
		}


        public static void empty()
		{

			Console.WriteLine("\tLASALLE COLLEGE");
			Console.WriteLine("\t---------------");

			StreamReader myfile = new StreamReader("TheStudents.txt");

		}
	}
}

