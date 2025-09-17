




{
    // Input array
    int[] array = { 1, 2, 2, 3, 3, 3, 4, 4, 4, 4 };

    // Dictionary to store element frequencies
    Dictionary<int, int> frequency = new Dictionary<int, int>();

    // Count frequencies
    foreach (int num in array)
    {
        if (frequency.ContainsKey(num))
        {
            frequency[num]++;
        }
        else
        {
            frequency[num] = 1;
        }
    }

    // Display the frequencies
    Console.WriteLine("Element Frequencies:");
    foreach (var pair in frequency)
    {
        Console.WriteLine($"Element {pair.Key}: {pair.Value} times");
    }
}