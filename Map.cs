using System;
using System.Collections.Generic;
using System.Linq;
using System.Numerics;
using System.Text;
using System.Threading.Tasks;

namespace EscapeRoomFinal
{
    internal class Map
    {
        private char[,] map;
        private int width;
        private int length;
        private bool correctInput = true; //???
        private char Wall = '#';
        private char Floor = ' ';
        private char Key = 'K';
        private char Door = 'D';
        private char Player = 'P';
        private Vector2 keyPosition;
        private Vector2 playerPosition;
        private Vector2 doorPosition;

        public Map()
        {
            SetRoomWidth();
            SetRoomLength();
            GenerateMap();
            SetRandomDoor();
            SetRandomPlayerPosition();
            SetRandomKeyPosition();
            PlaceElements();
            PrintMap();

        }

        private void SetRoomWidth()
        {
            string UserInput;
            Console.WriteLine("Welcome Player ! Please define the width of your Escaperoom in form of numbers and confirm with ENTER");
            do
            {
                UserInput = Console.ReadLine();
                correctInput = int.TryParse(UserInput, out width);
                if (!correctInput)
                {
                    Console.WriteLine("Sadly this was not a number. Define the width in form of NUMBERS(for example 15)");
                }
            } while (!correctInput);
            Console.Clear();
        }

        private void SetRoomLength()
        {
            string UserInput;
            Console.WriteLine("Good Job, now define the length of your Escaperoom in form of numbers and cofirm with ENTER");
            do
            {
                UserInput = Console.ReadLine();
                correctInput = int.TryParse(UserInput, out length);
                if (!correctInput)
                    Console.WriteLine("Sadly this was not a number. Define the length in form of NUMBERS(for example 15)");
            } while (!correctInput);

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


        private void SetRandomDoor()
        {
            Random rand = new Random();

            int side = rand.Next(4);
            int doorY = 0;
            int doorX = 0;

            switch (side)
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

            playerPosY = random.Next(1, length - 2); //Random Zahl zwischen 1 und zB 10 - 2 .. damit es im Array ist und nicht in der Wand 
            playerPosX = random.Next(1, width - 2);

            //TODO: Checken, ob der Key an derselben Stelle ist 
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
                samePos = (keyPositionY == (int)playerPosition.Y) && (keyPositionX == (int)playerPosition.X); //Bei unterschiedlicher Pos ist samePos = false und while beendet sich

            }
            return keyPosition = new Vector2(keyPositionY, keyPositionX);

        }
        private void PlaceElements()
        {
            map[(int)doorPosition.Y, (int)doorPosition.X] = Door;
            map[(int)playerPosition.Y, (int)playerPosition.X] = Player;
            map[(int)keyPosition.Y, (int)keyPosition.X] = Key;

        }

        public void PrintMap()
        {
            for (int y = 0; y < map.GetLength(0); y++)
            {
                Console.WriteLine();
                for (int x = 0; x < map.GetLength(1); x++)
                {
                    Console.Write(map[y, x]);
                }
            }


        }

    }
}
    

