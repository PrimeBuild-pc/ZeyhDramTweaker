# Changelog

## 1.6.0 (PrimeBuild fork, 2026-12-30)
- When the app runs as administrator with PawnIO installed, it reads the memory on its own at startup and fills in the chip, rank, number of sticks and speed. Options given on the command line and anything you change meanwhile are kept.
- Without administrator rights or the driver, the rank now comes from Windows when every stick reports the same value.
- A line under the memory chip field says whether the chip was read from the module, is an estimate or was not read yet, with a button to read it or to get PawnIO.
- A failed SPD read is no longer turned into data, and the hardware is not accessed while another program holds the lock.

## 1.5.0 (PrimeBuild fork, 2026-12-30)
- Twelve interface languages: added Spanish, German, French, Polish, Korean and Traditional Chinese.
- Windows set to Traditional Chinese no longer falls back to English.
- Changelog now in English.
- Links and images in the README inside the release zip now point to GitHub.
- Saving the image over a locked file, copying while another app holds the clipboard, or opening a blocked TestMem5 folder shows a message instead of closing the app.
- The Zen 3 limit message shows the real limit instead of "0 MT/s" for some memory chips.
- Voltages use a decimal point in every language, the text copied in Korean keeps its columns aligned, and a cut-off Russian text now fits.
- Screen readers get the names of pages, tabs, buttons and gauges.
- Updated CI actions.

## 1.4.0 (PrimeBuild fork, 2026-12-21)
- DDR5 EXPO and XMP 3.0 profile voltages are read from the right byte and with the right encoding (a 1.35 V kit used to show as 1.295 V or 1.34 V).
- DDR5 Manual shows where the values come from and only uses the SPD profile when all sticks are identical; incomplete profiles are rejected, and the 2DPC limit also applies to three sticks.
- The TestMem5 history keeps incomplete, passed, failed and stopped tests apart.
- Interface also in Italian, Russian, Simplified Chinese and Japanese.

## 1.3.0
- RAM latency test in ns (random blocks, like AIDA64, and the "full random" worst case), with a history to compare before and after.
- Tests page: latency and TestMem5 together; the TM5 history also reads tests from other TestMem5 folders.

## 1.2.0
- The layout adapts to small windows and wide screens; warnings in a single bar; empty state in Manual mode.
- Exported image includes date, processor, motherboard and memory.
- Consistent formatting of voltages and RTT.

## 1.1.0
- "This PC" column on every tab (BIOS via AMD AOD, SMU via PawnIO).
- TestMem5 included.
- New look.

## 1.0.0
- First version: calculator for Zen 1 to Zen 5, DDR4 and DDR5, reading of the SPD and the current timings.
