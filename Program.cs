

byte a = 5;
byte b = 6;
byte c = 7;
byte enboyuk;

if (a >= b && a >= c)
{
    enboyuk = a;
}
else if (b >= a && b >= c)
{
    enboyuk = b;
}
else
{
    enboyuk = c;
}
Console.WriteLine(enboyuk);




byte grade = 64;

if (grade < 65)
{
    Console.WriteLine("Kesilib");
}
else if (grade >= 65 && grade <= 84)
{
    Console.WriteLine("Adi Diplom Alib");
}
else if (grade >= 85 && grade <= 94)
{
    Console.WriteLine("Seref Diplomu Alib");
}
else if (grade >= 95 && grade <= 100)
{
    Console.WriteLine("Yuksek Seref Diplomu Alib");
}

{
    byte eded = 46;


    byte teklik = eded % 10;

    byte onluq = eded / 10;

    byte cemi = (teklik + onluq);

    Console.WriteLine(cemi);
}

