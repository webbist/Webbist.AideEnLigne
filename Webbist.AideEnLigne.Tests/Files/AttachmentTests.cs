// Copyright (C) 2025 Webbist
//
// This program is free software; you can redistribute it and/or modify
// it under the terms of the GNU General Public License as published by
// the Free Software Foundation; version 2 of the License.
//
// This program is distributed in the hope that it will be useful,
// but WITHOUT ANY WARRANTY; without even the implied warranty of
// MERCHANTABILITY or FITNESS FOR A PARTICULAR PURPOSE.  See the
// GNU General Public License for more details.
//
// You should have received a copy of the GNU General Public License
// along with this program; if not, see <https://www.gnu.org/licenses/old-licenses/gpl-2.0.html>.

using Microsoft.Extensions.Logging.Abstractions;
using Webbist.AideEnLigne.Data;
using Webbist.AideEnLigne.Data.Repositories;
using Webbist.AideEnLigne.Services.Files;

namespace Webbist.AideEnLigne.Tests.Files;

[TestClass]
public class AttachmentTests
{
    private const string GoodName = "3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.pdf";

    [TestMethod]
    public void IsValidName_AcceptsGeneratedNamesOnly()
    {
        Assert.IsTrue(AttachmentRules.IsValidName(GoodName));
        Assert.IsTrue(AttachmentRules.IsValidName($"{Guid.NewGuid()}.jpeg"));
        Assert.IsTrue(AttachmentRules.IsValidName($"{Guid.NewGuid()}.docx"));
    }

    [TestMethod]
    [DataRow(null)]
    [DataRow("")]
    [DataRow("..\\appsettings.json")]
    [DataRow("../../etc/passwd")]
    [DataRow("..\\..\\3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.pdf")]
    [DataRow("C:\\Windows\\win.ini")]
    [DataRow("3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.exe")]
    [DataRow("3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.html")]
    [DataRow("3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.pdf.exe")]
    [DataRow("3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.pdf\n")]
    [DataRow("uploads\\3f2b8c1e-5d4a-4b7e-9c1d-0a1b2c3d4e5f.pdf")]
    [DataRow("3F2B8C1E-5D4A-4B7E-9C1D-0A1B2C3D4E5F.PDF")]
    public void IsValidName_RefusesEverythingElse(string name)
    {
        Assert.IsFalse(AttachmentRules.IsValidName(name));
    }

    [TestMethod]
    public void EnsureEmptyOrValid_AllowsEmptyAndRefusesBadNames()
    {
        AttachmentRules.EnsureEmptyOrValid(null);
        AttachmentRules.EnsureEmptyOrValid("");
        AttachmentRules.EnsureEmptyOrValid(GoodName);
        Assert.Throws<ArgumentException>(() => AttachmentRules.EnsureEmptyOrValid("..\\secret.pdf"));
    }

    [TestMethod]
    public void HasExpectedSignature_MatchesEachType()
    {
        Assert.IsTrue(AttachmentRules.HasExpectedSignature(".pdf", "%PDF-1.7"u8));
        Assert.IsTrue(AttachmentRules.HasExpectedSignature(".png", new byte[] { 0x89, 0x50, 0x4E, 0x47, 0x0D, 0x0A, 0x1A, 0x0A }));
        Assert.IsTrue(AttachmentRules.HasExpectedSignature(".jpg", new byte[] { 0xFF, 0xD8, 0xFF, 0xE0 }));
        Assert.IsTrue(AttachmentRules.HasExpectedSignature(".jpeg", new byte[] { 0xFF, 0xD8, 0xFF, 0xE1 }));
        Assert.IsTrue(AttachmentRules.HasExpectedSignature(".docx", new byte[] { 0x50, 0x4B, 0x03, 0x04 }));
        Assert.IsTrue(AttachmentRules.HasExpectedSignature(".doc", new byte[] { 0xD0, 0xCF, 0x11, 0xE0, 0xA1, 0xB1, 0x1A, 0xE1 }));
    }

    [TestMethod]
    public void HasExpectedSignature_RefusesDisguisedContent()
    {
        Assert.IsFalse(AttachmentRules.HasExpectedSignature(".png", "<html><script>alert(1)</script>"u8));
        Assert.IsFalse(AttachmentRules.HasExpectedSignature(".pdf", "MZ\u0090\u0000"u8));
        Assert.IsFalse(AttachmentRules.HasExpectedSignature(".jpg", new byte[] { 0x89, 0x50, 0x4E, 0x47 }));
        Assert.IsFalse(AttachmentRules.HasExpectedSignature(".pdf", ReadOnlySpan<byte>.Empty));
        Assert.IsFalse(AttachmentRules.HasExpectedSignature(".exe", "%PDF-"u8));
    }

