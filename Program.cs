namespace FirstP1
{
    internal class Program
    {
        static void Main(string[] args)
        {
            #region Calculation
            const decimal tax_rate = 0.06m;
            const decimal Small = 25m;
            const decimal Large = 35m;
            //************   FIXED VALUES   ************//
         

            Console.WriteLine("   Welcome To Islam's Cleaning Services");
            Console.WriteLine("   $25 For Small Carpet_____$35 For Large Carpet");
            //*************   NOTES FOR CUSTOMER   ************//




            Console.Write("   Enter Number Of Small Carpets : ");
            int Small_Carpet = int.Parse(Console.ReadLine()??"");

            Console.Write("   Enter Number Of Large Carpets : ");
            int Large_Carpet = int.Parse(Console.ReadLine()??"");


            //******************     INPUTS    *******************//

            decimal Cost = Convert.ToDecimal((Small_Carpet * Small) + (Large_Carpet * Large));
            decimal taxes = (tax_rate * Cost);
            decimal Total = (Cost + taxes);

            //*****************   CALCULATION   ******************//

            Console.WriteLine($"   Cost = {Cost:C2}");
            Console.WriteLine($"   Taxes = {taxes:C2}");
            Console.WriteLine($"   Total = {Total:C2}");
            #endregion

        }
    }
}
