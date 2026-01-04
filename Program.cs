//Goal: Make one of those 2d puzzle games with none of the actual puzzles (I mean there's gonna be some gates but thats it)
//Using a 20 by 20 board, each value in the 2d array will represent a different tile: (0 = empty, 1 = player, 2 = goal, 3 = wall, 4 = gate, 5 = key, 6 = sign, etc)

//First Test with movmenet, Console is cleared after the info from signs are added, meaning the player can't read the sign.
//Second thing is that when the goal is reached, the player's position isn't reset (since the entire board isn't reset)

//Second Test with movmement, remembered I never implemented level select (will add later), also going out of bounds aka hitting the edge will crash
//the game. Also I want to add "sound effects" when hitting objects like walls so more interaction bools!

//Third Test with movement, added level select (just need to add more levels lmao), fixed going out of bounds by making it act like a wall through
//a try catch, also added sound effects for basically everything except signs. Now I just need to add more levels.

using System;
using System.Diagnostics.Tracing;
using System.Net.NetworkInformation;

class MazeGame
{
    static int[,] board = new int[20, 20];
    static int level = 1;
    static bool keyPossesion = false; //Used for if the player has a key to unlock gates (turn true on collection and false on use)

    static bool activeGame = true; //Used to keep the game running in Main()
    static bool signInteracted = false; //Used to display sign info after the Console clear.
    static bool wallHit = false; //Used to play sound effect when player hits a wall
    static bool keyCollected = false; //Used to play sound effect when player collects a key
    static bool gateUnlocked = false; //Used to play sound effect when player unlocks a gate
    static bool levelComplete = false; //Used to indicate level completion for stuff like noise


    static string playerInput(string error, string instruction = "", int inputType = 0)
    {
        Console.WriteLine(instruction);
        string? input = "";
        bool completed = false;
        do
        {
            input = Console.ReadLine();
            if (input == null)
            {
                input = ""; //Im tired of a predicted error happening here but never occurring
            }
            input = input.ToLower().Trim();
            if (inputType == 0) //Movement
            {
                if (input == "a" || input == "s" || input == "d" || input == "w" || input == "level select" || input == "quit")
                {
                    return input;
                }
                else
                {
                    Console.WriteLine(error);
                }
            }
            if (inputType == 1) //Level Select
            {
                int parsedInput = 0;
                if (int.TryParse(input, out parsedInput))
                {
                    if (parsedInput >= 1 && parsedInput <= 4) //Change 10 to however many levels there are
                    {
                        return input;
                    }
                    else
                    {
                        Console.WriteLine(error);
                    }
                }
            }
        } while (!completed);
        return input;
    }
    static void levelSelect() //Enters the level select menu once the player inputs a certain command (Unfinished)
    {
        string input = playerInput("Invalid level, please enter a level between 1-4.", "Enter a level between 1-4 to switch levels", 1);
        level = int.Parse(input);
        LevelChanger();
    }
    static void signInteraction() //Will work once I implement movement
    {
        switch (level) //Only 1 sign per level so that it works
        {
            case 1:
                {
                    Console.WriteLine("Welcome to the game! Interact with objects by trying to move into them. Your goal is try to reach the goal tile (Displayed as V). Also type 'level select' to change to any level (1-4).");
                    break;
                }
            case 2:
                {
                    Console.WriteLine("This level is just testing some wall generation including the gate and key mechanics. Collect the key (K) to open the gate (G).");
                    break;
                }
            case 3:
                {
                    Console.WriteLine("Now I made some straight walls. Use the key for a shortcut (I probably should have made the board smaller, like 10x10).");
                    break;
                }
            case 4:
                {
                    Console.WriteLine("It would honestly be too much work if I manually designed more levels so ima just end it right here. beating this level just sends you back to the first one so this is the end. uh thanks for playing.");
                    break;
                }
        }
    }