    [TestMethod]
    public async Task Store_SavesUnderAGeneratedNameAndDeletes()
    {
        var root = Path.Combine(Path.GetTempPath(), "ael-tests-" + Guid.NewGuid());
        try
        {
            var store = new AttachmentStore(root);

            var name = await store.SaveAsync(new MemoryStream("%PDF-1.7"u8.ToArray()), ".pdf");

            Assert.IsTrue(AttachmentRules.IsValidName(name));
            Assert.IsTrue(File.Exists(store.GetPath(name)));
            store.Delete(name);
            Assert.IsFalse(File.Exists(Path.Combine(root, name)));
        }
        finally
        {
            if (Directory.Exists(root)) Directory.Delete(root, true);
        }
    }

    [TestMethod]
    public async Task Store_RefusesForbiddenExtensionsAndNeverTouchesOtherFiles()
    {
        var root = Path.Combine(Path.GetTempPath(), "ael-tests-" + Guid.NewGuid());
        Directory.CreateDirectory(root);
        var outside = Path.Combine(Directory.GetParent(root)!.FullName, "ael-outside-" + Guid.NewGuid() + ".txt");
        await File.WriteAllTextAsync(outside, "secret");
        try
        {
            var store = new AttachmentStore(root);

            await Assert.ThrowsAsync<ArgumentException>(() => store.SaveAsync(new MemoryStream([1]), ".exe"));
            Assert.IsNull(store.GetPath("..\\" + Path.GetFileName(outside)));
            store.Delete("..\\" + Path.GetFileName(outside));
            store.Delete("../" + Path.GetFileName(outside));

            Assert.IsTrue(File.Exists(outside));
        }
        finally
        {
            File.Delete(outside);
            Directory.Delete(root, true);
        }
    }

    [TestMethod]
    public async Task Cleaner_DeletesOnlyUnusedAttachments()
    {
        var used = $"{Guid.NewGuid()}.pdf";
        var orphan = $"{Guid.NewGuid()}.png";
        var store = new FakeStore();
        var cleaner = new AttachmentCleaner(store, new FakeQuestionRepository([used]), NullLogger<AttachmentCleaner>.Instance);

        await cleaner.DeleteIfUnusedAsync([used, orphan, orphan, null, "", "..\\evil.pdf"]);

        CollectionAssert.AreEqual(new[] { orphan }, store.Deleted);
    }

    [TestMethod]
    public async Task Cleaner_NeverFailsTheCaller()
    {
        var store = new FakeStore { Fail = true };
        var cleaner = new AttachmentCleaner(store, new FakeQuestionRepository([]), NullLogger<AttachmentCleaner>.Instance);

        await cleaner.DeleteIfUnusedAsync([GoodName]);
    }

    private sealed class FakeStore : IAttachmentStore
    {
        public List<string> Deleted { get; } = [];
        public bool Fail { get; init; }
        public string GetPath(string name) => name;
        public Task<string> SaveAsync(Stream content, string extension) => throw new NotSupportedException();
        public void Delete(string name)
        {
            if (Fail) throw new IOException("locked");
            Deleted.Add(name);
        }
    }

    private sealed class FakeQuestionRepository(IEnumerable<string> used) : IQuestionRepository
    {
        public Task<HashSet<string>> GetUsedAttachmentNamesAsync(IEnumerable<string> names) =>
            Task.FromResult(names.Where(used.Contains).ToHashSet());

        public Task<List<string>> GetAttachmentNamesAsync(Guid questionId) => throw new NotSupportedException();
        public Task<Question> CreateQuestionAsync(Question question) => throw new NotSupportedException();
        public Task<Question> GetQuestionByIdAsync(Guid id) => throw new NotSupportedException();
        public Task<IQueryable<Question>> GetQuestions() => throw new NotSupportedException();
        public Task<bool> UpdateQuestionAsync(Question question) => throw new NotSupportedException();
        public Task<bool> DeleteQuestionAsync(Guid id) => throw new NotSupportedException();
    }
}
