using System.Text.Json;
using System.Text.Json.Serialization;

namespace Emails;

public class CopyRules
{
    private sealed record DomainRule(string Domain, string[] Exceptions, string[] Copies);

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
        RespectRequiredConstructorParameters = true,
        RespectNullableAnnotations = true,
        UnmappedMemberHandling = JsonUnmappedMemberHandling.Disallow
    };

    private readonly DomainRule[] _rules;

    private CopyRules(DomainRule[] rules) => this._rules = rules;

    public static CopyRules Load(string path)
    {
        using var file = File.OpenRead(path);
        var rules = JsonSerializer.Deserialize<DomainRule[]>(file, JsonOptions)
                    ?? throw new JsonException("Неверный формат задания правил");

        return new CopyRules(Array.ConvertAll(rules, NormalizeRule));
    }

    private static DomainRule NormalizeRule(DomainRule rule)
    {
        return new DomainRule(
            rule.Domain.ToLowerInvariant(),
            Array.ConvertAll(rule.Exceptions, Addresses.NormalizeAddress),
            Array.ConvertAll(rule.Copies, Addresses.NormalizeAddress));
    }

    public void Apply(EmailMessage message)
    {
        var addresses = message.To.Select(Addresses.NormalizeAddress).ToHashSet();
        var copy = message.Copy.Select(Addresses.NormalizeAddress).ToList();
        addresses.UnionWith(copy);

        var additions = new List<string>();
        var exclusions = new HashSet<string>();
        foreach (var rule in _rules)
        {
            var suffix = "@" + rule.Domain;
            if (!addresses.Any(address => address.EndsWith(suffix)))
                continue;

            if (addresses.Overlaps(rule.Exceptions))
                exclusions.UnionWith(rule.Copies);
            else
                additions.AddRange(rule.Copies);
        }

        copy.AddRange(additions.Except(addresses));
        copy.RemoveAll(exclusions.Contains);
        message.Copy = copy;
    }
}