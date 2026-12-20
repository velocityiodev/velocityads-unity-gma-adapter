#if UNITY_IOS || UNITY_IPHONE
using System;
using System.Collections.Generic;
using System.IO;
using UnityEditor;
using UnityEditor.Build;
using UnityEditor.Build.Reporting;
using UnityEditor.iOS.Xcode;

namespace VelocityAds.GmaAdapter.Editor
{
    /// <summary>
    /// Checks the External Dependency Manager version before an iOS build, then checks the exported
    /// Xcode project and adds Velocity's ad network IDs to Info.plist. Every step is idempotent,
    /// because an "Append" build runs it again on the same project.
    /// </summary>
    internal sealed class VelocityAdsGmaIosPostProcessor : IPreprocessBuildWithReport, IPostprocessBuildWithReport
    {
        private const string AdapterPackageUrl = "github.com/velocityiodev/velocityads-ios-gma-adapter";
        private const string DependencyManagerPackage = "com.unity.external-dependency-manager";
        private const string LogPrefix = "[Velocity Ads GMA Adapter] ";

        // The adapter is linked into UnityFramework, next to Google Mobile Ads. The Velocity Ads SDK it
        // depends on is a dynamic framework, and version 2.2.0 is the first External Dependency Manager
        // that embeds such Swift package dependencies in the app. Older versions build an app that
        // cannot launch.
        private static readonly Version MinDependencyManagerVersion = new Version(2, 2, 0);

        // Runs after the External Dependency Manager has added Swift packages (order 35).
        public int callbackOrder => 100;

        public void OnPreprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS) return;

            var package = UnityEditor.PackageManager.PackageInfo.FindForPackageName(DependencyManagerPackage);
            var version = package == null ? null : NumericVersion(package.version);
            if (version != null && version >= MinDependencyManagerVersion) return;

            throw new BuildFailedException(LogPrefix + "iOS builds need Unity's External Dependency Manager (" +
                DependencyManagerPackage + ") " + MinDependencyManagerVersion + " or later, which embeds the Velocity " +
                "Ads SDK framework in the app. Found: " + (package == null ? "not installed" : package.version) +
                ". Update it in Window > Package Manager, then build again.");
        }

        // "2.2.0" or "2.2.0-pre.1" -> 2.2.0; null when the version does not start with three numbers.
        private static Version NumericVersion(string text)
        {
            var core = text.Split('-', '+')[0];
            return Version.TryParse(core, out var version) ? version : null;
        }

        public void OnPostprocessBuild(BuildReport report)
        {
            if (report.summary.platform != BuildTarget.iOS) return;

            var buildPath = report.summary.outputPath;
            CheckAdapterPackage(buildPath);
            AddAdNetworkIds(Path.Combine(buildPath, "Info.plist"));
        }

        private static void CheckAdapterPackage(string buildPath)
        {
            var projectText = File.ReadAllText(PBXProject.GetPBXProjectPath(buildPath));
            if (projectText.IndexOf(AdapterPackageUrl, StringComparison.OrdinalIgnoreCase) < 0)
            {
                throw new BuildFailedException(LogPrefix +
                    "The Xcode project does not reference the Velocity Ads GMA adapter's Swift package, so Google Mobile " +
                    "Ads cannot load Velocity ads. In Edit > Project Settings > External Dependency Manager > iOS " +
                    "Resolver, turn on Swift Package Manager Integration. Then check the Console for dependency " +
                    "resolution errors and build again.");
            }
        }

        private static void AddAdNetworkIds(string plistPath)
        {
            var plist = new PlistDocument();
            plist.ReadFromFile(plistPath);

            var added = AddAdAttributionKitIds(plist.root) + AddSkAdNetworkIds(plist.root);

            if (added > 0) plist.WriteToFile(plistPath);
        }

        private static int AddAdAttributionKitIds(PlistElementDict root)
        {
            var array = GetOrCreateArray(root, "AdNetworkIdentifiers");
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var value in array.values)
            {
                if (value is PlistElementString id) existing.Add(id.value);
            }

            var added = 0;
            foreach (var id in VelocityAdsAdNetworkIds.AdAttributionKitIds)
            {
                if (!existing.Add(id)) continue;
                array.AddString(id);
                added++;
            }
            return added;
        }

        private static int AddSkAdNetworkIds(PlistElementDict root)
        {
            var array = GetOrCreateArray(root, "SKAdNetworkItems");
            var existing = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            foreach (var value in array.values)
            {
                if (value is PlistElementDict item &&
                    item.values.TryGetValue("SKAdNetworkIdentifier", out var element) &&
                    element is PlistElementString id)
                {
                    existing.Add(id.value);
                }
            }

            var added = 0;
            foreach (var id in VelocityAdsAdNetworkIds.SkAdNetworkIds)
            {
                if (!existing.Add(id)) continue;
                array.AddDict().SetString("SKAdNetworkIdentifier", id);
                added++;
            }
            return added;
        }

        private static PlistElementArray GetOrCreateArray(PlistElementDict root, string key)
        {
            if (root.values.TryGetValue(key, out var element) && element is PlistElementArray array) return array;
            return root.CreateArray(key);
        }
    }
}
#endif
