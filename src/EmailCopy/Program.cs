using System.Text;
using EmailCopy;

Console.InputEncoding = Encoding.UTF8;
Console.OutputEncoding = Encoding.UTF8;

var processor = new EmailCopyProcessor(DefaultRules.Create());

Console.WriteLine("Автоматическое заполнение поля Copy");
Console.WriteLine("Вводите адреса через точку с запятой. Пустое поле допустимо.");
Console.Write("To: ");
var to = Console.ReadLine() ?? string.Empty;
Console.Write("Copy: ");
var copy = Console.ReadLine() ?? string.Empty;

var email = new EmailMessage { To = to, Copy = copy };
var result = processor.Process(email);

Console.WriteLine();
Console.WriteLine("Результат:");
Console.WriteLine($"To: {result.To}");
Console.WriteLine($"Copy: {result.Copy}");
