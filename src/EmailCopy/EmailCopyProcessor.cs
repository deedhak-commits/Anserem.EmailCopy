namespace EmailCopy;

public sealed class EmailCopyProcessor
{
    private static readonly StringComparer AddressComparer = StringComparer.OrdinalIgnoreCase;
    private readonly DomainRule[] _rules;

    public EmailCopyProcessor(IEnumerable<DomainRule> rules)
    {
        ArgumentNullException.ThrowIfNull(rules);
        _rules = rules.ToArray();
    }

    public EmailMessage Process(EmailMessage email)
    {
        ArgumentNullException.ThrowIfNull(email);

        var to = ParseAddresses(email.To);
        var originalCopy = ParseAddresses(email.Copy);
        var copy = new List<string>(originalCopy);

        // Все условия проверяются по исходным получателям, а не по добавленным адресам.
        var originalRecipients = new HashSet<string>(to.Concat(originalCopy), AddressComparer);

        foreach (var rule in _rules)
        {
            if (rule.Exceptions.Any(originalRecipients.Contains))
            {
                // Исключение действует только на адреса подстановки этого домена.
                var blockedAddresses = new HashSet<string>(rule.AddressesToAdd, AddressComparer);
                copy.RemoveAll(blockedAddresses.Contains);
                continue;
            }

            bool hasDomain = originalRecipients.Any(address =>
                AddressComparer.Equals(GetDomain(address), rule.Domain));

            if (!hasDomain)
                continue;

            // Проверяем наличие адреса как в To, так и в текущем Copy.
            var existingRecipients = new HashSet<string>(to.Concat(copy), AddressComparer);
            foreach (var address in rule.AddressesToAdd)
            {
                if (existingRecipients.Add(address))
                    copy.Add(address);
            }
        }

        // При отсутствии изменений сохраняем исходное текстовое представление Copy.
        if (copy.SequenceEqual(originalCopy, StringComparer.Ordinal))
            return email;

        return email with { Copy = FormatAddresses(copy) };
    }

    private static string[] ParseAddresses(string? value) =>
        (value ?? string.Empty).Split(';',
            StringSplitOptions.TrimEntries | StringSplitOptions.RemoveEmptyEntries);

    private static string GetDomain(string address)
    {
        int atIndex = address.LastIndexOf('@');
        return atIndex > 0 && atIndex < address.Length - 1
            ? address[(atIndex + 1)..]
            : string.Empty;
    }

    private static string FormatAddresses(IReadOnlyList<string> addresses) => addresses.Count switch
    {
        0 => string.Empty,
        1 => addresses[0],
        _ => string.Join("; ", addresses) + ";"
    };
}
