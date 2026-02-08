//Sturm Savage
//RCET2265
//Spring Semester
//https://github.com/savastur/SimpleCalculator.git
namespace MultiplicationTable
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userRow = "";
            int mutlipleNumber = 0;
            bool repeat = false;
            do
            {
                Console.WriteLine("Type a Number 1-12 for your multiplication table.");
                userRow = Console.ReadLine();
                                                
                try
                {
                    mutlipleNumber = int.Parse(userRow);
                    //Number limit
                    if (mutlipleNumber >= 13)
                    {
                        Console.WriteLine("Please use a number 1-12.");
                    }
                    //nested loop
                    else
                    {

                        for (int row = 1; row < mutlipleNumber + 1; row++) // This for is incremetning row by one for every interation 1-9 for rows
                        {
                            for (int column = 1; column < mutlipleNumber + 1; column++) //This for is incrementing columns 1-9.  This for completes its iterations, then the previous for starts it's next segment.
                            {
                                Console.Write((row * column).ToString().PadLeft(5)); //PadLeft adds x amount spaces after ever iteration 
                            }
                            Console.WriteLine();
                        }
                    }
                } 
                //String catch
                catch (Exception e) //Exeption catches errors with variables within the do loop.
                {
                    //End while loop
                    if (userRow == "q" || userRow == "Q")
                    {
                        Console.WriteLine("Have a Nice Day!!");
                        //end loop
                        repeat = true;
                    }
                    //Non numeric value catch.
                    else
                    {
                       userRow = "";
                       Console.WriteLine("Please use a number.");

                    }
                }
            }
            while (!repeat);
            //pause
            Console.Read();
        }
    }
}
