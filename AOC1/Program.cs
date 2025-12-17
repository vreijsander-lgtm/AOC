string path = @"C:\Users\vreij\source\repos\AOC1\AOC1\TextFile1.txt";
string[] readText = File.ReadAllLines(path);
int awnser = 50;
int amountofzero = 0;
foreach (string line in readText)
{
    bool ans = line.Contains("L");
    if (ans)
    {
        string noL = line.Replace("L", "");

        if (int.TryParse(noL, out int number))
        {
            awnser -= number;
        }
    }
    else if (!ans)
    {
        string noR = line.Replace("R", "");

        if (int.TryParse(noR, out int number))
        {
            awnser += number;
        }
    }
    if (awnser < 0 || awnser >= 100)
    {
        amountofzero += 1;
        if (awnser >= 100)
        {
            awnser -= 100;
        }
        else if (awnser <= 0){
            awnser += 100;
        }
    }
}
Console.WriteLine(amountofzero);