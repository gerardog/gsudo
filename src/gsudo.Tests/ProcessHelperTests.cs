using System;
using System.Diagnostics;
using System.IO;
using gsudo.Helpers;
using Microsoft.VisualStudio.TestTools.UnitTesting;

namespace gsudo.Tests
{
    [TestClass]
    public class ProcessHelperTests
    {
        [TestMethod]
        public void BashCacheRoot_MissingGrandparent_UsesStableConsoleProcess()
        {
            Func<Process> missingGrandparent = () => throw new ArgumentException();
            Func<uint[]> consoleProcesses = () => new uint[] { 101, 202 };

            var first = ProcessHelper.GetBashCacheableRootProcessId(301, "bash",
                missingGrandparent, consoleProcesses, () => throw new AssertFailedException());
            var second = ProcessHelper.GetBashCacheableRootProcessId(302, "bash",
                missingGrandparent, consoleProcesses, () => throw new AssertFailedException());

            Assert.AreEqual(202, first);
            Assert.AreEqual(first, second);
        }

        [TestMethod]
        public void BashCacheRoot_MissingGrandparentWithoutConsoleProcesses_UsesParent()
        {
            Assert.AreEqual(301, ProcessHelper.GetBashCacheableRootProcessId(301, "bash",
                () => null, () => new uint[0], () => throw new AssertFailedException()));
            Assert.AreEqual(301, ProcessHelper.GetBashCacheableRootProcessId(301, "bash",
                () => null, () => null, () => throw new AssertFailedException()));
        }

        [TestMethod]
        public void BashCacheRoot_ExistingGrandparent_ContinuesOnlyForMatchingShell()
        {
            using (var grandparent = Process.GetCurrentProcess())
            {
                var name = Path.GetFileNameWithoutExtension(grandparent.MainModule.FileName);
                Func<uint[]> unexpectedConsoleLookup = () => throw new AssertFailedException();

                Assert.AreEqual(301, ProcessHelper.GetBashCacheableRootProcessId(301, name + "-other",
                    () => grandparent, unexpectedConsoleLookup, () => throw new AssertFailedException()));
                Assert.AreEqual(404, ProcessHelper.GetBashCacheableRootProcessId(301, name.ToUpperInvariant(),
                    () => grandparent, unexpectedConsoleLookup, () => 404));
            }
        }
    }
}
