Console.WriteLine("Please Enter number :");
int N = Convert.ToInt32(Console.ReadLine());
while (N < 0)
{
    Console.WriteLine("Plase Enter Positive Number");
    N = Convert.ToInt32(Console.ReadLine());
}
for (int i = 1; i <= N; i++)
{
    Console.WriteLine();
    for (int j = 1; j <= N; j++)
    {
        Console.WriteLine($"{i} * {j}= {i * j}");
    }
}