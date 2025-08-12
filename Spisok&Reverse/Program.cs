
//using System.Text;

//static string lol(string s)
//{

//    StringBuilder sb = new StringBuilder(s);
//    string reversed = "";
//    for (int i = sb.Length - 1; i >= 0; i--)
//    {
//        reversed += sb[i];
//    }
//    return reversed;
//}

//Console.WriteLine("Введи строку которую хочешь перевернуть");

//string? Stroka = Console.ReadLine();

//Console.WriteLine("Ваша перевернутая строка - " + lol(Stroka));

using System.Collections.Generic;

int[] mass5 = new int[8];
for (int i = 0; i <= 4; i++)
{
    Console.WriteLine($"Введи {i}-е число");
    var d = Console.ReadLine();
    bool sucess = int.TryParse(d, out mass5[i]);
}
for (int b = 0; b <= 4; b++)
{
    Console.WriteLine(mass5[b] + " - Это элемент массива");
}

static void Bubble(List<int> listok)
{

    int n = listok.Count;

    for (int i = 0; i < n - 1; i++)
    {
        for (int j = 0; j < n - i - 1; j++)
        {
            if (listok[j] > listok[j + 1])
            {
                int temp = listok[j];
                listok[j] = listok[j + 1];
                listok[j + 1] = temp;
            }
        }
    }
}



foreach (int num in mass5)
{
    Console.Write(num + " ");
}

Console.WriteLine("Чмо какие 3 числа еще хочешь добавить?");
for (int i = 5; i <= 7; i++)
{
    Console.WriteLine($"Введи {i}-е число");
    var d = Console.ReadLine();
    bool sucess = int.TryParse(d, out mass5[i]);
}


foreach (int num in mass5)
{
    Console.Write(num + " ");
}

Console.WriteLine();
List<int> listok = [.. mass5];

Bubble(listok);

foreach (int cum in listok)
{
    Console.Write(cum + " ");
}
