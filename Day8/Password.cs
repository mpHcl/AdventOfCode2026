// Test

using System.Text;

// Test
// string seed = "abcde";
// int start = 60;
// int length = 8;

// Input
string seed = "smqnhbjc";
int start = 1531;
int length = 16;
StringBuilder s = new StringBuilder(seed);

int c = 1; 
while (s.Length < start + length)
{
    string temp = s.ToString(c - 1, c);
    s.Append(new string(temp.Reverse().ToArray()));
    c += 1;
}


Console.WriteLine(s.ToString().Substring(start - 1, length));