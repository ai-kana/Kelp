using Newtonsoft.Json;

public class Group
{
    private readonly IReadOnlyList<Account> _Members;
    private readonly string _Profile;
    public readonly string Name;
    private Group(string name, string profile, List<Account> accounts, string[] members)
    {
        Dictionary<string, Account> accountsSet = new();
        foreach (Account account in accounts)
        {
            if (account.DisplayName != null)
            {
                Console.WriteLine($"Found account {account.DisplayName}");
                accountsSet.Add(account.DisplayName, account);
            }
        }

        List<Account> foundAccounts = new();
        foreach (string member in members)
        {
            if (accountsSet.TryGetValue(member, out Account? account))
            {
                foundAccounts.Add(account);
            }
        }

        _Members = foundAccounts;
        _Profile = profile;
        Name = name;
    }

    public void StartGroup(Configuration configuration)
    {
        foreach (Account member in _Members)
        {
            Launcher.LaunchRunelite(member.SessionId, member.AccountId, member.DisplayName, configuration, _Profile);
        }
    }

    private class GroupTarget
    {
        [JsonProperty]
        public readonly string Profile = null!;
        [JsonProperty]
        public readonly string[] Accounts = null!;
    }

    public static async Task<List<Group>> CreateGroupsAsync(List<Account> accounts)
    {
        List<Group> groups = new();
        foreach (string groupName in Directory.GetFiles("./Groups", "*.json"))
        {
            using StreamReader reader 
                = new(File.Open(groupName, FileMode.Open, FileAccess.Read));

            string json = await reader.ReadToEndAsync();
            Console.WriteLine(json);
            GroupTarget group = JsonConvert.DeserializeObject<GroupTarget>(json) 
                ?? throw new("Failed to deserialize");

            string name = Path.GetFileNameWithoutExtension(Path.GetFileName(groupName));
            groups.Add(new(name, group.Profile, accounts, group.Accounts));
        }

        return groups;
    }
}
