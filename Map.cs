using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;
using System.Timers;

namespace EscapeRoomFinal
{
    internal class Map
    {
        public char[,] map;
        public int width;
        public int length;
        private bool correctInput = true; //???
        private bool correctWidth = false;
        private bool correctLength = false;
        public bool playerHasKey;
        public bool gameWon;
        public char Wall = '#';
        public char Floor = ' ';
        public char Key = 'K';
        public char Door = 'D';
        public char Player = 'P';
        public Vector2 keyPosition;
        public Vector2 playerPosition;
        public Vector2 doorPosition;
        public Timer timer;


        public Map()
        {
            SetRoomWidth();
            SetRoomLength();
            GenerateMap();
            SetRandomDoor();
            SetRandomPlayerPosition();
            SetRandomKeyPosition();
            PlaceThings();
            PrintMap();
            timer = new Timer(3000);

        }





        private void SetRoomWidth()
        {
            string UserInput;
            Console.WriteLine("Please define the width of your Escaperoom in form of numbers between 10 and 30 and confirm with ENTER");
            do
            {
                UserInput = Console.ReadLine()!;
                correctInput = int.TryParse(UserInput, out width);
                if (width > 10 && width < 30)
                {
                    correctWidth = true;
                }
                else
                {
                    Console.WriteLine("Sadly this was not a correct number. Define the width in form of NUMBERS BETWEEN 10 and 30(for example 15)");
                }
            
            } while (!correctInput || !correctWidth);
            Console.Clear();
        }

        private void SetRoomLength()
        {
            string UserInput;
            Console.WriteLine("Good Job, now define the length of your Escaperoom in form of numbers and cofirm with ENTER");
            do
            {
                UserInput = Console.ReadLine()!;
                correctInput = int.TryParse(UserInput, out length);
                if (length > 10 && length < 30)
                {
                    correctLength = true;
                }
                else
                {
                    Console.WriteLine("Sadly this was not a correct number. Define the width in form of NUMBERS BETWEEN 10 and 30(for example 15)");
                }
            } while (!correctInput || !correctLength);
            Console.Clear();

        }
        public void GenerateMap()
        {
            map = new char[length, width];

            for (int y = 0; y < length; y++)
            {
                for (int x = 0; x < width; x++)
                {
                    if (y == 0 || y == length - 1 || x == 0 || x == width - 1)
                    {
                        map[y, x] = Wall;
                    }
                    else map[y, x] = Floor;
                }

            }
        }


        private void SetRandomDoor() // Definiert am Rand der Karte eine zufällige Position für die Tür.
        {
            Random rand = new Random();

            int side = rand.Next(4);
            int doorY = 0;
            int doorX = 0;

            switch (side) // 
            {
                case 0: // Oben
                    doorY = 0;
                    doorX = rand.Next(1, length - 1);
                    break;
                case 1: // Unten    
                    doorY = width - 1;
                    doorX = rand.Next(1, length - 1);
                    break;
                case 2: // Links
                    doorY = rand.Next(1, width - 1);
                    doorX = 0;
                    break;
                case 3: // Rechts
                    doorY = rand.Next(1, width - 1);
                    doorX = length - 1;
                    break;

            }
            doorPosition = new Vector2(doorY, doorX);
        }

        public Vector2 SetRandomPlayerPosition()
        {
            Random random = new Random();
            int playerPosY;
            int playerPosX;

            playerPosY = random.Next(1, length - 2); //Random Zahl zwischen Index 1 auf yAchse und der Länge des Raumes - 2 Indexfelder .. damit der Spieler innerhalb des begehbaren Boden spawnt und nicht in der Wand oder Tür 
            playerPosX = random.Next(1, width - 2);

            return playerPosition = new Vector2(playerPosX, playerPosY);
        }

        public Vector2 SetRandomKeyPosition()
        {
            Random random = new Random();
            int keyPositionY = 0;
            int keyPositionX = 0;
            bool samePos = true;

            while (samePos) //während samePos = true 
            {
                keyPositionY = random.Next(1, length - 2);
                keyPositionX = random.Next(1, width - 2);
                samePos = (keyPositionY == (int)playerPosition.Y) && (keyPositionX == (int)playerPosition.X); //Bei unterschiedlicher Pos ist samePos = false und while beendet sich && Prüft ob Spieler und Schlüssel auf selber Position spawnen

            }
            return keyPosition = new Vector2(keyPositionX, keyPositionY);

        }
        private void PlaceThings()// Plaziert die vorher instanzierten Objekte auf den zugewiesenen Indexpositionen auf der Map
        {
            map[(int)doorPosition.Y, (int)doorPosition.X] = Door;
            map[(int)playerPosition.Y, (int)playerPosition.X] = Player;
            map[(int)keyPosition.Y, (int)keyPosition.X] = Key;
        }

        public void PrintMap()
        {
            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < map.GetLength(0); y++)
            {
                Console.WriteLine();
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    Console.Write(map[y, x]);
                }
            }


        }
        public void HasKey()
        {
            if (playerPosition.X == keyPosition.X && playerPosition.Y == keyPosition.Y)
            {
                playerHasKey = true;

            }
        }


        public void PlayerMovement()
        {
            if (timer.checkiftimerisdone())
            {
                if (!playerHasKey)
                {
                    map[keyPosition.Y, keyPosition.X] = Floor;
                    SetRandomKeyPosition();
                    timer = new Timer(3000);
                    PlaceThings();
                    PrintMap();
                }
            }
            ConsoleKey key = Console.ReadKey(true).Key;

            int newX = playerPosition.X;
            int newY = playerPosition.Y;


            switch (key)
            {
                case ConsoleKey.W:
                    newY--;
                    Console.Beep(800, 50);
                    break;
                case ConsoleKey.S:
                    newY++;
                    Console.Beep(600, 50);
                    break;
                case ConsoleKey.A:
                    newX--;
                    Console.Beep(750, 50);
                    break;
                case ConsoleKey.D:
                    newX++;
                    Console.Beep(700, 50);
                    break;
                default:
                    return;
            }

            if (map[newY, newX] != Wall && map[newY, newX] != Door)
            {
                map[playerPosition.Y, playerPosition.X] = Floor;

                playerPosition.X = newX;
                playerPosition.Y = newY;

                map[newY, newX] = Player;

                PrintMap();
            }
            if (map[newY, newX] == Door && playerHasKey)
            {
                map[playerPosition.Y, playerPosition.X] = Floor;
                playerPosition.X = newX;
                playerPosition.Y = newY;

                map[newY, newX] = Player;

                PrintMap();
                Console.Clear();
                Console.WriteLine("Congratulations ! You got the Key opened the Door and are free ! \n Your Great! :)");
                gameWon = true;


            }

        }

    }
}


