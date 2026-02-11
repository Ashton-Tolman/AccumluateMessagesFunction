/* Ashton Tolman
 * Spring 2026
 * AccumulateMessagesFunction
 * https://github.com/Ashton-Tolman/AccumluateMessagesFunction.git
 */
namespace AccumluateMessagesFunction
{
    internal class Program
    {
        static void Main(string[] args)
        {
            string userInput = "";
            string list = "";
            string appendedList = "";

            //loop appends list until you tell it to stop
            do
            {
                Console.WriteLine($"Press Q to end and show full list." +
                                  $"\nPress enter to add your input to the list."+
                                  $"\nAdd something by typing:");
                userInput = Console.ReadLine();

                appendedList = $"{userInput} \n{list}";

                list = appendedList;
                Console.Clear();
            } while (userInput != "q" && userInput != "Q");

            //prints final list and leaves
            Console.WriteLine($"Your full list:" +
                              $"\n{appendedList}");
            Console.WriteLine("Goodbye!");
            //pause
            Console.Read();
        }
    }
}
