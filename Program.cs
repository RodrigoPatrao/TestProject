Console.Clear();

string[] myStrings = ["I like pizza. I like roast chicken. I like salad", "I like all three of the menu choices"];
int periodLocation = 0;
int periodLength = 0;

do
{
  periodLocation = myStrings[0].IndexOf(".");
  string subStringResult = myStrings[0].Substring(periodLength, periodLocation);
  System.Console.WriteLine($"{subStringResult}");
  periodLength += periodLocation + 2;

} while (periodLocation != -1);
