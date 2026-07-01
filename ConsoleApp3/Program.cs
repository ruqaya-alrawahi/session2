using System;

namespace SparkToCode2026
{
    class Program
    {
        static void Main(string[] args)
        {
            Console.WriteLine("C# Fundamentals Practice");
            Console.WriteLine("Choose a task to run (1-15): ");
            int task = Convert.ToInt32(Console.ReadLine());

            switch (task)
            {
                
                // Task 1 - Personal Info Card
                
                case 1:

                    string name = "Sara";
                    int age = 21;
                    double height = 1.65;
                    bool isStudent = true;

                    Console.WriteLine("\n--- Personal Info Card ---");
                    Console.WriteLine("Name: " + name);
                    Console.WriteLine("Age: " + age);
                    Console.WriteLine("Height: " + height + " meters");
                    Console.WriteLine("Student: " + isStudent);

                    break;

                
                // Task 2 - Rectangle Calculator=
                
                case 2:

                    Console.Write("Enter rectangle length: ");
                    double length = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter rectangle width: ");
                    double width = Convert.ToDouble(Console.ReadLine());

                    double area = length * width;
                    double perimeter = 2 * (length + width);

                    Console.WriteLine("\nArea = " + area);
                    Console.WriteLine("Perimeter = " + perimeter);

                    break;

                
                // Task 3 - Even or Odd Checker
                
                case 3:

                    Console.Write("Enter a whole number: ");
                    int number = Convert.ToInt32(Console.ReadLine());

                    if (number % 2 == 0)
                    {
                        Console.WriteLine(number + " is Even.");
                    }
                    else
                    {
                        Console.WriteLine(number + " is Odd.");
                    }

                    break;

                
                // Task 4 - Voting Eligibility
                
                case 4:

                    Console.Write("Enter your age: ");
                    int voterAge = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Do you have a valid national ID? (yes/no): ");
                    string answer = Console.ReadLine();

                    bool hasID = answer.ToLower() == "yes";

                    if (voterAge >= 18 && hasID)
                    {
                        Console.WriteLine("You are eligible to vote.");
                    }
                    else
                    {
                        Console.WriteLine("You are NOT eligible to vote.");
                    }

                    break;

                
                // Task 5 - Grade Letter Lookup
                
                case 5:

                    Console.Write("Enter your grade (A, B, C, D, F): ");
                    char grade = Convert.ToChar(Console.ReadLine().ToUpper());

                    switch (grade)
                    {
                        case 'A':
                            Console.WriteLine("Excellent");
                            break;

                        case 'B':
                            Console.WriteLine("Very Good");
                            break;

                        case 'C':
                            Console.WriteLine("Good");
                            break;

                        case 'D':
                            Console.WriteLine("Pass");
                            break;

                        case 'F':
                            Console.WriteLine("Fail");
                            break;

                        default:
                            Console.WriteLine("Invalid grade");
                            break;
                    }

                    break;

                
                // Task 6 - Temperature Converter
                
                case 6:

                    Console.Write("Enter temperature in Celsius: ");
                    double celsius = Convert.ToDouble(Console.ReadLine());

                    double fahrenheit = (celsius * 9 / 5) + 32;

                    Console.WriteLine("Temperature in Fahrenheit: " + fahrenheit);

                    if (celsius < 10)
                    {
                        Console.WriteLine("Weather: Cold");
                    }
                    else if (celsius <= 30)
                    {
                        Console.WriteLine("Weather: Mild");
                    }
                    else
                    {
                        Console.WriteLine("Weather: Hot");
                    }

                    break;

                
                // Task 7 - Movie Ticket Pricing
                
                case 7:

                    Console.Write("Enter your age: ");
                    int movieAge = Convert.ToInt32(Console.ReadLine());

                    if (movieAge >= 0 && movieAge <= 12)
                    {
                        Console.WriteLine("Category: Child");
                        Console.WriteLine("Ticket Price: 2.000 OMR");
                    }
                    else if (movieAge >= 13 && movieAge <= 59)
                    {
                        Console.WriteLine("Category: Adult");
                        Console.WriteLine("Ticket Price: 5.000 OMR");
                    }
                    else if (movieAge >= 60)
                    {
                        Console.WriteLine("Category: Senior");
                        Console.WriteLine("Ticket Price: 3.000 OMR");
                    }
                    else
                    {
                        Console.WriteLine("Invalid age.");
                    }

                    break;

                
                // Task 8 - Restaurant Bill with Membership Discount
                
                case 8:

                    Console.Write("Enter total bill amount: ");
                    double bill = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Are you a loyalty member? (yes/no): ");
                    string memberAnswer = Console.ReadLine();

                    bool isMember = memberAnswer.ToLower() == "yes";

                    double discount = 0;

                    if (bill > 20 && isMember)
                    {
                        discount = bill * 0.15;
                    }

                    double finalBill = bill - discount;

                    Console.WriteLine("Original Bill: " + bill + " OMR");
                    Console.WriteLine("Discount: " + discount + " OMR");
                    Console.WriteLine("Final Amount: " + finalBill + " OMR");

                    break;

                
                // Task 9 - Day Name Finder
                
                case 9:

                    Console.Write("Enter a day number (1-7): ");
                    int day = Convert.ToInt32(Console.ReadLine());

                    switch (day)
                    {
                        case 1:
                            Console.WriteLine("Sunday");
                            break;

                        case 2:
                            Console.WriteLine("Monday");
                            break;

                        case 3:
                            Console.WriteLine("Tuesday");
                            break;

                        case 4:
                            Console.WriteLine("Wednesday");
                            break;

                        case 5:
                            Console.WriteLine("Thursday");
                            break;

                        case 6:
                            Console.WriteLine("Friday");
                            break;

                        case 7:
                            Console.WriteLine("Saturday");
                            break;

                        default:
                            Console.WriteLine("Invalid day number");
                            break;
                    }

                    break;

                
                // Task 10 - Mini Calculator
                
                case 10:

                    Console.Write("Enter first number: ");
                    double firstNumber = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter second number: ");
                    double secondNumber = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter operator (+, -, *, /, %): ");
                    char operation = Convert.ToChar(Console.ReadLine());

                    switch (operation)
                    {
                        case '+':
                            Console.WriteLine("Result = " + (firstNumber + secondNumber));
                            break;

                        case '-':
                            Console.WriteLine("Result = " + (firstNumber - secondNumber));
                            break;

                        case '*':
                            Console.WriteLine("Result = " + (firstNumber * secondNumber));
                            break;

                        case '/':

                            if (secondNumber != 0)
                            {
                                Console.WriteLine("Result = " + (firstNumber / secondNumber));
                            }
                            else
                            {
                                Console.WriteLine("Cannot divide by zero");
                            }

                            break;

                        case '%':

                            if (secondNumber != 0)
                            {
                                Console.WriteLine("Result = " + (firstNumber % secondNumber));
                            }
                            else
                            {
                                Console.WriteLine("Cannot divide by zero");
                            }

                            break;

                        default:
                            Console.WriteLine("Invalid operator");
                            break;
                    }

                    break;

                
                // Task 11 - Loan Eligibility System
                
                case 11:

                    Console.Write("Enter your age: ");
                    int loanAge = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter your monthly income (OMR): ");
                    double income = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Do you already have a loan? (yes/no): ");
                    string loanAnswer = Console.ReadLine();

                    bool hasLoan = loanAnswer.ToLower() == "yes";

                    if (loanAge >= 21 && loanAge <= 60 && income >= 400 && !hasLoan)
                    {
                        Console.WriteLine("Eligible for the loan.");
                    }
                    else
                    {
                        Console.WriteLine("Not eligible.");

                        if (loanAge < 21 || loanAge > 60)
                        {
                            Console.WriteLine("Reason: Age is out of range.");
                        }

                        if (income < 400)
                        {
                            Console.WriteLine("Reason: Monthly income is too low.");
                        }

                        if (hasLoan)
                        {
                            Console.WriteLine("Reason: Applicant already has an existing loan.");
                        }
                    }

                    break;

                
                // Task 12 - Shipping Cost Calculator
                
                case 12:

                    Console.Write("Enter region code (A, B, C): ");
                    char region = Convert.ToChar(Console.ReadLine().ToUpper());

                    Console.Write("Enter package weight (kg): ");
                    double weight = Convert.ToDouble(Console.ReadLine());

                    double baseCost = 0;
                    double extraCharge = 0;

                    switch (region)
                    {
                        case 'A':
                            baseCost = 1.000;

                            if (weight > 10)
                            {
                                extraCharge = 5.000;
                            }
                            else if (weight > 5)
                            {
                                extraCharge = 2.000;
                            }

                            Console.WriteLine("Base Cost: " + baseCost + " OMR");
                            Console.WriteLine("Extra Charge: " + extraCharge + " OMR");
                            Console.WriteLine("Total Cost: " + (baseCost + extraCharge) + " OMR");
                            break;

                        case 'B':
                            baseCost = 3.000;

                            if (weight > 10)
                            {
                                extraCharge = 5.000;
                            }
                            else if (weight > 5)
                            {
                                extraCharge = 2.000;
                            }

                            Console.WriteLine("Base Cost: " + baseCost + " OMR");
                            Console.WriteLine("Extra Charge: " + extraCharge + " OMR");
                            Console.WriteLine("Total Cost: " + (baseCost + extraCharge) + " OMR");
                            break;

                        case 'C':
                            baseCost = 7.000;

                            if (weight > 10)
                            {
                                extraCharge = 5.000;
                            }
                            else if (weight > 5)
                            {
                                extraCharge = 2.000;
                            }

                            Console.WriteLine("Base Cost: " + baseCost + " OMR");
                            Console.WriteLine("Extra Charge: " + extraCharge + " OMR");
                            Console.WriteLine("Total Cost: " + (baseCost + extraCharge) + " OMR");
                            break;

                        default:
                            Console.WriteLine("Invalid region.");
                            break;
                    }

                    break;

                
                // Task 13 - Triangle Type Classifier
                
                case 13:

                    Console.Write("Enter first side: ");
                    double side1 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter second side: ");
                    double side2 = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter third side: ");
                    double side3 = Convert.ToDouble(Console.ReadLine());

                    if (side1 + side2 > side3 &&
                        side1 + side3 > side2 &&
                        side2 + side3 > side1)
                    {
                        Console.WriteLine("Valid triangle.");

                        if (side1 == side2 && side2 == side3)
                        {
                            Console.WriteLine("Triangle Type: Equilateral");
                        }
                        else
                        {
                            if (side1 == side2 || side1 == side3 || side2 == side3)
                            {
                                Console.WriteLine("Triangle Type: Isosceles");
                            }
                            else
                            {
                                Console.WriteLine("Triangle Type: Scalene");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("The given sides do not form a valid triangle.");
                    }

                    break;

                
                // Task 14 - Online Store Checkout
                
                case 14:

                    Console.Write("Enter product code (1-3): ");
                    int productCode = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Enter quantity: ");
                    int quantity = Convert.ToInt32(Console.ReadLine());

                    Console.Write("Do you have a coupon? (yes/no): ");
                    string couponAnswer = Console.ReadLine();

                    bool hasCoupon = couponAnswer.ToLower() == "yes";

                    double unitPrice = 0;
                    string productName = "";

                    switch (productCode)
                    {
                        case 1:
                            productName = "Headphones";
                            unitPrice = 8.500;
                            break;

                        case 2:
                            productName = "Keyboard";
                            unitPrice = 12.000;
                            break;

                        case 3:
                            productName = "Mouse";
                            unitPrice = 5.000;
                            break;

                        default:
                            Console.WriteLine("Invalid product code.");
                            break;
                    }

                    if (unitPrice > 0)
                    {
                        double subtotal = unitPrice * quantity;

                        double checkoutDiscount = 0;

                        if (hasCoupon && subtotal > 20)
                        {
                            checkoutDiscount = subtotal * 0.10;
                        }

                        double afterDiscount = subtotal - checkoutDiscount;
                        double tax = afterDiscount * 0.05;
                        double finalTotal = afterDiscount + tax;

                        Console.WriteLine("Product: " + productName);
                        Console.WriteLine("Subtotal: " + subtotal + " OMR");
                        Console.WriteLine("Discount: " + checkoutDiscount + " OMR");
                        Console.WriteLine("Tax: " + tax + " OMR");
                        Console.WriteLine("Final Total: " + finalTotal + " OMR");
                    }

                    break;

                
                // Task 15 - University Admission Decision
                
                case 15:

                    Console.Write("Enter program type (S/A): ");
                    char program = Convert.ToChar(Console.ReadLine().ToUpper());

                    Console.Write("Enter GPA: ");
                    double gpa = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Enter entrance exam score: ");
                    double exam = Convert.ToDouble(Console.ReadLine());

                    Console.Write("Do you have extracurricular achievements? (yes/no): ");
                    string activityAnswer = Console.ReadLine();

                    bool hasActivity = activityAnswer.ToLower() == "yes";

                    switch (program)
                    {
                        case 'S':

                            if (gpa >= 3.0 && exam >= 75)
                            {
                                Console.WriteLine("Program: Science");
                                Console.WriteLine("Result: Admitted");
                            }
                            else if (hasActivity)
                            {
                                Console.WriteLine("Program: Science");
                                Console.WriteLine("Result: Conditionally Admitted");
                            }
                            else
                            {
                                Console.WriteLine("Program: Science");
                                Console.WriteLine("Result: Not Admitted");
                            }

                            break;

                        case 'A':

                            if (gpa >= 2.5 && exam >= 60)
                            {
                                Console.WriteLine("Program: Arts");
                                Console.WriteLine("Result: Admitted");
                            }
                            else if (hasActivity)
                            {
                                Console.WriteLine("Program: Arts");
                                Console.WriteLine("Result: Conditionally Admitted");
                            }
                            else
                            {
                                Console.WriteLine("Program: Arts");
                                Console.WriteLine("Result: Not Admitted");
                            }

                            break;

                        default:
                            Console.WriteLine("Invalid program type.");
                            break;
                    }

                    break;

                default:
                    Console.WriteLine("Task not added yet.");
                    break;
            }

            Console.WriteLine("\nPress any key to exit...");
            Console.ReadKey();
        }
    }
}