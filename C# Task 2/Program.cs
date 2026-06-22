TASK2();

static void TASK2()
{

    /*
    2. Restaurant Tip Calculator
        
        Ask for the bill amount and tip percentage, then display the tip and final total.
        Concepts: numeric data types, type casting, arithmetic operators.
        Challenge: Round the final total to two decimal places.
    */


    Console.Write("What's your total bill amount: ");
    decimal billAmount = decimal.Parse(Console.ReadLine());

    Console.Write("Enter your Tip precentage    : ");
    decimal tipPrecentage = decimal.Parse(Console.ReadLine());

    decimal tipAmount = billAmount * (tipPrecentage / 100);
    decimal finalTotal = billAmount + tipAmount;

    Console.WriteLine($"Yout Tip Amount: {tipAmount:C}");
    Console.Write($"Your total is  : {finalTotal:C}");


}
