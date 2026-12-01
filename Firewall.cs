using System.Security.Cryptography;
using System.Text;

internal sealed class Firewall
{
    private const string RuleGroup = "App Network Toggle";
    private const int Outbound = 2;
    private const int Block = 0;
    private const int AnyProtocol = 256;
    private const int AllProfiles = int.MaxValue;
    private readonly dynamic rules = CreateObject("HNetCfg.FwPolicy2").Rules;

    public bool IsBlocked(string path)
    {
        dynamic? rule = FindOwnedRule(path);
        return rule is not null && rule.Enabled;
    }

    public void SetBlocked(string path, bool blocked)
    {
        dynamic? existing = FindOwnedRule(path);
        if (!blocked)
        {
            if (existing is not null)
                rules.Remove(RuleName(path));
            return;
        }

        if (existing is not null)
        {
            existing.Enabled = true;
            return;
        }

        dynamic rule = CreateObject("HNetCfg.FWRule");
        rule.Name = RuleName(path);
        rule.Description = $"Blocks outbound network access for {Path.GetFileName(path)}.";
        rule.Grouping = RuleGroup;
        rule.ApplicationName = path;
        rule.Protocol = AnyProtocol;
        rule.Direction = Outbound;
        rule.Action = Block;
        rule.Profiles = AllProfiles;
        rule.Enabled = true;
        rules.Add(rule);
    }

    private dynamic? FindOwnedRule(string path)
    {
        string name = RuleName(path);
        foreach (dynamic rule in rules)
        {
            if (!string.Equals((string)rule.Name, name, StringComparison.OrdinalIgnoreCase))
                continue;

            if (rule.Grouping != RuleGroup ||
                !string.Equals((string)rule.ApplicationName, path, StringComparison.OrdinalIgnoreCase) ||
                rule.Direction != Outbound || rule.Action != Block)
                throw new InvalidOperationException("An existing firewall rule conflicts with this app's rule.");

            return rule;
        }

        return null;
    }

    private static string RuleName(string path)
    {
        byte[] hash = SHA256.HashData(Encoding.UTF8.GetBytes(path.ToUpperInvariant()));
        return $"{RuleGroup} - {Path.GetFileName(path).ToLowerInvariant()} - {Convert.ToHexString(hash)}";
    }

    private static dynamic CreateObject(string programId) =>
        Activator.CreateInstance(Type.GetTypeFromProgID(programId, throwOnError: true)!)
        ?? throw new InvalidOperationException("Windows Firewall is unavailable.");
}
