Console.WriteLine("Input a string");
var strLine = Console.ReadLine();
var nLen = strLine.Length;
for(int i = 0; i < nLen; i++)
{
    var c = 0;
    for(int j = 0; j < nLen; j++)
    {
        if(strLine[i] == strLine[j])
        {
            c++;
        }
    }
    Console.WriteLine("The symbol {0} occurs {1} times", strLine[i], c);
}
Console.Read();