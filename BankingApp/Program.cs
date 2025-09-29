/*
 * Class name: Banking App
 * Version 1 
 * Author: Ryan Knipe
 * */

//Function and methods should be verbs.
//with c#, Pascal case should be used with function names 
// starting with a capital letter for each word
//Function names should not have underscored in their names
using System.Xml.Serialization;

void BuildBankingApp()
{
    // Initialise variable
    //note that an amount is not assigned to the variable
    int choice;

    //Display the main menu screen
    Console.WriteLine("Please choose an option");
    Console.WriteLine("=======================");
    Console.WriteLine("1 - Deposit or withdraw funds");
    Console.WriteLine("2 - View current account information");
    Console.WriteLine("please choose an option (1-2)");

    //Read users choice menu choice.
    // Convert the string to an integer
    //using explict typecasting

    choice = Convert.ToInt32(Console.ReadLine());

    // The || in the loop represents OR
    // which means that a menu choice or 1 or 2
    // is accepted for this logical operation
    if (choice == 1 || choice ==2)
    { 
        // valid menu choice
        if (choice ==1)
    {
        //Deposit or withdraw funds
        Console.WriteLine("You have chosen to deposit or withdraw funds");
    }
    else
    {
        //View current account information
        Console.WriteLine(" you have chosen to view current account information");
    }
}
else
{ //Invalid menu choice
    Console.WriteLine("invalid choice, please choose 1 or 2");
}

}

  

BuildBankingApp();
