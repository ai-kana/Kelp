public static class Program
{
    private static async Task CommandStart(string groupName, SessionIdCache cache)
    {
        List<Account> accounts = await User.GetAllAccountsAsync(cache);

        List<Group> groups = await Group.CreateGroupsAsync(accounts);

        Group? group 
            = groups.FirstOrDefault(x => string.Compare(x.Name, groupName, StringComparison.OrdinalIgnoreCase) == 0);
        if (group == null)
        {
            Console.WriteLine($"No group called {groupName}");
            return;
        }

        Configuration configuration = await JsonHelper.ReadObjectAsync<Configuration>("config.json");
        group.StartGroup(configuration);
    }

    private static async Task CommandLogin(SessionIdCache cache)
    {
        OAuth auth = new();
        await auth.LoginAsync(cache);
    }

    public static async Task CommandConfigure()
    {
        Configuration configuration = await JsonHelper.ReadObjectAsync<Configuration>("config.json");
        Launcher.LaunchRuneliteConfigure(configuration);
    }

    public static async Task CommandUpdate()
    {
        Configuration configuration = await JsonHelper.ReadObjectAsync<Configuration>("config.json");
        await RuneLiteUpdater.Update(configuration);
    }

    private static async Task CommandLaunch(string[] names, SessionIdCache cache)
    {
        if (names.Length <= 1)
        {
            return;
        }


        Configuration configuration = await JsonHelper.ReadObjectAsync<Configuration>("config.json");
        await RuneLiteUpdater.Update(configuration);

        List<Account> accounts = await User.GetAllAccountsAsync(cache);
        for (int i = 1; i < names.Length; i++)
        {

            Account account 
                = accounts.FirstOrDefault(x => string.Compare(x.DisplayName, names[i], StringComparison.OrdinalIgnoreCase) == 0) 
                ?? throw new();

            Launcher.LaunchRunelite(account.SessionId, account.AccountId, account.DisplayName, configuration);
        }
    }

    private static async Task CommandLaunchUnnamed(string id, SessionIdCache cache)
    {
        Configuration configuration = await JsonHelper.ReadObjectAsync<Configuration>("config.json");
        await RuneLiteUpdater.Update(configuration);

        List<Account> accounts = await User.GetAllAccountsAsync(cache);
        Account account = accounts.First(x => x.AccountId == id);
        Launcher.LaunchRunelite(account.SessionId, account.AccountId, account.DisplayName, configuration);
    }

    private static async Task CommandList(SessionIdCache cache)
    {
        List<Account> accounts = await User.GetAllAccountsAsync(cache);
        foreach (Account account in accounts)
        {
            if (account.DisplayName == string.Empty || account.DisplayName == null)
            {
                Console.WriteLine(account.AccountId);
            }
            else
            {
                Console.WriteLine(account.DisplayName);
            }
        }
    }

    public static async Task Main(string[] args)
    {
        if (args.Length == 0)
        {
            Console.WriteLine("start, s <name> \t Starts a group");
            Console.WriteLine("login \t\t\t Start an OAuth login for a jagex account");
            Console.WriteLine("launch, l [names] \t Start a single account");
            Console.WriteLine("list \t\t\t List all accounts");
            Console.WriteLine("clear \t\t\t Clear all cached accounts");
            Console.WriteLine("configure, c \t\t Open runelite configuration");
            Console.WriteLine("update \t\t\t Update runelite if needed");
            Console.WriteLine("unnamed \t\t\t Launch an unnamed account");
            return;
        }

        const string sessionIdPath = "Sessions.bin";
        SessionIdCache cache = SessionIdCache.Create(sessionIdPath);

        if (args[0] == "start"
            || args[0] == "s")
        {
            await CommandStart(args[1], cache);
        }
        else if (args[0] == "login")
        {
            await CommandLogin(cache);
        }
        else if (args[0] == "launch"
                || args[0] == "l")
        {
            await CommandLaunch(args, cache);
        }
        else if (args[0] == "clear")
        {
            cache.Clear();
        }
        else if (args[0] == "list")
        {
            await CommandList(cache);
        }
        else if (args[0] == "c"
                || args[0] == "configure")
        {
            await CommandConfigure();
        }
        else if (args[0] == "update")
        {
            await CommandUpdate();
        }
        else if (args[0] == "unnamed")
        {
            await CommandLaunchUnnamed(args[1], cache);
        }

        cache.Save();
    }
}
