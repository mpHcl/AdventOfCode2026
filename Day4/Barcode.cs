string[] barcodes = File.ReadAllLines("input.txt");

int result = 0; 

int Count(string barcode)
{
    @test:
    for (int i = 1; i < barcode.Length; i++)
    {
        bool valid = true;

        for (int j = 0; j < i; j++)
        {
            int index = j; 
            char expected = barcode[j];

            while (index < barcode.Length)
            {
                if (barcode[index] != '?')
                {
                    if (expected == '?')
                    {
                        expected = barcode[index];
                    }
                    else if (barcode[index] != expected) {
                        valid = false;
                        continue @test;
                    }
                }
                
                index += i;
            }
        } 

        if (valid) return i;
    }

    return barcode.Length;
}

foreach (string barcode in barcodes)
{
    result += Count(barcode);
}

Console.WriteLine(result);

string newBarcode = String.Join("", barcodes, 0, barcodes.Length);
Console.WriteLine(Count(newBarcode));
