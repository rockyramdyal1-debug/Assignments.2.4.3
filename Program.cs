namespace QuadrantCoordinate
{
    class Program
    {
        static void Main(string[] args)
        {
            // Input x coordinate
            Console.WriteLine("Enter the x coordinate:");
            int x = Convert.ToInt32(Console.ReadLine());

            // Input y coordinate
            Console.WriteLine("Enter the y coordinate:");
            int y = Convert.ToInt32(Console.ReadLine());

            // Check if both point are in the first quadrant
            if (x > 0 && y > 0)
            {
                Console.WriteLine($"Coordinates ({x},{y}) are in quadrant 1");
            }
            // Check if both point are in the second quadrant
            else if (x < 0 && y > 0)
            {
                Console.WriteLine($"Coordinates ({x},{y}) are in quadrant 2");
            }
            // Check if both point are in the third quadrant
            else if (x < 0 && y < 0)
            {
                Console.WriteLine($"Coordinates ({x},{y}) are in quadrant 3");

            }
            // Check if both point are in the fourth quadrant
            else if (x > 0 && y < 0)
            {
                Console.WriteLine($"Coordinates ({x},{y}) are in quadrant 4");
            } 
            else
            {
                Console.WriteLine($"Coordinates ({x},{y}) is not in any quadrant");
            }
        }            
    }
}