namespace SocialApp
{
    public class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("Hello, World!");
        }

        public void RunMission2()
        {
            Dictionary<string, int> highScores = new Dictionary<string, int>();
            highScores.Add("NinjaMan", 9500);
            highScores.Add("CodeQueen", 12000);
            highScores.Add("PixelPal", 7200);

            highScores["NinjaMan"] = 9900;

            try
            {
                Console.WriteLine(highScores["Shadow"]);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.ToString());
                Console.WriteLine("Player do not found!");
            }

            highScores.Remove("PixelPal");
        }
     
    }
}
