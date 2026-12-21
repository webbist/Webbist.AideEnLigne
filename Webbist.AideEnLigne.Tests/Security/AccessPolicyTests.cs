using Webbist.AideEnLigne.API.Security;
using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Data.Repositories;
using Webbist.AideEnLigne.Services.Security;

namespace Webbist.AideEnLigne.Tests.Security;

[TestClass]
public class AccessPolicyTests
{
    private static readonly Guid Author = Guid.NewGuid();
    private static readonly Guid Other = Guid.NewGuid();
    private static readonly Guid Admin = Guid.NewGuid();
    private static readonly Guid QuestionId = Guid.NewGuid();
    private static readonly Guid AnswerId = Guid.NewGuid();

    private static AccessPolicy Policy() => new(new FakeQuestions(), new FakeAnswers(), new FakeUsers());

    [TestMethod]
    public async Task Question_OnlyTheAuthorEdits()
    {
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanEditQuestionAsync(Author, QuestionId));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanEditQuestionAsync(Other, QuestionId));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanEditQuestionAsync(Admin, QuestionId));
    }

    [TestMethod]
    public async Task Question_AuthorOrAdminDeletes()
    {
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanDeleteQuestionAsync(Author, QuestionId));
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanDeleteQuestionAsync(Admin, QuestionId));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanDeleteQuestionAsync(Other, QuestionId));
    }

    [TestMethod]
    public async Task Answer_OnlyTheAuthorEdits()
    {
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanEditAnswerAsync(Author, AnswerId));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanEditAnswerAsync(Other, AnswerId));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanEditAnswerAsync(Admin, AnswerId));
    }

    [TestMethod]
    public async Task Answer_AuthorOrAdminDeletes()
    {
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanDeleteAnswerAsync(Author, AnswerId));
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanDeleteAnswerAsync(Admin, AnswerId));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanDeleteAnswerAsync(Other, AnswerId));
    }

    [TestMethod]
    public async Task OfficialStatus_IsReservedToAdmins()
    {
        Assert.AreEqual(AccessDecision.Allowed, await Policy().CanChangeAnswerStatusAsync(Admin));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanChangeAnswerStatusAsync(Author));
        Assert.AreEqual(AccessDecision.Forbidden, await Policy().CanChangeAnswerStatusAsync(Guid.NewGuid()));
    }

    [TestMethod]
    public async Task UnknownItem_IsNotFound()
    {
        Assert.AreEqual(AccessDecision.NotFound, await Policy().CanEditQuestionAsync(Author, Guid.NewGuid()));
        Assert.AreEqual(AccessDecision.NotFound, await Policy().CanDeleteQuestionAsync(Admin, Guid.NewGuid()));
        Assert.AreEqual(AccessDecision.NotFound, await Policy().CanEditAnswerAsync(Author, Guid.NewGuid()));
        Assert.AreEqual(AccessDecision.NotFound, await Policy().CanDeleteAnswerAsync(Admin, Guid.NewGuid()));
    }

    [TestMethod]
    public void CallerId_ComesFromTheHeader()
    {
        var id = Guid.NewGuid();
        var request = new Microsoft.AspNetCore.Http.DefaultHttpContext().Request;
        request.Headers[CallerExtensions.HeaderName] = id.ToString();

        Assert.AreEqual(id, request.GetCallerId());
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("nope")]
    [DataRow("00000000-0000-0000-0000-000000000000")]
    public void CallerId_IsNullWhenMissingOrInvalid(string value)
    {
        var request = new Microsoft.AspNetCore.Http.DefaultHttpContext().Request;
        if (value != null) request.Headers[CallerExtensions.HeaderName] = value;

        Assert.IsNull(request.GetCallerId());
    }

    private sealed class FakeQuestions : IQuestionRepository
    {
        public Task<Question> GetQuestionByIdAsync(Guid id) =>
            Task.FromResult(id == QuestionId ? new Question { Id = id, UserId = Author } : null);

        public Task<Question> CreateQuestionAsync(Question question) => throw new NotSupportedException();
        public Task<IQueryable<Question>> GetQuestions() => throw new NotSupportedException();
        public Task<bool> UpdateQuestionAsync(Question question) => throw new NotSupportedException();
        public Task<bool> DeleteQuestionAsync(Guid id) => throw new NotSupportedException();
        public Task<List<string>> GetAttachmentNamesAsync(Guid questionId) => throw new NotSupportedException();
        public Task<HashSet<string>> GetUsedAttachmentNamesAsync(IEnumerable<string> names) => throw new NotSupportedException();
    }

    private sealed class FakeAnswers : IAnswerRepository
    {
        public Task<Guid?> GetAuthorIdAsync(Guid id) => Task.FromResult<Guid?>(id == AnswerId ? Author : null);

        public Task<Answer> CreateAnswerAsync(Answer answer) => throw new NotSupportedException();
        public Task<IQueryable<Answer>> GetAnswers() => throw new NotSupportedException();
        public Task<Answer> UpdateAnswerStatusAsync(Guid answerId, AnswerStatus newStatus) => throw new NotSupportedException();
        public Task<bool> UpdateAnswerAsync(Answer updatedAnswer) => throw new NotSupportedException();
        public Task<bool> DeleteAnswerAsync(Guid id) => throw new NotSupportedException();
        public Task<string> GetAttachmentNameAsync(Guid id) => throw new NotSupportedException();
    }

    private sealed class FakeUsers : IUserRepository
    {
        public Task<User> GetUserByIdAsync(Guid id)
        {
            if (id == Admin) return Task.FromResult(new User { Id = id, Role = "Admin" });
            if (id == Author || id == Other) return Task.FromResult(new User { Id = id, Role = "User" });
            return Task.FromResult<User>(null);
        }

        public Task<User> CreateUserAsync(User user) => throw new NotSupportedException();
        public Task<bool> UpdateUserProfileAsync(User user) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnNewQuestion(Guid authorId, string club) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnUpdateQuestion(Guid questionId, Guid authorId) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnUpdateOfficialAnswer(Guid questionId) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnNewAnswer(Guid answerAuthorId, Question question) => throw new NotSupportedException();
        public Task<IEnumerable<string>> GetEmailsToNotifyOnOfficialAnswer(Guid answerAuthorId, Question question) => throw new NotSupportedException();
        public Task<NotificationPreference> GetUserNotificationPreferencesAsync(Guid userId) => throw new NotSupportedException();
        public Task<bool> UpdateNotificationPreferencesAsync(NotificationPreference updatedPreferences) => throw new NotSupportedException();
    }
}
