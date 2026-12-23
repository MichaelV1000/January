int addFive(int x)
{
    int total = x;

    total = total + x * 11;

    total = total - 7 * x;

    return total;
}

Console.WriteLine(addFive(6));