namespace ATM
{
    class Class1
    {
        static void Main(string[] args)
        {
            string M = "7993035616";
            int P = 7993;
            int amount = 20;


            Console.WriteLine("Welcome to ICICI Bank ATM");
            Console.WriteLine("Enter your Mobile Number:");

            string Mobile = Console.ReadLine();
            if (Mobile == M)
            {
                Console.WriteLine("Enter your Pin");
                int Pin = Convert.ToInt32(Console.ReadLine());
                if (Pin == P)
                {
                    Console.WriteLine("Successfully Verified");
                    Console.WriteLine("-----------------------------");
                    Boolean isExist = true;
                    while (isExist)
                    {
                        Console.WriteLine("Dear Customer,\n Select Option:\n 1 - BALANCE ENQUIRY\n 2 - WITHDRAWL AMOUNT\n 3 - DEPOSIT AMOUNT\n 4 - Exit ");

                        int s = Convert.ToInt32(Console.ReadLine());

                        switch (s)
                        {
                            case 1:
                                Console.WriteLine("Your current balance is: " + amount);
                                break;

                            case 2:
                                Console.WriteLine("Enter Amount");
                                int Amt = Convert.ToInt32(Console.ReadLine());
                                if (Amt <= amount)
                                {
                                    int z = amount - Amt;
                                    amount = z;
                                    Console.WriteLine("Your Current Balance is: " + z);
                                }
                                else { Console.WriteLine("Insufficient Funds"); }

                                break;

                            case 3:
                                Console.WriteLine("Enter Amount");
                                int y = Convert.ToInt32(Console.ReadLine());
                                amount += y;
                                Console.WriteLine("Your total account balance is: " + amount);

                                break;

                            case 4:
                                Console.WriteLine("Thanks for choosing ICICI Bank");
                                isExist = false;
                                break;

                        }
                    }


                }
                else
                {
                    Console.WriteLine("Entered Pin is wrong");
                }
            }
            else
            {
                Console.WriteLine("Entered Mobile Number is Wrong");
            }






        }

    }
}
