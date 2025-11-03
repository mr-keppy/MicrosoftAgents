namespace MicrosoftAgents;
public class MyService
{
    private readonly Dictionary<string, string> _cache = new();
    private bool _isInitialized = false;

    public async Task<List<string>> GetUserDataAsync(int userId, bool includeInactive)
    {
        if (!_isInitialized)
        {
            await InitializeAsync();
        }

        var users = await FetchUsersAsync();

        // bad: filtering logic is duplicated and too long
        var filtered = new List<string>();
        foreach (var user in users)
        {
            if (includeInactive)
            {
                if (user.Contains("admin") || user.Contains(userId.ToString()))
                    filtered.Add(user);
            }
            else
            {
                if (!user.Contains("inactive") && user.Contains(userId.ToString()))
                    filtered.Add(user);
            }
        }

        Log("Filtered users count: " + filtered.Count);

        return filtered;
    }

    private async Task InitializeAsync()
    {
        // blocking async call
        await Task.Delay(1000);
        _isInitialized = true;
    }

    private async Task<List<string>> FetchUsersAsync()
    {
        await Task.Delay(200); // simulate I/O
        return new List<string> { "user1", "user2", "admin1", "inactive_user3" };
    }

    private void Log(string message)
    {
        Console.WriteLine(DateTime.Now + " - " + message);
    }

    // bad: synchronous method doing async work
    public List<string> GetCachedUsers()
    {
        if (!_cache.Any())
        {
            var task = FetchUsersAsync();
            task.Wait(); // blocks thread
            foreach (var u in task.Result)
            {
                _cache[u] = u;
            }
        }

        return _cache.Keys.ToList();
    }
}
