using System;

namespace mis221_lab3_chandlerpeoples
{
    class Program
    {
        static void Main(string[] args)
         {
            string color = GetColor();
            Console.WriteLine("User guesses: " + color);

            Random randomNumber = new Random();
            int diceNum;
            diceNum = randomNumber.Next(6) + 1;
            

            string diceColor = DisplayResponse(diceNum); 
           
            if(color == diceColor) //Katie (TA) helped me touch up this code in office hours in order to tell whether or not the user won/lost
            {
                Console.WriteLine("You won!");
            }
            else Console.WriteLine("You lost! Try again.");
        }
         

        static string GetColor()
        {
            Console.WriteLine("Color choices:");
            Console.WriteLine("(1) RED");
            Console.WriteLine("(2) WHITE");
            Console.WriteLine("(3) BLUE");
            Console.WriteLine("Please guess your color:");
            return Console.ReadLine();
        }
        static string DisplayResponse(int diceNum)
        {
            string diceColor = "";
            if(colorRed(diceNum))
            {
                 diceColor = "RED";
                Console.WriteLine("Computer guesses: " + diceColor);
            }
            else if(colorRed2(diceNum))
            {
                 diceColor = "RED";
                Console.WriteLine("Computer guesses: " + diceColor);
            }
            else if(colorWhite(diceNum))
            {
                 diceColor = "WHITE";
                Console.WriteLine("Computer guesses: " + diceColor);
            }
            else if(colorWhite2(diceNum))
            {
                 diceColor = "WHITE";
                Console.WriteLine("Computer guesses: " + diceColor);
            }
            else if(colorBlue(diceNum))
            {
                 diceColor = "BLUE";
                Console.WriteLine("Computer guesses: " + diceColor);
            }
             else if(colorBlue2(diceNum))
            {
                 diceColor = "BLUE";
                Console.WriteLine("Computer guesses: " + diceColor);
            }
           return diceColor;
        }
        static bool colorRed(int diceNum)
        {
           if(diceNum == 1)
   
        {
            return true;
        }
            return false;
        }
        static bool colorRed2(int diceNum)
        {
        
                if(diceNum == 4)
        {
            return true;
        }
            return false;
        }
  static bool colorWhite(int diceNum)
  
  {
      
      if(diceNum == 5)
  {
      return true;
  }
    return false;
  }
   static bool colorWhite2(int diceNum)
  
  {
      if(diceNum == 2)
      
  {
      return true;
  }
    return false;
  }
  static bool colorBlue(int diceNum)
  
  {
      
      if(diceNum == 6)
      
  {
      return true;
  }
    return false;
  }
   static bool colorBlue2(int diceNum)
  
  {
      if(diceNum == 3)
         
  {
      return true;
  }
    return false;
  }
 
}
}

