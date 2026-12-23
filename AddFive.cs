int findMin(int x, int y)
{
    int min = 0;

    if (x <= y)
    {
        min = x;
    }
    else
    {
        min = y;
    }

    return min;
}

Console.WriteLine(findMin(-3, 7));