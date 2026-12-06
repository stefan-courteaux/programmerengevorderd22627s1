using Unions.Data.DataModel;

namespace Unions.Data;

// De repository weet niks van business-regels of HTTP.
public class UserRepository
{
    private readonly Dictionary<int, UserDataModel> _users = new()
    {
        [1] = new UserDataModel(1, "Alice", "alice@example.com"),
        [2] = new UserDataModel(2, "Bob", "bob@example.com"),
    };

    private int _nextId = 3;

    public IEnumerable<UserDataModel> GetAll()
    {
        return _users.Values;
    }

    public UserDataModel? GetById(int id)
    {
        return _users.GetValueOrDefault(id);
    }

    public bool EmailExists(string email, int? excludeId = null)
    {
        return _users.Values.Any(u => u.Email.Equals(email, StringComparison.OrdinalIgnoreCase) && u.Id != excludeId);
    }

    public UserDataModel Add(string name, string email)
    {
        var user = new UserDataModel(_nextId++, name, email);
        _users[user.Id] = user;
        return user;
    }

    public void Update(UserDataModel user)
    {
        _users[user.Id] = user;
    }

    public bool Delete(int id)
    {
        return _users.Remove(id);
    }
}
