# BigBrain on SPT 5

The IL2CPP project targets the SPT 5.0 BE client for EFT 1.3.5.1.48982. Use .NET 10 and a matching SPT installation with its generated interop assemblies. Set the PowerShell environment variable `SPT_ROOT` to the absolute path of that installation. From the repository root, run:

```powershell
dotnet build SPT5/DrakiaXYZ-BigBrain.SPT5.csproj -c Release "-p:Spt5GameDir=$env:SPT_ROOT" -p:Spt5EftBuild=48982
dotnet run --project SPT5/Tests/VersionContract.csproj -c Release "-p:BepInExCorePath=$env:SPT_ROOT/BepInEx/core"
```

The build writes `SPT5/bin/Release/net10.0/DrakiaXYZ-BigBrain.dll`. The build number is embedded in the plugin. Startup checks it against the EFT executable before registering bot layers. A different executable build needs its own compatibility check against the corresponding interop assemblies.

The test exercises matching and mismatched executable versions. A development build registered the custom layer and logic types in a Ground Zero raid with SAIN. The public active-layer and active-logic accessors have also been adapted for native proxy objects. The final accessor changes have been compiled; the two return values have not been inspected in a running raid.
