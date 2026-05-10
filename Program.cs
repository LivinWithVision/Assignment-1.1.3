//1.1.3.1 - Write a program to calculate the area of a triangle, square and rectangle. Take the dimensions and display the area.

using System.Net.Quic;

string playOn = "yes";

do
{
    Console.WriteLine("Please select which shape you would like ot calculate the area of. 1: Triangle, 2: Square, 3: Rectangle.");
    int shapeChoice = Convert.ToInt32(Console.ReadLine());
    switch (shapeChoice)
    {
        case 1:
            Console.WriteLine("Please enter the base of the triangle.");
            double triBase = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Please enter the height of the triangle.");
            double triHi = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"The area of the triangle is {AreaOfTriagle(triBase, triHi)}");
            break;
        case 2:
            Console.WriteLine("Please enter the length of one side of the square.");
            double side1 = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"The area of the square is {AreaOfSquare(side1)}");
            break;
        case 3:
            Console.WriteLine("Please enter the length of the rectangle.");
            double length = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine("Please enter the width of the rectangle.");
            double width = Convert.ToDouble(Console.ReadLine());
            Console.WriteLine($"The area of the rectangle is {AreaOfRectangle(length, width)}");
            break;
        default:
            Console.WriteLine("Invalid choice. Please select 1, 2, or 3.");
            break;
    }
    Console.WriteLine("Would you like to find the area of another shape? Yes to continue, No to exit.");
    playOn = Console.ReadLine().ToLower();
} while (playOn != "no");

static double AreaOfTriagle(double triBase, double triHi)
{
    double triArea = (0.5 * triBase * triHi);
    return triArea;
}

static double AreaOfSquare(double side1)
{
    return (side1 * side1);
}

static double AreaOfRectangle(double length, double width)
{
    return (length * width);
}

// 1.1.3.2

string playOn = "yes";

do
{
    Console.WriteLine("Please select which array example you would like to see. 1: Empty Array, 2: Array with Values, 3: Array without Size, 4: Array Omit");
    int arrayChoice = Convert.ToInt32(Console.ReadLine());
    switch (arrayChoice)
    {
        case 1:
            ArrayEmpty();
            break;
        case 2:
            ArrayWithValues();
            break;
        case 3:
            ArrayWithoutSize();
            break;
        case 4:
            ArrayOmit();
            break;
        default:
            Console.WriteLine("Invalid choice. Please select 1, 2, 3, or 4.");
            break;
    }
    Console.WriteLine("Would you like to see another array example? Yes to continue, No to exit.");
    playOn = Console.ReadLine().ToLower();
} while (playOn == "yes");

static void ArrayEmpty()
{
    Console.WriteLine("Here is an array of 4 elements, you can add the elements later.");
    Console.WriteLine("string[] cars = new string[4]");
}

static void ArrayWithValues()
{
    Console.WriteLine("Here is an array of 4 elements with the elements added at creation.");
    Console.WriteLine("string[] cars = new string[4] {'Volvo', 'BMW', 'Ford', 'Mazda'}");
}

static void ArrayWithoutSize()
{
    Console.WriteLine("Here is an array of 4 elements without specifying the size.");
    Console.WriteLine("string[] cars = new string[] {'Volvo', 'BMW', 'Ford', 'Mazda'}");
}

static void ArrayOmit()
{
    Console.WriteLine("Here is an array of 4 elements, omitting the new keyword and without specifying the size.");
    Console.WriteLine("string[] cars = {'Volvo', 'BMW', 'Ford', 'Mazda'}");
}


// 1.1.3.3 

int[] myNumbers = new int[3] {2, 5, 7 };
Console.WriteLine("The values stored in the array are:");
foreach (int i in myNumbers)
{
    Console.WriteLine(i);
}
Console.WriteLine("The values stored in the array in reverse are:");
for (int i = 0; i < myNumbers.Length / 2; i++)
{
    int temp = myNumbers[i];
    myNumbers[i] = myNumbers[myNumbers.Length - 1 - i];
    myNumbers[myNumbers.Length - 1 - i] = temp;
}
foreach (int i in myNumbers)
{
    Console.WriteLine(i);
}