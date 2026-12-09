using System.Text.Json;
using Emails;

var rulesPath = Path.Combine(AppContext.BaseDirectory, "domain-rules.json");
CopyRules rules;
try
{
    rules = CopyRules.Load(rulesPath);
}
catch (Exception ex)
{
    Console.Error.WriteLine($"Не удалось загрузить правила из \"{rulesPath}\". {ex.Message}");
    return 1;
}

try
{
    var message = new EmailMessage { To = ReadAddressList("To"), Copy = ReadAddressList("Copy") };
    rules.Apply(message);
    Console.WriteLine($"To: {Addresses.Format(message.To)}");
    Console.WriteLine($"Copy: {Addresses.Format(message.Copy)}");
    return 0;
}
catch (FormatException ex)
{
    Console.Error.WriteLine(ex.Message);
    return 1;
}

static List<string> ReadAddressList(string name)
{
    Console.Write($"{name}: ");
    return Addresses.ParseToList(Console.ReadLine() ?? "");
}