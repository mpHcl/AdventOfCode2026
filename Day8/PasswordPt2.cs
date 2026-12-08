string seed = "smqnhbjc";
long start = 1531 + 100000000000000;
int length = 16;

char GetCharacter(long position)
{
    while (position >= seed.Length)
    {
        long low = 1; 
        long high = 1; 

        while (seed.Length + high * (high + 1) / 2 <= position) high *= 2;

        while (low < high)
        {
            long mid = low + (high - low) / 2;
            long newLength = seed.Length + mid * (mid + 1) / 2;

            if (newLength > position)
            {
                high = mid;
            }
            else
            {
                low = mid + 1; 
            }
        }

        long n = low; 

        long previousLength = seed.Length + (n - 1) * n / 2;

        position = 2 * n - 2- (position - previousLength);
    }

    return seed[(int) position];
}

char[] password = new char[length];

for (int i = 0; i < length; i++)
{
    password[i] = GetCharacter(start - 1 + i);
}

Console.WriteLine(new string(password));