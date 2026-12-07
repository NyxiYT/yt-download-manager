using System.Linq;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace YTDM.Tests
{
    // "Add to browser": which browser's extensions page opens.
    [TestClass]
    public class ExtensionHelpTests
    {
        const string Brave = @"C:\Program Files\BraveSoftware\Brave-Browser\Application\brave.exe";
        const string Edge = @"C:\Program Files (x86)\Microsoft\Edge\Application\msedge.exe";
        const string Firefox = @"C:\Program Files\Mozilla Firefox\firefox.exe";

        static System.Func<string, bool> Installed(params string[] files) => p => files.Contains(p);

        [TestMethod]
        public void TheDefaultBrowserWhenSupported()
        {
            var (b, exe) = ExtensionHelp.Pick(Brave, Installed(Brave, Edge));
            Assert.AreEqual("brave://extensions", b.Page);
            Assert.AreEqual(Brave, exe);
        }

        [TestMethod]
        public void AnInstalledSupportedBrowserWhenTheDefaultIsNot()
        {
            var (b, exe) = ExtensionHelp.Pick(Firefox, Installed(Firefox, Edge));
            Assert.AreEqual("edge://extensions", b.Page);
            Assert.AreEqual(Edge, exe);
        }

        [TestMethod]
        public void OperaThroughItsLauncher()
        {
            const string opera = @"C:\Users\a\AppData\Local\Programs\Opera\opera.exe";
            var (b, _) = ExtensionHelp.Pick(opera, Installed(opera));
            Assert.AreEqual("opera://extensions", b.Page);
            Assert.AreEqual("opera", b.Proc);
        }

        [TestMethod]
        public void NothingWithoutASupportedBrowser()
        {
            var (b, exe) = ExtensionHelp.Pick(Firefox, Installed(Firefox));
            Assert.IsNull(b);
            Assert.IsNull(exe);
        }
    }
}
