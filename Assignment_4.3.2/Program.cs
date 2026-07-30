Console.Write("Please enter how many elements are going to be store in the array: ");
int size = Convert.ToInt32(Console.ReadLine());

int[] array = new int[size];

Console.WriteLine($"Please enter the {size} element(s) in the array: ");
for (int i = 0; i < size; i++)
{
    array[i] = Convert.ToInt32(Console.ReadLine());
}

DetermineFrequency();

void DetermineFrequency()
{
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

    foreach (var element in frequency)
    {
        Console.WriteLine($"{element.Key} occurs {element.Value} time(s).");
    }
}

