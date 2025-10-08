namespace EscapeRoomFinal
{
    internal class Program
    {
        static void Main(string[] args)
        {
            Map map = new Map();

            Console.WriteLine("Hello, World! Nasabuuu");

            while (true)
            {
                map.PlayerMovement();
                map.HasKey();
            }
        }
    }
}
