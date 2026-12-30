<div align="center">
  <img src="src/ZeyhDramTweaker/Assets/logo.png" alt="Zeyh DRAM Tweaker logo" width="128">
  <h1>Zeyh DRAM Tweaker (PrimeBuild fork)</h1>
  <p><strong>Free, open-source RAM timing and voltage calculator for AMD Ryzen, from Zen 1 to Zen 5, DDR4 and DDR5.</strong><br>It reads the memory in your PC, compares it with the recommended values and helps you test the result.</p>
  <p>
    <a href="https://github.com/PrimeBuild-pc/ZeyhDramTweaker/releases/latest"><img src="docs/download.svg" alt="Download ZeyhDramTweaker for Windows (latest release)" width="300" height="60"></a>
  </p>
  <p>
    <a href="https://github.com/PrimeBuild-pc/ZeyhDramTweaker/releases/latest"><img alt="Release" src="https://img.shields.io/github/v/release/PrimeBuild-pc/ZeyhDramTweaker?logo=github&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820"></a>
    <a href="https://github.com/PrimeBuild-pc/ZeyhDramTweaker/releases"><img alt="Total downloads" src="https://img.shields.io/github/downloads/PrimeBuild-pc/ZeyhDramTweaker/total?logo=github&amp;label=downloads&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820"></a>
    <a href="https://github.com/PrimeBuild-pc/ZeyhDramTweaker/actions/workflows/build.yml"><img alt="Build" src="https://img.shields.io/github/actions/workflow/status/PrimeBuild-pc/ZeyhDramTweaker/build.yml?branch=main&amp;logo=githubactions&amp;label=build&amp;style=flat-square&amp;labelColor=202020&amp;logoColor=ffc820"></a>
    <a href="https://github.com/PrimeBuild-pc/ZeyhDramTweaker/issues"><img alt="Open issues" src="https://img.shields.io/github/issues/PrimeBuild-pc/ZeyhDramTweaker?logo=github&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820"></a>
    <a href="https://discord.gg/FCKQz3yXA4"><img alt="Join the Prime Build Discord" src="https://img.shields.io/badge/Discord-Prime%20Build-5865F2?logo=discord&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820"></a>
  </p>
  <p>
    <img alt="Windows 10 and 11" src="https://img.shields.io/badge/Windows-10%20%7C%2011-0078D4?logo=windows&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820">
    <img alt=".NET 9" src="https://img.shields.io/badge/.NET-9-512BD4?logo=dotnet&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820">
    <a href="#languages"><img alt="Twelve interface languages" src="https://img.shields.io/badge/UI%20languages-12-5B5FC7?logo=googletranslate&amp;style=flat-square&amp;labelColor=202020&amp;color=ffc820&amp;logoColor=ffc820"></a>
    <a href="LICENSE"><img alt="GPL v3 license" src="https://img.shields.io/badge/license-GPLv3-2ea44f?style=flat-square&labelColor=202020&color=ffc820"></a>
  </p>
  <p><a href="#download">Download</a> · <a href="#features">Features</a> · <a href="#how-to-use-it">How to use it</a> · <a href="#screenshots">Screenshots</a> · <a href="#faq">FAQ</a> · <a href="#build-from-source">Build</a> · <a href="#credits">Credits</a></p>
  <p><a href="README.pt-BR.md">Leia em português</a></p>
  <a href="docs/screenshots/calculator-en.png"><img src="docs/screenshots/calculator-en.png" alt="Calculator page with recommended DDR5-6000 timings and voltages for a Ryzen 9000" width="900"></a>
</div>

