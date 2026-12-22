// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System.IO;
using System.Linq;
using NUnit.Engine;
using NUnit.Framework;

namespace NUnit.Common
{
    /// <summary>
    /// The engine passes agents the extension directories and the requests to
    /// enable or disable extensions as package settings. Agents read them back.
    /// </summary>
    public class ExtensionSettingsTests
    {
        private static readonly string[] Directories = { Path.Combine("C:", "first"), Path.Combine("D:", "second dir") };
        private static readonly string[] Enabled = { "Some.Extension" };
        private static readonly string[] Disabled = { "Other.Extension", "Third.Extension" };
        private static readonly string[] None = System.Array.Empty<string>();

        [Test]
        public void SettingNamesAreDistinctAndNotEmpty()
        {
            var names = new[] { ExtensionSettings.ExtensionDirectories, ExtensionSettings.EnabledExtensions, ExtensionSettings.DisabledExtensions };

            Assert.That(names, Is.Unique);
            Assert.That(names, Has.None.Empty);
        }

        [Test]
        public void EveryPackageGetsTheSettings()
        {
            var package = new TestPackage("test1.dll", "test2.dll");

            package.AddExtensionSettings(Directories, Enabled, Disabled);

            foreach (var p in AllPackages(package))
            {
                Assert.That(p.Settings.GetExtensionDirectories(), Is.EqualTo(Directories), p.Name);
                Assert.That(p.Settings.GetEnabledExtensions(), Is.EqualTo(Enabled), p.Name);
                Assert.That(p.Settings.GetDisabledExtensions(), Is.EqualTo(Disabled), p.Name);
            }
        }

        [Test]
        public void EmptyListsAddNoSettings()
        {
            var package = new TestPackage("test1.dll");

            package.AddExtensionSettings(None, None, None);

            foreach (var p in AllPackages(package))
                Assert.That(p.Settings.Count, Is.Zero, p.Name);
        }

        [Test]
        public void SettingsReplaceEarlierOnes()
        {
            var package = new TestPackage("test1.dll");
            package.AddExtensionSettings(Directories, Enabled, Disabled);

            package.AddExtensionSettings(Directories, Disabled, Enabled);

            Assert.That(package.Settings.GetEnabledExtensions(), Is.EqualTo(Disabled));
            Assert.That(package.Settings.GetDisabledExtensions(), Is.EqualTo(Enabled));
        }

        [Test]
        public void MissingSettingsReadAsEmpty()
        {
            var settings = new PackageSettings();

            Assert.That(settings.GetExtensionDirectories(), Is.Empty);
            Assert.That(settings.GetEnabledExtensions(), Is.Empty);
            Assert.That(settings.GetDisabledExtensions(), Is.Empty);
        }

        private static TestPackage[] AllPackages(TestPackage package) =>
            new[] { package }.Concat(package.SubPackages.SelectMany(AllPackages)).ToArray();
    }
}
