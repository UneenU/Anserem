using System.Net.Mail;

namespace Emails;

public static class Addresses
{
    public static bool IsValidAddress(string? value) =>
        !string.IsNullOrEmpty(value) && MailAddress.TryCreate(value, out var address) && address.Address == value;

    internal static string NormalizeAddress(string address)
    {
        if (!IsValidAddress(address))
            throw new FormatException($"Некорректный адрес \"{address}\".");
        return address.ToLowerInvariant();
    }

    public static List<string> ParseToList(string value)
    {
        var addresses = new List<string>();
        foreach (var part in value.Split(';'))
        {
            var address = part.Trim();
            addresses.Add(NormalizeAddress(address));
        }

        return addresses;
    }

    public static string Format(List<string> addresses) => addresses.Count switch
    {
        0 => "",
        1 => addresses[0],
        _ => string.Join("; ", addresses) + ";"
    };
}