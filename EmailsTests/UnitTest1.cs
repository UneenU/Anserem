using Emails;

namespace EmailsTests;

public class CopyRulesTests
{
    private static readonly CopyRules Rules = CopyRules.Load(Path.Combine(AppContext.BaseDirectory, "domain-rules.json"));

    public static TheoryData<string[], string[], string[]> Cases => new()
    {
        { ["q.qweshnikov@batut.com", "w.petrov@alfa.com"], ["f.patit@buisness.com"], ["f.patit@buisness.com", "v.vladislavovich@alfa.com"] },
        { ["t.kogni@acl.com"], ["i.ivanov@tbank.ru"], ["i.ivanov@tbank.ru"] },
        { ["t.kogni@acl.com", "i.ivanov@tbank.ru"], ["e.gras@tbank.ru", "t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"], ["e.gras@tbank.ru"] },
        { ["z.xcy@email.com"], ["p.rivet@email.com"], ["p.rivet@email.com"] },
        { ["i.ivanov@tbank.ru", "w.petrov@alfa.com"], ["t.tbankovich@tbank.ru"], ["v.vladislavovich@alfa.com"] },
        { ["V.VLADISLAVOVICH@ALFA.COM"], [], [] },
        { [], ["a.aleksandrov@vtb.ru"], ["a.aleksandrov@vtb.ru"] },
        { [], ["User@VTB.RU"], ["user@vtb.ru", "a.aleksandrov@vtb.ru"] },
        { ["user@tbank.ru"], [], ["t.tbankovich@tbank.ru", "v.veronickovna@tbank.ru"] },
        { ["t.tbankovich@tbank.ru", "i.ivanov@tbank.ru"], ["V.VERONICKOVNA@TBANK.RU"], [] },
        { ["a.andreev@alfa.com"], ["v.vladislavovich@alfa.com"], [] },
        { ["user@sub.alfa.com"], [], [] },
        { [], [], [] },
    };

    [Theory]
    [MemberData(nameof(Cases))]
    public void Applies_rules_to_copy(string[] to, string[] copy, string[] expected)
    {
        var message = new EmailMessage { To = new(to), Copy = new(copy) };
        Rules.Apply(message);

        Assert.Equal(expected, message.Copy);
        Assert.Equal(to, message.To);
    }

    [Fact]
    public void Invalid_address_leaves_message_intact()
    {
        var message = new EmailMessage { To = ["user@vtb.ru"], Copy = ["broken"] };

        Assert.Throws<FormatException>(() => Rules.Apply(message));
        Assert.Equal("broken", Assert.Single(message.Copy));
    }
}
