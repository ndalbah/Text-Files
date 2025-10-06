using System;
namespace prjConCsTexteFiles
{
	public static class ActionsOnFiles
	{
		// To save a data permanently, we need to store it in an external file
		// There are two actions when we are opening a file:
		// - Action 1: Open a file for WRITING (save data in the file)
		// - Action 2: Open a file for READING (recuperate data from the file)

		public static void OpenFileForWriting()
		{
			// in c#, to open a file for writing, we use the class StreamWriter from the library System.IO
			StreamWriter myfile = new StreamWriter("Friends.txt", true);
			// StreamWriter will create a new file always (except if the append parameter is added)
			// to write in the file: we use the methods Write, WriteLine...
			//myfile.WriteLine("\nSnoop");
			//myfile.WriteLine("(514)1112222");
			//myfile.WriteLine("Mahones");
			//myfile.WriteLine("(514)3334444");
			//myfile.WriteLine("Eminem");
			//myfile.Write("(514)5556666");

			string name, tel;

			Console.Write("Enter your name to save in the file: ");
			name = Console.ReadLine();

			Console.Write("Enter a telephone to save in the file: ");
			tel = Console.ReadLine();
		
			myfile.WriteLine(name);
            myfile.WriteLine(tel + "\n");

            myfile.Close(); // always close the file after work

			Console.WriteLine("End of our program\n");
		}

        public static void OpenFileForReading()
        {
            // in c#, to open a file for reading, we use the class StreamReader from the library System.IO
            StreamReader myfile = new StreamReader("myMusics.txt");

			// now, let's read the content
			//string info = myfile.ReadToEnd(); // read the all content
			string line;
			line = myfile.ReadLine();
			line += "\n" + myfile.ReadLine();
			line += "\n" + myfile.ReadLine();
			string info = myfile.ReadToEnd();

            myfile.Close(); // always close the file after work
			Console.WriteLine(info);
            Console.WriteLine(line);
			Console.WriteLine("End of our program\n");
        }
    }
}

