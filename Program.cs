namespace sang_kaqaz_qeychi
{
    internal class Program
    {
        static void Main(string[] args)
        {
           Random rnd = new Random();
            int playerScore = 0;
            int computerScore = 0;
            string[] tools = { "rock", "paper", "scissors" };
            while (true)
            {

                Console.WriteLine("please type your choose between (rock,paper,scissors)");
                Console.Write("Choose or type exit : ");

                string computerChoose = tools[rnd.Next(0, 3)];
                string userChoose = Console.ReadLine();



                if (userChoose == "exit" || userChoose == "Exit")
                {
                  
                    break;
                }
                if (userChoose != "rock" && userChoose != "paper" && userChoose != "scissors")
                {

                    continue;
                }
                
                
                    string result = GetWinner(userChoose, computerChoose);
                    Console.WriteLine(result + $", computer choose is : {computerChoose}\n");
                    if (result == "player win")
                        playerScore++;
                    if (result == "computer win")
                        computerScore++;

                    Console.WriteLine($"computer : {computerScore} _ player : {playerScore}\n");

                   

                

            }

            Console.WriteLine("\n\t\t <<GOOD LUCK!>>");

                static string GetWinner(string user, string computer)
                {
                    if (user == computer) { return "draw"; }
                    if ((user == "rock" && computer == "scissors") || (user == "paper" && computer == "rock") || (user == "scissors" && computer == "paper"))
                    {
                        return "player win";
                    }
                    else
                    {
                        return "computer win";

                    }
                }
            
        }
    }
}
