namespace EscapeRoomFinal
{
    internal class Program
    {
        static void Main(string[] args)
        {   Console.WriteLine("Welcome Player, after you defined your Room Size, use W,A,S,D to move and catch the teleporting Key. It will maybe open a Door to get out of the Room");
            Map map = new Map();

            
            while (true)
            {
                map.PlayerMovement();
                map.HasKey();
                
            }

        }
    }
}
