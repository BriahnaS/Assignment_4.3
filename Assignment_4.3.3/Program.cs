using static System.Runtime.InteropServices.JavaScript.JSType;
// Array creation and input storing
Console.Write("Please enter how many elements are going to be store in the array: ");
int size = Convert.ToInt32(Console.ReadLine());

int[] array = new int[size];

Console.WriteLine($"Please enter the {size} element(s) in the array: ");
for (int i = 0; i < size; i++)
{
    array[i] = Convert.ToInt32(Console.ReadLine());
}
Console.WriteLine();

// Call method
FindUniqueElements();

// Method to determine frequency of elements in a dictionary
void FindUniqueElements()
{
    // Instantiate an object of the Dictionary Class
    Dictionary<int, int> frequency = new Dictionary<int, int>();


    foreach (int i in array)
    {
        if (frequency.ContainsKey(i))
        {
            frequency[i]++;
        }
        else
        {
            frequency[i] = 1;
        }
    }

    Console.WriteLine("The unique element(s) found in the array is/are: ");

    // Find the elements that are only present once and show on console
    foreach (var element in frequency)
    {
        if (element.Value == 1)
        {
            Console.WriteLine(element.Key);
        }
    }
}