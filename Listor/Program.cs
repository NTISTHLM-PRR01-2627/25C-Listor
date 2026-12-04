List<string> names = ["Micke", "Martin", "Liv"];
names[9] = "Tobias";

names.Add("Micke");
names.Add("Johan");

// int i = Random.Shared.Next(3);

int i = 0;
while (i < names.Count)
{
  Console.WriteLine(names[i]);
  i++;
}



Console.ReadLine();



// string name = "";
// int i = Random.Shared.Next(3);
// if (i == 0)
// {
//   name = name1;
// }