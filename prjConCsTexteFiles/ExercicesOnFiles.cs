using System;
namespace prjConCsTexteFiles
{
	public static class ExercicesOnFiles
	{
		public static void Exo1()
		{
            string[] tabNames = new string[25];
            Int16 choice = 0, i = 0, nbPlayer;
			// let's read the content of the file in the array
			StreamReader myfile = new StreamReader("ThePlayers.txt");
			// special loop inside the file until the end of the file
			while (myfile.EndOfStream == false)
			{
				tabNames[i] = myfile.ReadLine();
				i++;
			}
			nbPlayer = i;
			myfile.Close();

			while (choice != 3)
			{
                Console.WriteLine("\n----------------------------");
                Console.WriteLine("\tFIFA-SOCCER");
                Console.WriteLine("1 - Display all Players");
                Console.WriteLine("2 - Add Players");
                Console.WriteLine("3 - End the Program");
                do
                {
                    Console.Write("Enter your choice: ");
                    choice = Convert.ToInt16(Console.ReadLine());
                } while (choice < 1 || choice > 3);

                if (choice == 1)
                {
                    Console.WriteLine("\n#\tPlayers");
                    for (Int16 j = 0; j < nbPlayer; j++)
                    {
                        Console.WriteLine((j + 1) + "\t" + tabNames[j]);
                    }
                }
                else if (choice == 2) 
                {
                    Console.WriteLine("\n   Adding a new player at the end");
                    // verify for the maximum
                    if (nbPlayer <= 25)
                    {
                        Console.Write("Enter the player's name: ");
                        tabNames[nbPlayer] = Console.ReadLine();
                        nbPlayer++;
                    }
                    else
                    {
                        Console.WriteLine("Error, You reach the maximum of players!");
                    }
                    
                }
                
            }

            // Need to save (or write) the content of the array into the text file
            StreamWriter myfile2 = new StreamWriter("ThePlayers.txt");
            for(Int16 I = 0; I < nbPlayer; I++)
            {
                myfile2.WriteLine(tabNames[I]);
            }
            myfile2.Close();

            Console.WriteLine("\nEnd of program \nBye bye");
        }
		
	}
}

