using System;

class Collection
{
    static void Main()
    {
        List<String>items = new List<String>();
        items.Add("Controller");
        items.Add("PS5 Pro");
        items.Add("Gaming Chair");

        foreach (String item in items)
        {
            Console.WriteLine(item);
        }
    }
}