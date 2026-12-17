using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Data.Repositories;
using Webbist.AideEnLigne.Services.Users;

namespace Webbist.AideEnLigne.Tests.Users;

[TestClass]
public class UserServiceTests
{
    [TestMethod]
    public async Task CreateUserAsync_AlwaysCreatesAUserRole()
    {
        var repository = new CapturingRepository();
        var service = new UserService(repository);

        var response = await service.CreateUserAsync(Request());

        Assert.AreEqual("user", repository.Created.Role);
        Assert.AreEqual("user", response.Role);
    }

    [TestMethod]
    public async Task CreateUserAsync_KeepsTheIdentityProviderId()
    {
        var repository = new CapturingRepository();
        var id = Guid.NewGuid();

        await new UserService(repository).CreateUserAsync(Request(id));

        Assert.AreEqual(id, repository.Created.Id);
    }

    [TestMethod]
    public async Task UpdateUserProfileAsync_NeverChangesTheRole()
    {
        var repository = new CapturingRepository();

        await new UserService(repository).UpdateUserProfileAsync(Request());

        Assert.IsNull(repository.Updated.Role);
    }

    private static UserRequest Request(Guid? id = null) => new()
    {
        Id = id ?? Guid.NewGuid(),
        Firstname = "Patrick",
        Lastname = "Gendron",
        Email = "patrick@example.com",
        Photo = "https://example.com/p.png",
        Club = "Alpha",
        Microsite = "https://example.com/club"
    };

    private sealed class CapturingRepository : IUserRepository
    {
        public User Created { get; private set; }
        public User Updated { get; private set; }

        public Task<User> CreateUserAsync(User user)
        {
            Created = user;
            return Task.FromResult(user);
        }

        public Task<bool> UpdateUserProfileAsync(User user)
        {
            Updated = user;
            return Task.FromResult(true);
        }

        public Task<User> GetUserByEmailAsync(string email) => throw new NotSupportedException();
        public Task<User> GetUserByIdAsync(Guid id) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnNewQuestion(Guid authorId, string club) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnUpdateQuestion(Guid questionId, Guid authorId) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnUpdateOfficialAnswer(Guid questionId) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnNewAnswer(Guid answerAuthorId, Question question) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnOfficialAnswer(Guid answerAuthorId, Question question) => throw new NotSupportedException();
        public Task<NotificationPreference> GetUserNotificationPreferencesAsync(Guid userId) => throw new NotSupportedException();
        public Task<bool> UpdateNotificationPreferencesAsync(NotificationPreference updatedPreferences) => throw new NotSupportedException();
    }
}
