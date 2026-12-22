# Velocity Ads – Google Mobile Ads Adapter (Unity)

This Unity package adds the Velocity Ads custom event adapters for Google Mobile Ads (AdMob) mediation to your Android and iOS builds. You keep using the Google Mobile Ads Unity API. The package brings in the native adapters, so you do not edit the exported Gradle or Xcode projects.

## Supported ad formats

| Format | Supported |
|---|---|
| Interstitial | ✓ |
| Rewarded | ✓ |
| Banner / MREC / Leaderboard / Adaptive banner | ✓ |

## Requirements

| Requirement | Version |
|---|---|
| Unity | 6000.3 (Unity 6.3 LTS) or later |
| Google Mobile Ads Unity plugin | 11.7.0 or later, with its iOS SDK installed through Swift Package Manager (the plugin's default) |
| External Dependency Manager | Unity's `com.unity.external-dependency-manager` 2.2.0 or later for iOS builds. Installed from OpenUPM, the Google Mobile Ads plugin brings 2.2.0 or later on Unity 6000.3.30f1 and later. Google's `.unitypackage` installs the version it pins (2.1.1 for plugin 11.7.0), so update it before building for iOS (see iOS setup) |
| Android | API 25 (Unity 6.3's minimum), with a main Gradle template (`Assets/Plugins/Android/mainTemplate.gradle`). The External Dependency Manager creates one if the project has none |
| iOS | iOS 15.0, and Xcode with Swift Package Manager |

CocoaPods is not supported. The Velocity Ads iOS adapter is published through Swift Package Manager only.

## Compatibility

Each package version pins exact native versions. The first three segments of the package version are the Velocity Ads SDK version. The fourth segment counts the Unity package releases for that SDK version.

| Unity package | Android adapter | iOS adapter | Velocity Ads SDK |
|---|---|---|---|
| 0.14.0.0 | 0.14.0.0 | 0.14.0.0 | 0.14.0 |

## Installation

Install the Google Mobile Ads Unity plugin first. Then add this package in **one** of the two ways below. Do not use both, because two copies of the package give duplicate assets.

### Option 1: `.unitypackage`

1. Download `VelocityAdsGmaAdapter-<version>.unitypackage` from the [Releases](https://github.com/velocityiodev/velocityads-unity-gma-adapter/releases) page.
2. In Unity, choose **Assets > Import Package > Custom Package…** and import the file.

The files are added under `Assets/VelocityAdsGmaAdapter/`.

### Option 2: Package Manager (git URL)

In **Window > Package Manager**, choose **+ > Install package from git URL…** and enter:

```
https://github.com/velocityiodev/velocityads-unity-gma-adapter.git?path=Assets/VelocityAdsGmaAdapter#0.14.0.0
```

Or add this line to `dependencies` in `Packages/manifest.json`:

```json
"io.velocity.ads.gma-adapter": "https://github.com/velocityiodev/velocityads-unity-gma-adapter.git?path=Assets/VelocityAdsGmaAdapter#0.14.0.0"
```

### Updating

Update the package the way you installed it:

- `.unitypackage`: import the new version's `.unitypackage`. It replaces the files under `Assets/VelocityAdsGmaAdapter/`.
- Git URL: change the version after `#` in the `io.velocity.ads.gma-adapter` line of `Packages/manifest.json`.

Then build as usual. On iOS you can export with **Append** over a project exported with an earlier version: the package sets the adapter's Swift package in the Xcode project to the new version.

### Android setup

No setup is needed. When you build, the External Dependency Manager adds `io.velocity:gma-mediation` to `Assets/Plugins/Android/mainTemplate.gradle`. If the project has no main Gradle template, it creates one first. To see the dependency before building, choose **Assets > External Dependency Manager > Android Resolver > Force Resolve**.

If the template still does not declare the adapter when the build starts, the build stops with a message that says what to do.

### iOS setup

1. In **Window > Package Manager**, check that **External Dependency Manager** is 2.2.0 or later, and update it if not. If you installed the Google Mobile Ads plugin from Google's `.unitypackage`, it installs an older version (2.1.1 for plugin 11.7.0). The plugin sets its own version again when you install a plugin update that needs a different one, so check again after each Google Mobile Ads update.
2. Open **Edit > Project Settings > External Dependency Manager > iOS Resolver** and check that **Swift Package Manager Integration** is on (the default). No pods are needed, so turn off **Podfile Generation**, set **Cocoapods Integration** to **None**, and turn off **Auto Install Cocoapod Tools in Editor**. With the defaults, the resolver runs CocoaPods on every iOS build, and the build fails on a Mac without CocoaPods.
3. Build for iOS.

When you build for iOS, the package does the following:

- It adds the Velocity Ads GMA adapter's Swift package to the `UnityFramework` target, next to Google Mobile Ads, at the exact version that the Unity package pins. The External Dependency Manager embeds the Velocity Ads SDK framework in the app.
- On an **Append** export over an earlier export, it sets every reference to the adapter's Swift package to the pinned version. The External Dependency Manager adds the package again on each export and leaves the older reference, and Xcode cannot resolve two versions of one package.
- It adds Velocity's ad network IDs to `Info.plist`, under `SKAdNetworkItems` and `AdNetworkIdentifiers`. IDs that are already there are kept and not added twice. See [SKAdNetwork](https://docs.velocity.io/ios/skadnetwork).
- It stops the build with a message if the External Dependency Manager is older than 2.2.0, or if the Xcode project does not reference the adapter, for example because Swift Package Manager Integration is off.

## AdMob setup

1. In the AdMob UI, go to **Mediation**, open the mediation group of each ad unit that Velocity Ads should fill, and choose **Add custom event** under **Waterfall ad sources**.
2. Set the fields:

   | Field | Value |
   |---|---|
   | Label | Velocity Ads (or any label) |
   | Class Name (Android ad units) | `io.velocityads.gma.VelocityAdsGmaAdapter` |
   | Class Name (iOS ad units) | `VelocityAdsGmaAdapter` |
   | Parameter | `{"appKey":"YOUR_VELOCITY_APP_KEY","adUnitId":"YOUR_VELOCITY_AD_UNIT_ID"}` |

3. In the parameter, `adUnitId` is the Velocity Ads ad unit ID for this placement, and `appKey` is your Velocity Ads app key. Include `appKey` on every mapping and use one app key per app.
4. For rewarded ad units, set the reward amount and type in the AdMob UI. The adapter delivers the reward that Google Mobile Ads is configured with.

The adapter initializes the Velocity Ads SDK when Google Mobile Ads initializes its adapters (`MobileAds.Initialize`). You do not call the Velocity Ads SDK yourself.

## Privacy

- **GDPR / TCF:** the Velocity Ads SDK reads the IAB TCF v2 consent signals that Google's User Messaging Platform, or any IAB-registered CMP, stores on the device. No extra call is needed.
- **COPPA:** the adapters forward `RequestConfiguration.AgeRestrictedTreatment` to the Velocity Ads SDK. `Child` is forwarded as child-directed, `Teen` as not child-directed, and an unspecified value is not forwarded.
- **US privacy:** Google Mobile Ads does not pass a "do not sell" signal to custom events, and this package has no C# API to set one.

## Troubleshooting

| Symptom | Fix |
|---|---|
| The Android build stops with "mainTemplate.gradle does not declare io.velocity:gma-mediation" | Turn on **Custom Main Gradle Template** in **Project Settings > Player > Android > Publishing Settings**, run **Force Resolve**, and check the Console for resolver errors. |
| The iOS build logs "Failed to install CocoaPods for the current user" or a `pod install` error | Set the iOS Resolver settings as in iOS setup: **Cocoapods Integration** to **None** and **Auto Install Cocoapod Tools in Editor** off. If the project also uses AppLovin MAX, adding Google Mobile Ads switches the project to Unity's External Dependency Manager, which resets these two settings to their defaults, so check them again after installing the plugin. |
| The iOS build stops with "iOS builds need Unity's External Dependency Manager … 2.2.0 or later" | Update **External Dependency Manager** in **Window > Package Manager**. Older versions do not embed the Velocity Ads SDK framework, so the app cannot launch. Google's `.unitypackage` installs an older version, on first import and again with plugin updates that need a different one. |
| The iOS build stops with "does not reference the Velocity Ads GMA adapter's Swift package" | Turn on **Swift Package Manager Integration** (see iOS setup), then check the Console for resolver errors. |
| Unity warns about duplicate assets or GUIDs | The package is installed twice. Keep either `Assets/VelocityAdsGmaAdapter/` or the Package Manager entry, not both. |
| Ad Inspector does not show Velocity Ads, or the `MobileAds.Initialize` status map does not list the adapter | Check the class names in the AdMob custom event. On Android, check that `io.velocity:gma-mediation` appears in `Assets/Plugins/Android/mainTemplate.gradle` after **Force Resolve**. |

## License

Apache License 2.0. See [LICENSE](LICENSE).
