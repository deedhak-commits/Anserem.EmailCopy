using Xunit;
using EmailCopy;

namespace EmailCopy.Tests;

public sealed class EmailCopyProcessorTests
{
    private readonly EmailCopyProcessor _processor = new(DefaultRules.Create());

    [Theory]
    // Четыре примера из задания.
    [InlineData("q.qweshnikov@batut.com; w.petrov@alfa.com;", "f.patit@buisness.com", "f.patit@buisness.com; v.vladislavovich@alfa.com;")]
    [InlineData("t.kogni@acl.com", "i.ivanov@tbank.ru", "i.ivanov@tbank.ru")]
    [InlineData("t.kogni@acl.com; i.ivanov@tbank.ru;", "e.gras@tbank.ru; t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;", "e.gras@tbank.ru")]
    [InlineData("z.xcy@email.com", "p.rivet@email.com", "p.rivet@email.com")]
    // Дополнительные сценарии.
    [InlineData("user@tbank.ru", "", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;")]
    [InlineData("", "user@vtb.ru", "user@vtb.ru; a.aleksandrov@vtb.ru;")]
    [InlineData("user@vtb.ru", "", "a.aleksandrov@vtb.ru")]
    [InlineData("", "", "")]
    [InlineData("v.vladislavovich@alfa.com", "", "")]
    [InlineData("user@alfa.com", "v.vladislavovich@alfa.com", "v.vladislavovich@alfa.com")]
    [InlineData("i.ivanov@tbank.ru", "t.tbankovich@tbank.ru; v.veronickovna@tbank.ru;", "")]
    [InlineData("user@alfa.com", "s.sergeev@alfa.com; v.vladislavovich@alfa.com;", "s.sergeev@alfa.com")]
    [InlineData("a.andreev@alfa.com", "v.vladislavovich@alfa.com", "")]
    [InlineData("i.ivanov@tbank.ru; user@vtb.ru;", "t.tbankovich@tbank.ru", "a.aleksandrov@vtb.ru")]
    [InlineData("user@alfa.com; user@vtb.ru;", "", "v.vladislavovich@alfa.com; a.aleksandrov@vtb.ru;")]
    [InlineData("user@ALFA.COM", "V.VLADISLAVOVICH@ALFA.COM", "V.VLADISLAVOVICH@ALFA.COM")]
    [InlineData("I.IVANOV@TBANK.RU", "T.TBANKOVICH@TBANK.RU", "")]
    [InlineData("user@notalfa.com; user@sub.alfa.com;", "", "")]
    [InlineData(" user@vtb.ru ; ; ", "  other@example.com ; ", "other@example.com; a.aleksandrov@vtb.ru;")]
    [InlineData("i.ivanov@tbank.ru; t.tbankovich@tbank.ru;", "t.tbankovich@tbank.ru", "")]
    [InlineData("t.tbankovich@tbank.ru", "", "v.veronickovna@tbank.ru")]
    [InlineData("user@alfa.com; s.sergeev@alfa.com;", "external@example.com", "external@example.com")]
    public void Process_ReturnsExpectedCopy(string to, string copy, string expected)
    {
        var email = new EmailMessage { To = to, Copy = copy };
        var result = _processor.Process(email);

        Assert.Equal(expected, result.Copy);
        Assert.Equal(to, result.To);
        Assert.Equal(copy, email.Copy);
    }

    [Fact]
    public void Process_DoesNotChangeOtherFieldsOrOriginalMessage()
    {
        var email = new EmailMessage
        {
            From = "sender@tbank.ru",
            To = "user@vtb.ru",
            Copy = "",
            BlindCopy = "hidden@alfa.com",
            Title = "Тема",
            Body = "Текст письма"
        };

        var result = _processor.Process(email);

        Assert.Equal(email with { Copy = "a.aleksandrov@vtb.ru" }, result);
        Assert.Equal(string.Empty, email.Copy);
    }

    [Fact]
    public void Process_SecondCallDoesNotAddDuplicates()
    {
        var email = new EmailMessage { To = "user@tbank.ru; user@alfa.com;" };

        var first = _processor.Process(email);
        var second = _processor.Process(first);

        Assert.Equal(first, second);
    }

    [Fact]
    public void Process_UsesRulesPassedToConstructor()
    {
        var processor = new EmailCopyProcessor(new[]
        {
            new DomainRule("example.org", new[] { "audit@example.org" }, Array.Empty<string>())
        });

        var result = processor.Process(new EmailMessage { To = "user@example.org" });

        Assert.Equal("audit@example.org", result.Copy);
    }
}
