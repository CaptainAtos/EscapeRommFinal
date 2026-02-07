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
        private char[,] _map;
        private int _width;
        private int _length;
        private bool UserInputtoInt = true;
        private bool correctWidth = false;
        private bool correctLength = false;
        private bool playerHasKey;
        public bool gameWon;
        private char Wall = '#';
        private char Floor = ' ';
        private char Key = 'K';
        private char Door = 'D';
        private char Player = 'P';
        private MapGrid keyPosition;
        private MapGrid playerPosition;
        private MapGrid doorPosition;
        private KeySpawnTimer keytimer;


        public Map() // Initialisiert den Raum: fragt Maße ab, erzeugt die Map, setzt Tür/Spieler/Schlüssel, zeichnet alles und startet den Schlüssel-Timer.
        {
            SetRoomWidth();
            SetRoomLength();
            GenerateMap();
            SetRandomDoor();
            SetRandomPlayerPosition();
            SetRandomKeyPosition();
            PlaceThings();
            PrintMap();
            keytimer = new KeySpawnTimer(3000);

        }
        private void SetRoomWidth() // Fragt die Breite vom User ab und wiederholt die Eingabe, bis eine Zahl zwischen 10 und 30 gültig ist.
        {
            string UserInput;
            Console.WriteLine("Please define the width of your Escaperoom in form of numbers between 10 and 30 and confirm with ENTER");
            do
            {
                UserInput = Console.ReadLine()!;
                UserInputtoInt = int.TryParse(UserInput, out _width);
                if (_width > 10 && _width < 30)
                {
                    correctWidth = true;
                }
                else
                {
                    Console.WriteLine("Sadly this was not a correct number. Define the width in form of NUMBERS BETWEEN 10 and 30(for example 15)");
                }
            
            } while (!UserInputtoInt || !correctWidth);
            Console.Clear();
        }

        private void SetRoomLength() // Fragt die Höhe/Länge vom User ab und wiederholt die Eingabe, bis eine Zahl zwischen 10 und 30 gültig ist.
        {
            string UserInput;
            Console.WriteLine("Good Job, now define the length of your Escaperoom in form of numbers between 10 - 30 and cofirm with ENTER");
            do
            {
                UserInput = Console.ReadLine()!;
                UserInputtoInt = int.TryParse(UserInput, out _length);
                if (_length > 10 && _length < 30)
                {
                    correctLength = true;
                }
                else
                {
                    Console.WriteLine("Sadly this was not a correct number. Define the width in form of NUMBERS BETWEEN 10 and 30(for example 15)");
                }
            } while (!UserInputtoInt || !correctLength);
            Console.Clear();

        }
        public void GenerateMap() // Erstellt das 2D-Array der Map und füllt den Rand mit Wänden und das Innere mit Boden.
        {
            _map = new char[_length, _width];

            for (int y = 0; y < _length; y++)
            {
                for (int x = 0; x < _width; x++)
                {
                    if (y == 0 || y == _length - 1 || x == 0 || x == _width - 1)
                    {
                        _map[y, x] = Wall;
                    }
                    else _map[y, x] = Floor;
                }

            }
        }


        private void SetRandomDoor() // Definiert am Rand der Karte eine zufällige Position für die Tür.
        {
            Random rand = new();

            int side = rand.Next(4);
            int doorY = 0;
            int doorX = 0;

            switch (side) // 
            {
                case 0: // Oben
                    doorY = 0;
                    doorX = rand.Next(1, _length - 1);
                    break;
                case 1: // Unten    
                    doorY = _width - 1;
                    doorX = rand.Next(1, _length - 1);
                    break;
                case 2: // Links
                    doorY = rand.Next(1, _width - 1);
                    doorX = 0;
                    break;
                case 3: // Rechts
                    doorY = rand.Next(1, _width - 1);
                    doorX = _length - 1;
                    break;

            }
            doorPosition = new MapGrid(doorY, doorX);
        }

        public MapGrid SetRandomPlayerPosition() // Setzt den Spieler zufällig auf eine begehbare Innenfeld-Position (nicht auf Wänden/Rand).
        {
            Random random = new();
            int playerPosY;
            int playerPosX;

            playerPosY = random.Next(1, _length - 2); //Generiert eine Random Zahl zwischen Index 1 auf Y Achse und der Länge des Raumes - 2 Indexfelder .. damit der Spieler innerhalb des begehbaren Boden spawnt und nicht in der Wand oder Tür 
            playerPosX = random.Next(1, _width - 2);

            return playerPosition = new MapGrid(playerPosX, playerPosY);
        }

        public MapGrid SetRandomKeyPosition() // Setzt den Schlüssel zufällig im Innenbereich und stellt sicher, dass er nicht auf der Spielerposition spawnt.
        {
            Random random = new();
            int keyPositionY = 0;
            int keyPositionX = 0;
            bool samePos = true;

            while (samePos) //während samePos = true 
            {
                keyPositionY = random.Next(1, _length - 2);
                keyPositionX = random.Next(1, _width - 2);
                samePos = (keyPositionY == (int)playerPosition.Y) && (keyPositionX == (int)playerPosition.X); //Bei unterschiedlicher Pos ist samePos = false und while beendet sich && Prüft ob Spieler und Schlüssel auf selber Position spawnen
            }
            return keyPosition = new MapGrid(keyPositionX, keyPositionY);
        }
        private void PlaceThings() // Platziert Tür, Spieler und Schlüssel an ihren aktuellen Positionen in der Map.
        {
            _map[(int)doorPosition.Y, (int)doorPosition.X] = Door;
            _map[(int)playerPosition.Y, (int)playerPosition.X] = Player;
            _map[(int)keyPosition.Y, (int)keyPosition.X] = Key;
        }

        public void PrintMap() // Gibt die Map zeilenweise in der Konsole aus.
        {
            Console.SetCursorPosition(0, 0);
            for (int y = 0; y < _map.GetLength(0); y++)
            {
                Console.WriteLine();
                for (int x = 0; x < _map.GetLength(1); x++)
                {
                    Console.Write(_map[y, x]);
                }
            }
        }
        public void HasKey() // Prüft, ob der Spieler auf dem Schlüssel steht, und setzt dann den bool playerHasKey auf true.
        {
            if (playerPosition.X == keyPosition.X && playerPosition.Y == keyPosition.Y)
            {
                playerHasKey = true;
            }
        }

        public void PlayerMovement()  // Liest eine Bewegungstaste (W/A/S/D), berechnet die neue Position, verhindert Laufen durch Wände,
                                      // aktualisiert die Map und prüft ob der Spieler die Tür mit dem Schlüssel öffnen kann.
        {
            if (keytimer.CheckIfTimerIsDone())
            {
                if (!playerHasKey)
                {
                    _map[keyPosition.Y, keyPosition.X] = Floor;
                    SetRandomKeyPosition();
                    keytimer = new KeySpawnTimer(3000);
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
                case ConsoleKey.UpArrow:
                    newY--;
                    Console.Beep(800, 50);
                    break;
                case ConsoleKey.S:
                case ConsoleKey.DownArrow:
                    newY++;
                    Console.Beep(600, 50);
                    break;
                case ConsoleKey.A:
                case ConsoleKey.LeftArrow:
                    newX--;
                    Console.Beep(750, 50);
                    break;
                case ConsoleKey.D:
                case ConsoleKey.RightArrow:
                    newX++;
                    Console.Beep(700, 50);
                    break;
                default:
                    return;
            }

            if (_map[newY, newX] != Wall && _map[newY, newX] != Door)
            {
                _map[playerPosition.Y, playerPosition.X] = Floor;

                playerPosition.X = newX;
                playerPosition.Y = newY;

                _map[newY, newX] = Player;

                PrintMap();
            }
            if (_map[newY, newX] == Door && playerHasKey)
            {
                _map[playerPosition.Y, playerPosition.X] = Floor;
                playerPosition.X = newX;
                playerPosition.Y = newY;

                _map[newY, newX] = Player;

                PrintMap();
                Console.Clear();
                Console.WriteLine("Congratulations ! You got the Key opened the Door and are free ! \n Your Great! :)");
                gameWon = true;


            }

        }

    }
}


