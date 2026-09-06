using Newtonsoft.Json;

public class Group
{
    private class GroupMemberData
    {
        public readonly Account Account;
        public readonly GroupMember Member;
        public GroupMemberData(Account account, GroupMember member)
        {
            Account = account;
            Member = member;
        }
    }

    private readonly IReadOnlyList<GroupMemberData> _Members;
    public readonly string Name;
    private Group(string name, GroupMember[] members, List<Account> accounts)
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

        List<GroupMemberData> foundMembers = new();
        foreach (GroupMember member in members)
        {
            if (accountsSet.TryGetValue(member.RSN, out Account? account))
            {
                foundMembers.Add(new(account, member));
            }
        }


        _Members = foundMembers;
        Name = name;
    }

    public void StartGroup(Configuration configuration)
    {
        foreach (GroupMemberData member in _Members)
        {
            Launcher.LaunchRunelite(
                member.Account.SessionId, 
                member.Account.AccountId, 
                member.Account.DisplayName, 
                configuration, 
                member.Member.ProxyChainsConfig,
                member.Member.Profile);
        Thread.Sleep(100);
        }
    }

    private class GroupMember
    {
        [JsonProperty]
        public readonly string RSN = null!;
        [JsonProperty]
        public readonly string Profile = null!;
        [JsonProperty]
        public readonly string ProxyChainsConfig = null!;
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
            GroupMember[] group = JsonConvert.DeserializeObject<GroupMember[]>(json) 
                ?? throw new("Failed to deserialize");

            string name = Path.GetFileNameWithoutExtension(Path.GetFileName(groupName));
            groups.Add(new(name, group, accounts));
        }

        return groups;
    }
}
