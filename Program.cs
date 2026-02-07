namespace EscapeRoomFinal
{
    internal class Program
    {
        static void Main() // Startet das Spiel: zeigt die Anleitung, erstellt eine neue Map, führt die Spielschleife aus (Bewegung + Schlüsselprüfung)
                           // bis der Spieler gewinnt und fragt danach, ob eine neue Runde gestartet werden soll.

        {
            bool restart = true;
            
            Console.WriteLine("Welcome Player, after you defined your Room Size, use W,A,S,D to move and catch the teleporting Key.\n This Key open a Door to get out of the Room\n Please try catching the Key without holding your Keys down.");

            while (restart) 
            { 
                Map map = new();

            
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