    static void playerMovement() //Used for movement + interactions
    {
        string input = playerInput("Enter a direction (WASD), 'level select' or 'quit'");
        int playerRow = 0;
        int playerCol = 0;
        for (int i = 0; i < 20; i++) //Find player position
        {
            for (int j = 0; j < 20; j++)
            {
                if (board[i, j] == 1)
                {
                    playerRow = i;
                    playerCol = j;
                }
            }
        }
        try
        {
            switch (input) //Actual movement and interactions (notes will be repeated in each direction so I can find stuff easier)
            {
                case "w": //Moving up
                    {
                        if (board[playerRow - 1, playerCol] == 0) //Checks to see if the tile is empty (above)
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow - 1, playerCol] = 1;  //Moves player (up)
                        }
                        else if (board[playerRow - 1, playerCol] == 2) //Goal interaction
                        {
                            level++; //Advance to next level
                            LevelChanger(); //Change level
                            levelComplete = true; //Sets level complete to true to play sound effect
                        }
                        else if (board[playerRow - 1, playerCol] == 3) //Wall interaction                      
                        {
                            wallHit = true; //Sets wall hit to true to play sound effect
                        }
                        else if (board[playerRow - 1, playerCol] == 4) //Gate interaction
                        {
                            if (keyPossesion == true) //If the player has a key
                            {
                                board[playerRow, playerCol] = 0;  //Sets current position to empty
                                board[playerRow - 1, playerCol] = 1;  //Moves player (up)
                                keyPossesion = false; //Uses key
                                gateUnlocked = true; //Sets gate unlocked to true to play sound effect
                            }
                            else
                            {
                                wallHit = true; //Acts like a wall, plays wall hit sound effect
                            }
                        }
                        else if (board[playerRow - 1, playerCol] == 5) //Key interaction
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow - 1, playerCol] = 1;  //Moves player (up)
                            if (keyPossesion == true) { Console.WriteLine("Something went wrong, player already has a key??? (w)"); } //Error check
                            keyPossesion = true; //Gives player key
                            keyCollected = true; //Sets key collected to true to play sound effect
                        }
                        else if (board[playerRow - 1, playerCol] == 6) //Sign interaction
                        {
                            signInteracted = true;
                        }
                        else { Console.WriteLine("Something went wrong, tile has an invalid value??? (w)"); }
                        break;
                    }
                case "s": //Moving down
                    {
                        if (board[playerRow + 1, playerCol] == 0) //Checks to see if the tile is empty (below)
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow + 1, playerCol] = 1;  //Moves player (down)
                        }
                        else if (board[playerRow + 1, playerCol] == 2) //Goal interaction
                        {
                            level++; //Advance to next level
                            LevelChanger(); //Change level
                            levelComplete = true; //Sets level complete to true to play sound effect
                        }
                        else if (board[playerRow + 1, playerCol] == 3) //Wall interaction                      
                        {
                            wallHit = true; //Acts like a wall, plays wall hit sound effect
                        }
                        else if (board[playerRow + 1, playerCol] == 4) //Gate interaction
                        {
                            if (keyPossesion == true) //If the player has a key
                            {
                                board[playerRow, playerCol] = 0;  //Sets current position to empty
                                board[playerRow + 1, playerCol] = 1;  //Moves player (down)
                                keyPossesion = false; //Uses key
                                gateUnlocked = true; //Sets gate unlocked to true to play sound effect
                            }
                            else
                            {
                                wallHit = true; //Acts like a wall, plays wall hit sound effect
                            }
                        }
                        else if (board[playerRow + 1, playerCol] == 5) //Key interaction
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow + 1, playerCol] = 1;  //Moves player (down)
                            if (keyPossesion == true) { Console.WriteLine("Something went wrong, player already has a key??? (s)"); } //Error check
                            keyPossesion = true; //Gives player key
                            keyCollected = true; //Sets key collected to true to play sound effect
                        }
                        else if (board[playerRow + 1, playerCol] == 6) //Sign interaction
                        {
                            signInteracted = true;
                        }
                        else { Console.WriteLine("Something went wrong, tile has an invalid value??? (s)"); }
                        break;
                    }
                case "a": //Moving left
                    {
                        if (board[playerRow, playerCol - 1] == 0) //Checks to see if the tile is empty (left)
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow, playerCol - 1] = 1;  //Moves player (left)
                        }
                        else if (board[playerRow, playerCol - 1] == 2) //Goal interaction
                        {
                            level++; //Advance to next level
                            LevelChanger(); //Change level
                            levelComplete = true; //Sets level complete to true to play sound effect
                        }
                        else if (board[playerRow, playerCol - 1] == 3) //Wall interaction                      
                        {
                            wallHit = true; //Acts like a wall, plays wall hit sound effect
                        }
                        else if (board[playerRow, playerCol - 1] == 4) //Gate interaction
                        {
                            if (keyPossesion == true) //If the player has a key
                            {
                                board[playerRow, playerCol] = 0;  //Sets current position to empty
                                board[playerRow, playerCol - 1] = 1;  //Moves player (left)
                                keyPossesion = false; //Uses key
                                gateUnlocked = true; //Sets gate unlocked to true to play sound effect
                            }
                            else
                            {
                                wallHit = true; //Acts like a wall, plays wall hit sound effect
                            }
                        }
                        else if (board[playerRow, playerCol - 1] == 5) //Key interaction
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow, playerCol - 1] = 1;  //Moves player (left)
                            if (keyPossesion == true) { Console.WriteLine("Something went wrong, player already has a key??? (a)"); } //Error check
                            keyPossesion = true; //Gives player key
                            keyCollected = true; //Sets key collected to true to play sound effect
                        }
                        else if (board[playerRow, playerCol - 1] == 6) //Sign interaction
                        {
                            signInteracted = true;
                        }
                        else { Console.WriteLine("Something went wrong, tile has an invalid value??? (a)"); }
                        break;
                    }
                case "d": //Moving right
                    {
                        if (board[playerRow, playerCol + 1] == 0) //Checks to see if the tile is empty (right)
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow, playerCol + 1] = 1;  //Moves player (right)
                        }
                        else if (board[playerRow, playerCol + 1] == 2) //Goal interaction
                        {
                            level++; //Advance to next level
                            LevelChanger(); //Change level
                            levelComplete = true; //Sets level complete to true to play sound effect
                        }
                        else if (board[playerRow, playerCol + 1] == 3) //Wall interaction                      
                        {
                            wallHit = true; //Acts like a wall, plays wall hit sound effect
                        }
                        else if (board[playerRow, playerCol + 1] == 4) //Gate interaction
                        {
                            if (keyPossesion == true) //If the player has a key
                            {
                                board[playerRow, playerCol] = 0;  //Sets current position to empty
                                board[playerRow, playerCol + 1] = 1;  //Moves player (right)
                                keyPossesion = false; //Uses key
                                gateUnlocked = true; //Sets gate unlocked to true to play sound effect
                            }
                            else
                            {
                                wallHit = true; //Acts like a wall, plays wall hit sound effect
                            }
                        }
                        else if (board[playerRow, playerCol + 1] == 5) //Key interaction
                        {
                            board[playerRow, playerCol] = 0;  //Sets current position to empty
                            board[playerRow, playerCol + 1] = 1;  //Moves player (right)
                            if (keyPossesion == true) { Console.WriteLine("Something went wrong, player already has a key??? (d)"); } //Error check
                            keyPossesion = true; //Gives player key
                            keyCollected = true; //Sets key collected to true to play sound effect
                        }
                        else if (board[playerRow, playerCol + 1] == 6) //Sign interaction
                        {
                            signInteracted = true;
                        }
                        else { Console.WriteLine("Something went wrong, tile has an invalid value??? (d)"); }
                        break;
                    }
                case "quit":
                    {
                        Environment.Exit(0); //Quits the game
                        break;
                    }
                case "level select":
                    {
                        levelSelect(); //Enters level select menu
                        break;
                    }
                default:
                    {
                        Console.WriteLine("Something went wrong, player input invalid???");
                        break;
                    }
            }
        }
        catch (IndexOutOfRangeException) //Hehe easy fix for going out of bounds
        {
            wallHit = true; //Acts like a wall, plays wall hit sound effect
        }
    }
    static string TileName(int tileValue) //Used in DisplayBoard
    {
        switch (tileValue)
        {
            case 0:
                return " ";
            case 1:
                return "O";
            case 2:
                return "V";
            case 3:
                return "/";
            case 4:
                return "G";
            case 5:
                return "K";
            case 6:
                return "?";
            default:
                return "BIG ASS ERROR";
        }
    }
    static void DisplayBoard() //Displays the entire board (will need to clear console often so that it doesn't become too cluttered)
    {
        Console.WriteLine("+----------------------------------------------------------+");
        for (int row = 0; row < 20; row++)
        {
            for (int col = 0; col < 20; col++)
            {
                string name = TileName(board[row, col]); //Takes the value on the array and turns it into the letter/symbol
                if (col == 0)
                {
                    Console.Write("|" + name + "  ");
                }
                else if (col == 19)
                {
                    Console.Write(name + "|");
                }
                else
                {
                    Console.Write(name + "  ");
                }
            }
            Console.WriteLine();
        }
        Console.WriteLine("+----------------------------------------------------------+");
    }

    static void LevelChanger() //Level changed once the player reaches the flag or if its manually changed in the level select
    {
        if (level > 4) //Resets to level 1 when all levels are complete (change 3 to however many levels there are)
        {
            level = 1;
        }
        for (int i = 0; i < 20; i++) //Resets the entire board
        {
            for (int j = 0; j < 20; j++)
            {
                board[i, j] = 0;
            }
        }
        if (level == 1) //Level 1
        {
            board[1, 1] = 1; //Player start spot
            board[18, 18] = 2; //Goal spot
            for (int i = 0; i < 5; i++) //Walls
            {
                for (int j = 0; j < 5; j++)
                {
                    board[7 + i, 7 + j] = 3; //Small square in the middle
                }
            }
            board[4, 4] = 6; //Sign
        }
        if (level == 2) //Level 2
        {
            board[1, 1] = 1; //Player start spot
            board[18, 18] = 2; //Goal spot
            for (int i = 0; i < 14; i++) //Wall with huge hole in middle
            {
                for (int j = 0; j < 14; j++)
                {
                    board[3 + i, 3 + j] = 3; //Makes initial square wall
                }
            }
            for (int i = 0; i < 12; i++) //Wall with huge hole in middle
            {
                for (int j = 0; j < 12; j++)
                {
                    board[4 + i, 4 + j] = 0; //Makes initial square wall
                }
            }
            board[10, 3] = 0; //Creates a gap in the wall
            board[10, 7] = 5; //Key
            board[10, 16] = 4; //Gate
            board[8, 2] = 6; //Gate
        }
        if (level == 3)
        {
            board[0,0] = 1; //Player start
            board[5,0] = 6; //Sign
            board[19,19] = 2; //Goal spot
            board[0,2] = 5; //Key
            board[19,2] = 4; //Gate
            for (int i = 0; i < 16; i++) //Vertical walls
            {
                board[i, 3] = 3;
                board[i + 3, 5] = 3;
                board[i , 7] = 3;
                board[i + 3, 9] = 3;
                board[i, 11] = 3;
                board[i + 3, 13] = 3;
                board[i, 15] = 3;
                board[i + 3, 17] = 3;
                board[18,i + 2] = 3; //Horizontal wall
            }
        }
        if (level == 4) //Level 4
        {
            board[0,0] = 1; //Player start
            board[19,19] = 2; //Goal spot
            board[0,2] = 6; //Sign
            for (int i = 2; i < 18; i++)
            {
                board[i, i] = 3; //Diagonal wall from top left to bottom right
                board[19 - i, i] = 3; //Diagonal wall from top right to bottom left
            }
        }
    }

    public static void Main()
    {
        LevelChanger();
        DisplayBoard();
        do
        {
            playerMovement();
            Console.Clear();
            DisplayBoard();
            if (signInteracted == true)
            {
                signInteraction();
                signInteracted = false;
            }
            if (wallHit == true)
            {
                Console.WriteLine("*THUD*");
                wallHit = false;
            }
            if (keyCollected == true)
            {
                Console.WriteLine("*Kaching!*");
                keyCollected = false;
            }
            if (gateUnlocked == true)
            {
                Console.WriteLine("*Trumpet Playing*");
                gateUnlocked = false;
            }
            if (levelComplete == true)
            {
                Console.WriteLine("*Crowd cheering*");
                levelComplete = false;
            }
        } while (activeGame); //Keeps the game running
    }
}