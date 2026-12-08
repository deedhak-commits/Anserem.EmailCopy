namespace EmailCopy;

public static class DefaultRules
{
    public static IReadOnlyList<DomainRule> Create() => new DomainRule[]
    {
        new("tbank.ru",
            new[] { "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru" },
            new[] { "i.ivanov@tbank.ru" }),
        new("alfa.com",
            new[] { "v.vladislavovich@alfa.com" },
            new[] { "s.sergeev@alfa.com", "a.andreev@alfa.com" }),
        new("vtb.ru",
            new[] { "a.aleksandrov@vtb.ru" },
            Array.Empty<string>())
    };
}