> [!NOTE]
> **Unofficial fork.** Modified by [PrimeBuild](https://github.com/PrimeBuild-pc) since 2026-12-21, based on version 1.3.0 of [zeyhcrazy/ZeyhDramTweaker](https://github.com/zeyhcrazy/ZeyhDramTweaker) by Zeyh Tweaks. Please report problems with this version [here](https://github.com/PrimeBuild-pc/ZeyhDramTweaker/issues), not to the original author.

> [!WARNING]
> Changing timings and voltages is at your own risk. The values are a starting point: results depend on your memory, motherboard and processor, so always test stability. **DDR5 is beta**: reading the SPD and current timings was checked on a Ryzen 7 9700X, but the recommended DDR5 values have not been validated on real AM5 hardware.

## What this fork changes

- **Automatic memory detection.** Chip, rank, number of sticks and speed are filled in at startup, and the app says when the chip is only an estimate.
- **Correct DDR5 profile voltages.** EXPO and XMP 3.0 voltages are now decoded correctly; a 1.35 V kit used to show as 1.295 V or 1.34 V.
- **Safer DDR5 Manual mode.** It shows where each value comes from, uses the SPD profile only when all sticks are identical and rejects incomplete profiles.
- **Clearer TestMem5 history.** Passed, failed, stopped and incomplete runs are kept apart.
- **Ten more languages:** Italian, Russian, Simplified Chinese, Japanese, Spanish, German, French, Polish, Korean and Traditional Chinese.

The full list is in the [changelog](CHANGELOG.md).

## Download

1. Get the latest `.zip` from **[Releases](https://github.com/PrimeBuild-pc/ZeyhDramTweaker/releases/latest)**.
2. Extract it and run `ZeyhDramTweaker.exe`. There is no installer, and .NET is included.

| To use | You need |
|---|---|
| Calculator and latency test | Windows 10 or 11, 64-bit |
| Reading this PC's memory | An AMD Ryzen processor, the free signed [PawnIO](https://pawnio.eu) driver and administrator rights |
| TestMem5 | Administrator rights |

## Features

- **Timings and voltages** for Ryzen 1000 to 9000 on AM4 and AM5, with SAFE and FAST presets.
- **Memory reading:** the chip on each stick, the XMP/EXPO profiles stored in the SPD and the timings running now.
- **Side-by-side comparison:** the "This PC" column puts your current values next to the recommended ones, with arrows for tighter or looser.
- **Voltages with a start and a limit:** where to begin and how far to go if a test fails, calibrated on factory G.Skill kits.
- **RAM latency in ns:** block-random reads like AIDA64, plus the full-random worst case, with a history for before and after.
- **TestMem5 included,** with configs by anta777, 1usmus, LMHz and Serj. Results show up in the app.
- **Easy to share:** copy the values as text or save every table as an image.

## How to use it

1. With PawnIO installed and the app running as administrator, your memory is read at startup. Otherwise open **Memory** and click **Read memory from PC**. Without the driver, pick your processor and memory chip by hand in **Calculate**, or import a Thaiphoon Burner HTML report.
2. Measure the latency in **Test**, so you have a "before" value.
3. In **Calculate**, choose a profile and start with **SAFE**.
4. Enter the values in the BIOS, using the suggested starting voltage. The app does not change them for you.
5. Run **TestMem5** to the end. If it finds errors, raise the memory voltage by 0.01 V at a time, never above the maximum shown, or loosen tCL, tRCD or tRFC by one step. Then test again.
6. Measure the latency again and compare.

## Screenshots

| Voltages, DDR5 | Memory page, DDR4 |
|---|---|
| <a href="docs/screenshots/voltages-en.png"><img src="docs/screenshots/voltages-en.png" alt="Voltages tab with minimum, recommended and maximum values, and similar factory kits" width="440"></a> | <a href="docs/screenshots/memory-en.png"><img src="docs/screenshots/memory-en.png" alt="Memory page with the detected sticks, their XMP profile and the timings running now" width="440"></a> |

## FAQ

**Why does Windows SmartScreen show a warning?**<br>
The executable is not code-signed. Each release is built by [GitHub Actions](https://github.com/PrimeBuild-pc/ZeyhDramTweaker/actions) from this repository and comes with a `.sha256` file. To check your download, compare it with the output of:

```powershell
Get-FileHash .\ZeyhDramTweaker-*.zip -Algorithm SHA256
```

**Does it work with Intel processors?**<br>
You can open the calculator on any PC, but the recommendations and memory reading are for AMD Ryzen only.

<a id="languages"></a>**Which languages are available?**<br>
English, Portuguese, Italian, Russian, Simplified Chinese, Japanese, Spanish, German, French, Polish, Korean and Traditional Chinese. The app follows the Windows display language when it is supported and uses English otherwise. Change it in **Settings**, or start the app with `--lang en`, `pt`, `it`, `ru`, `zh-Hans`, `ja`, `es`, `de`, `fr`, `pl`, `ko` or `zh-Hant`. Translation corrections are welcome through [Issues](https://github.com/PrimeBuild-pc/ZeyhDramTweaker/issues).

## Build from source

You need the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0).

```powershell
dotnet build ZeyhDramTweaker.sln -c Release
dotnet run --project tests/ZeyhDramTweaker.Verify -c Release
```

To create the single-file executable:

```powershell
dotnet publish src/ZeyhDramTweaker -c Release -r win-x64 --self-contained true -p:PublishSingleFile=true -p:IncludeNativeLibrariesForSelfExtract=true -p:EnableCompressionInSingleFile=true -o publish
```

`Verify` checks the app's rules. Its comparison with the original 1.7.3 calculator is skipped, because the recorded runs it needs are not in this repository.

## Credits

- **[Zeyh Tweaks](https://github.com/zeyhcrazy/ZeyhDramTweaker):** the original Zeyh DRAM Tweaker.
- **Ryzen DRAM Calculator 1.7.3 by 1usmus:** the DDR4 tables and the Manual formula reproduce its behaviour through reverse engineering. No original code is included. Zen 3, DDR5, voltages, memory reading, latency and the interface are new.
- **TestMem5 by Serj** (freeware), with the configs listed above, distributed unchanged.
- **PawnIO by namazso:** the AMDFamily17, SmbusPIIX4 and RyzenSMU modules are LGPL-2.1.

Details are in [THIRD-PARTY.txt](src/ZeyhDramTweaker.Core/Data/THIRD-PARTY.txt).

## License

[GPL-3.0](LICENSE). You can use, study, modify and redistribute it, as long as redistributed versions stay open source and keep the credits.
