// Copyright (c) Charlie Poole, Rob Prouse and Contributors. MIT License - see LICENSE.txt

using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using NUnit.Engine;

namespace NUnit.Common
{
    /// <summary>
    /// Package settings that pass the engine's extension directories, and the
    /// requests to enable or disable extensions, to agents, which find their own
    /// extensions, such as framework drivers. The engine adds them to packages
    /// and agents read them back. They aren't among the API's setting definitions.
    /// </summary>
    public static class ExtensionSettings
    {
        /// <summary>
        /// The name of the setting that holds the extension directories, as absolute paths.
        /// </summary>
        public const string ExtensionDirectories = "ExtensionDirectories";

        /// <summary>
        /// The name of the setting that holds the type names of extensions to enable.
        /// </summary>
        public const string EnabledExtensions = "EnabledExtensions";

        /// <summary>
        /// The name of the setting that holds the type names of extensions to disable,
        /// which are disabled after those to enable are enabled.
        /// </summary>
        public const string DisabledExtensions = "DisabledExtensions";

        private static readonly char DirectorySeparator = Path.PathSeparator;
        private const char NameSeparator = ';';

        /// <summary>
        /// Adds the extension settings to a package and all its subpackages,
        /// replacing any already there. An empty list adds no setting.
        /// </summary>
        /// <param name="package">The package</param>
        /// <param name="extensionDirectories">The extension directories, as absolute paths</param>
        /// <param name="enabledExtensions">Type names of extensions to enable</param>
        /// <param name="disabledExtensions">Type names of extensions to disable</param>
        public static void AddExtensionSettings(
            this TestPackage package,
            IEnumerable<string> extensionDirectories,
            IEnumerable<string> enabledExtensions,
            IEnumerable<string> disabledExtensions)
        {
            Guard.ArgumentNotNull(package);

            AddListSetting(package, ExtensionDirectories, extensionDirectories, DirectorySeparator);
            AddListSetting(package, EnabledExtensions, enabledExtensions, NameSeparator);
            AddListSetting(package, DisabledExtensions, disabledExtensions, NameSeparator);
        }

        /// <summary>
        /// Gets the extension directories, or none if the setting is missing.
        /// </summary>
        public static string[] GetExtensionDirectories(this PackageSettings settings) =>
            GetList(settings, ExtensionDirectories, DirectorySeparator);

        /// <summary>
        /// Gets the type names of extensions to enable, or none if the setting is missing.
        /// </summary>
        public static string[] GetEnabledExtensions(this PackageSettings settings) =>
            GetList(settings, EnabledExtensions, NameSeparator);

        /// <summary>
        /// Gets the type names of extensions to disable, or none if the setting is missing.
        /// </summary>
        public static string[] GetDisabledExtensions(this PackageSettings settings) =>
            GetList(settings, DisabledExtensions, NameSeparator);

        private static void AddListSetting(TestPackage package, string name, IEnumerable<string> values, char separator)
        {
            Guard.ArgumentNotNull(values);

            var list = values.ToList();
            if (list.Count == 0)
                return;

            SetRecursively(package, new PackageSetting<string>(name, string.Join(separator.ToString(), list)));
        }

        private static void SetRecursively(TestPackage package, PackageSetting setting)
        {
            package.Settings.Set(setting);
            foreach (var subPackage in package.SubPackages)
                SetRecursively(subPackage, setting);
        }

        private static string[] GetList(PackageSettings settings, string name, char separator)
        {
            Guard.ArgumentNotNull(settings);

            return settings.HasSetting(name) && settings.GetSetting(name) is string value
                ? value.Split(new[] { separator }, StringSplitOptions.RemoveEmptyEntries)
                : Array.Empty<string>();
        }
    }
}
