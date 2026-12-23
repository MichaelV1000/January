int goTo = 100000;
Console.WriteLine(2);
for (int i = 3; i < goTo; i+=2)
{
    bool isPrime = true;

    for (int j = 2; j < i; j++)
    {
        if (i % j == 0)
        {
            isPrime = false;
        }
    }

    if (isPrime)
    {
        Console.WriteLine(i);
    }
}