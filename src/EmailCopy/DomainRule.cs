namespace EmailCopy;

public sealed record DomainRule(
    string Domain,
    IReadOnlyList<string> AddressesToAdd,
    IReadOnlyList<string> Exceptions);
