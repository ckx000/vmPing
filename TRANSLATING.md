# Translating vmPing

Without a configuration file, vmPing uses the Windows UI language on each
launch if supported, otherwise English. With a configuration file, vmPing
uses the saved `UiLanguage` or English if the setting is missing or invalid.
Changes take effect on restart.
Missing translations fall back through the .NET resource hierarchy to English.

## Adding a language

1. Copy `vmPing/Properties/Strings.resx` to `Strings.<culture>.resx` in the
   same folder. Use a .NET culture name such as `fr-FR`. Include the new
   file in the project as an **Embedded Resource** with no custom tool.
2. Translate the values. Keep resource keys, format placeholders such as
   `{0}` and `{2:0.##}`, and keyboard access markers intact. Omit untranslated
   keys to inherit the English text.
3. Add the culture code and native display name to `Languages` in
   `Services/LocalizationManager.cs`.
4. Build, select the language in **Options → Language**, save and restart.
   Check the main window, tooltips and settings for clipping, then switch
   back to English.

For new UI text, add a key to the English file first. Run **Run Custom Tool**
on it in Visual Studio to regenerate `Strings.Designer.cs` with
`PublicResXFileCodeGenerator`. Use the generated property in C# or
`{x:Static}` in XAML. Keep stored values and control logic independent of
translated labels.

## Building on Windows

Use a Visual Studio Developer Command Prompt with the .NET Framework 4.7.2
targeting pack. From the repository root, run:

```bat
msbuild vmPing\vmPing.csproj /p:Configuration=Release
```

For the standard build, distribute the culture folders containing
`vmPing.resources.dll` alongside `vmPing.exe`. To embed the same satellites
in a standalone executable, run:

```bat
msbuild vmPing\vmPing.csproj /t:BuildPortable /p:Configuration=Release
```

Copy only `vmPing\bin\Release\portable\vmPing.exe` into an empty directory
to test the standalone build. This packaging option does not change where
vmPing looks for its configuration file.
