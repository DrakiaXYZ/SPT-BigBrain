using System;
using System.Reflection;
using BepInEx;
using BepInEx.Logging;
using DrakiaXYZ.BigBrain.VersionChecker;

var logger = new ManualLogSource("BigBrain version contract test");

if (TarkovVersion.BuildVersion != 48982)
{
    throw new InvalidOperationException("The expected EFT build was not embedded in the assembly.");
}

Paths.SetExecutablePath(Assembly.GetExecutingAssembly().Location);
if (!TarkovVersion.CheckEftVersion(logger, "BigBrain", "1.5.0"))
{
    throw new InvalidOperationException("The executable version guard rejected the matching test assembly.");
}

Paths.SetExecutablePath(typeof(Paths).Assembly.Location);
if (TarkovVersion.CheckEftVersion(logger, "BigBrain", "1.5.0"))
{
    throw new InvalidOperationException("The executable version guard accepted a mismatched assembly.");
}

Console.WriteLine("Embedded build, version match, and version mismatch checks passed.");
