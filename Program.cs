namespace EscapeRoomFinal
{
    internal class Program
    {
        static void Main(string[] args)
        { bool restart = true;
            
            Console.WriteLine("Welcome Player, after you defined your Room Size, use W,A,S,D to move and catch the teleporting Key. It will maybe open a Door to get out of the Room");

            while (restart) 
            { 
                Map map = new Map();

            
                while (!map.gameWon)
                {
                map.PlayerMovement();
                map.HasKey();
                
                }
                Console.WriteLine("Do you want to play again ? If yes press y and Enter. Else just Enter");

                ConsoleKey replay = Console.ReadKey(true).Key;
                if (replay == ConsoleKey.Y)
                {
                    Console.Clear();
                    restart = true; 
                }
                else
                {
                    Console.WriteLine("See you next Time");
                    restart = false;
                }
            }
        }
    }
}
