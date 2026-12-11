using System.IO;
using System.Threading.Tasks;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace YTDM.Tests
{
    // Uninstalling removes the shortcuts even while something still has one open for a moment.
    [TestClass]
    public class RegistrationTests
    {
        [TestMethod]
        public void ShortcutHeldOpenForAMomentIsStillDeleted()
        {
            var path = Path.Combine(Path.GetTempPath(), "ytdm-test-" + Path.GetRandomFileName() + ".lnk");
            File.WriteAllText(path, "x");
            var held = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.Read);
            Registration.DeleteShortcut(path, tries: 1);
            Assert.IsTrue(File.Exists(path), "a single try fails while the file is held, as on the build server");
            var release = Task.Delay(600).ContinueWith(_ => held.Dispose());
            Registration.DeleteShortcut(path);
            release.Wait();
            Assert.IsFalse(File.Exists(path));
        }

        [TestMethod]
        public void MissingShortcutIsFine()
        {
            Registration.DeleteShortcut(Path.Combine(Path.GetTempPath(), "ytdm-none-" + Path.GetRandomFileName() + ".lnk"));
        }
    }
}
