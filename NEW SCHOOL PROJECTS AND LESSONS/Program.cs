/*
 /*
enum Days
{
    Monday,
    Tuesday,
    Wednesday,
    Thursday,
}

class Program
{
    static void Main()
    {
        Days Cleaners = Days.Thursday;

        switch (Cleaners)
        {
            case Days.Monday:
                Console.WriteLine("""
                    The cleaners are:

                    Alejandria, Gaveriel Jhaztine C.
                    Bautista, Shen P.
                    Correjado, Amber C.
                    Maliwat, Meg Ryan M.
                    Panis, Noriel T.
                    Taguiam, Sean Rex Q.
                    """);
                break;

            case Days.Tuesday:
                Console.WriteLine("""
                    The cleaners are:

                    Arandia, Lujille F.
                    Bellezas, Precious Mae F.
                    Escarpe, Cheryl lance D.
                    Moriente, Ken Cristan C.
                    Quejada, Robby A.
                    Tapion, John Michael C.
                    """);
                break;

            case Days.Wednesday:
                Console.WriteLine("""
                    The cleaners are:

                    Baclas, Renz Cedrick B.
                    Casin, Reese Nicole D.
                    Fernandez, Claight H.
                    Padilla, Godfrey M.
                    Regole, Jhon David N.
                    Tawatao, Jericho V.
                    """);
                break;

            case Days.Thursday:
                Console.WriteLine("""
                    The cleaners are:

                    Barrameda, Justin Joshua E.
                    Centeno, Lemer M.
                    Magpantay, Alexa Joyce D.
                    Panganiban, Marc Hezekiel H.
                    Sasaluya, Joem T.
                    Teofilo, Jethro Cyron G.
                    """);
                break;

        }
        Console.ReadKey();
    }
}
*/

