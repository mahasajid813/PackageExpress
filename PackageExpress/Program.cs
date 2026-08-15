using System;

// Displays the welcome message to the user.
Console.WriteLine("Welcome to Package Express. Please follow the instructions below.");

// Asks the user to enter the package weight.
Console.WriteLine("Please enter the package weight:");

// Stores the package weight entered by the user.
decimal weight = Convert.ToDecimal(Console.ReadLine());

// Checks if the package weighs more than 50.
if (weight > 50)
{
    Console.WriteLine("Package too heavy to be shipped via Package Express. Have a good day.");
    return;
}
// Asks the user to enter the package width.
Console.WriteLine("Please enter the package width:");

// Stores the package width entered by the user.
decimal width = Convert.ToDecimal(Console.ReadLine());
// Asks the user to enter the package height.
Console.WriteLine("Please enter the package height:");

// Stores the package height entered by the user.
decimal height = Convert.ToDecimal(Console.ReadLine());
// Asks the user to enter the package length.
Console.WriteLine("Please enter the package length:");

// Stores the package length entered by the user.
decimal length = Convert.ToDecimal(Console.ReadLine());

// Adds the width, height, and length together.
decimal dimensions = width + height + length;

// Checks if the total dimensions are greater than 50.
if (dimensions > 50)
{
    Console.WriteLine("Package too big to be shipped via Package Express.");
    return;
}
// Calculates the shipping quote by multiplying height, width, length,
// and weight, then dividing the result by 100.
decimal quote = (height * width * length * weight) / 100;

// Displays the shipping quote as a dollar amount.
Console.WriteLine($"Your estimated total for shipping this package is: ${quote:F2}");

// Displays a thank-you message.
Console.WriteLine("Thank you!");