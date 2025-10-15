using System;

public class Program
{
    public static void Main(string[] args)
    {
        Console.Write("輸入座標: ");
        string coordinates = Console.ReadLine();

        bool isWhite = SquareIsWhite(coordinates);
        string color = isWhite ? "白色" : "黑色";

        Console.WriteLine($" {color}。");
    }

    public static bool SquareIsWhite(string coordinates)
    {
        int c = (coordinates[0] + coordinates[1]) % 2;

        switch (c)
        {
            case 1:  
                return true; 

            case 0: 
                return false;

            default:
                return false;
        }
    }
}