class Program
{
    static void Main()
    {

        // Noriel T. Panis (11 - Noteworthiness)

        Console.Write("Please enter your grade level: ");
        int GradeLevel = Convert.ToInt32(Console.ReadLine()); //Initialization of the variable and to convert string user input into an int
        
        //gumamit nalang po ako dito ng multi-line for easy to read po
        Console.WriteLine("""
    Please enter your meal plan, please press
    'N' = None
    'S' = Standard snack
    'F' = Full meal
    """);

        /* Over here maam I used the Convert.ToChar method to convert the user string input and nag
         string methods narin po ako maam, I used Trim() to remove all user input's whitespaces and ToUpper()
        to make the user input automaticallu uppercase */

        char MealPlan = Convert.ToChar(Console.ReadLine().Trim().ToUpper());

        Console.Write("Please enter your strand ('STEM', 'ABM', 'HUMSS', 'TVL' or 'JHS' for Junior High): ");
        string Strand = Console.ReadLine().Trim().ToUpper(); // Same goes here rin po maam

        /* I initialized the variable input po for validation para po sa boolean isScholar, to determine
         if they are a scholar or not */

        Console.Write("Are you a scholar? (Y/N): ");
        string input = Console.ReadLine().Trim().ToUpper();
        bool isScholar; // Declaration of boolean

        if (input == "Y" || input == "YES") // To determine if it's true
        {
            isScholar = true;
        }
        else if (input == "N" || input == "NO") // To determine if it's false
        {
            isScholar = false;
        }
        else // nag-else po ako dito, because the user might put something else like "maybe" or "idk"
        {
            isScholar = false;
        }

        // Grade Level Validation
        if (GradeLevel < 7 || GradeLevel > 12)
        {
            Console.WriteLine("INVALID_GRADE");
        }
        else if (GradeLevel >= 7 && GradeLevel <= 12)
        {
            Console.WriteLine("VALID_GRADE");
        }

        decimal RegistrationFee = 0.00m; // Initialization of registration fee by strand / category

        // Nag switch statement po ako to determine how much is their registration fee based on their strand / category
        switch (Strand)
        {
            case "JHS":
                Console.WriteLine("Your registration fee is $15.00");
                RegistrationFee = 15.00m;
                break;

            case "STEM":
                Console.WriteLine("Your registration fee is $25.00 (Includes lab materials)");
                RegistrationFee = 25.00m;
                break;

            case "ABM":
                Console.WriteLine("Your registration fee is $20.00");
                RegistrationFee = 20.00m;
                break;

            case "HUMSS":
                Console.WriteLine("Your registration fee is $20.00");
                RegistrationFee = 20.00m;
                break;

            case "TVL":
                Console.WriteLine("Your registration fee is $30.00 (Includes workshop gear)");
                RegistrationFee = 30.00m;
                break;

            default:
                Console.WriteLine("INVALID_STRAND");
                break;
        }

        // Strand & Grade Alignment Rule
        if (GradeLevel >= 7 && GradeLevel <= 10)
        {
            if (Strand != "JHS") //Nag not-equal to po ako maam for effiency and better readability
            {
                Console.WriteLine("STRAND_MISMATCH");
            }
        }
        else if (GradeLevel >= 11 && GradeLevel <= 12)
        {
            if (Strand == "JHS")
            {
                Console.WriteLine("STRAND_MISMATCH");
            }
            else if (Strand == null) // If the user did not put any strand/category
            {
                Console.WriteLine("NO_STRAND");
            }
        }

        decimal MealFee = 0.00m; // Initialization of MealFee

        //Meal Plan Surcharge
        if (Strand == "JHS")
        {
            switch (MealPlan)
            {
                // For JHS I added the registration fee and their meal plan surcharge
                case 'N':
                    MealFee = 0.00m;
                    break;
                case 'S':
                    MealFee = 8.00m;
                    break;
                case 'F':
                    MealFee = 18.00m;
                    break;
                default:
                    Console.WriteLine("INVALID_MEAL_PLAN");
                    break;
            }
        }
        else if (Strand == "STEM")
        {
            switch (MealPlan)
            {
                // For STEM I added the registration fee and their meal plan surcharge
                case 'N':
                    MealFee = 0.00m;
                    break;
                case 'S':
                    MealFee = 8.00m;
                    break;
                case 'F':
                    MealFee = 18.00m;
                    break;
                default:
                    Console.WriteLine("INVALID_MEAL_PLAN");
                    break;
            }
        }
        else if (Strand == "ABM")
        {
            switch (MealPlan)
            {
                // For ABM I added the registration fee and their meal plan surcharge
                case 'N':
                    MealFee = 0.00m;
                    break;
                case 'S':
                    MealFee = 8.00m;
                    break;
                case 'F':
                    MealFee = 18.00m;
                    break;
                default:
                    Console.WriteLine("INVALID_MEAL_PLAN");
                    break;
            }
        }
        else if (Strand == "HUMSS")
        {
            switch (MealPlan)
            {
                // For HUMSS I added the registration fee and their meal plan surcharge
                case 'N':
                    MealFee =  0.00m;
                    break;
                case 'S':
                    MealFee = 8.00m;
                    break;
                case 'F':
                    MealFee = 18.00m;
                    break;
                default:
                    Console.WriteLine("INVALID_MEAL_PLAN");
                    break;
            }
        }
        else if (Strand == "TVL")
        {
            switch (MealPlan)
            {
                // For TVL I added the registration fee and their meal plan surcharge
                case 'N':
                    MealFee =  0.00m;
                    break;
                case 'S':
                    MealFee =  8.00m;
                    break;
                case 'F':
                    /*based sa instructions po maam 
                    "Special Rule for Full Meals ('F'): Senior High students (Grades 11–12) in full-day
                    workshops get a $3.00 discount on the full meal plan
                    (add $15.00 instead of $18.00)" so I assumed na mga TVL students po sila maam.*/

                    // if they are grade 11 or 12 and their strand is TVL they have a $3.00 discount that's why they only have a $15.00 charge
                    if (GradeLevel == 11 || GradeLevel == 12)
                    {
                        MealFee = 15.00m;
                    }
                    else
                    {
                        MealFee = 18.00m;
                    }
                    break;

                default:
                    Console.WriteLine("INVALID_MEAL_PLAN");
                    break;
            }
        }

        decimal TotalFee = RegistrationFee + MealFee; // Initialization of the TotalFee

        if (isScholar) // If they are a scholar they have a 50% discount
        {
            TotalFee *= 0.50m;
            Console.WriteLine($"Your total fee is ${TotalFee}");
        }
        else // If not then they pay the whole fee
        {
            Console.WriteLine($"Your total fee is ${TotalFee}");
        }

        Console.ReadKey(); //para po ito maam na hindi agad ma close ang terminal po
    }
}