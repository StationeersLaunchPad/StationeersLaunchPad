using System;
using System.Collections.Generic;
using System.Linq;
using Assets.Scripts;
using HarmonyLib;
using Newtonsoft.Json;
using StationeersLaunchPad.Loading;

namespace StationeersLaunchPad.Commands;

/// <summary>
///     Sub-command class to generate a diagnostics report, based off the Re-Volt RVDebug command
/// </summary>
public class SLPDebugCommand() : SubCommand("debug")
{
    /// <summary>
    ///     Container type for storing information about the patches applied to a target method
    /// </summary>
    [Serializable]
    public class PatchInfo
    {
        public string TargetMethod;
        public List<string> Patches = [];
    }

    /// <summary>
    ///     Container type for the debug report
    /// </summary>
    [Serializable]
    public class SLPDebugOutput
    {
        public string Time;
        public int PatchCount;
        public int ModCount;
        
        public List<string> LoadedMods = [];
        public List<PatchInfo> Patches = [];
    }

    public override string UsageDescription => "-- generates a debug report and stores it to the clipboard";

    protected override CommandStage LeafStage => CommandStage.Init;

    protected override bool RunLeaf(ReadOnlySpan<string> args, out string result)
    {
        var Out = new SLPDebugOutput
        {
            Time = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss")
        };

        // List loaded mods and load status
        ConsoleWindow.Print($"{ModLoader.LoadedMods.Count} loaded mods");
        Out.ModCount = ModLoader.LoadedMods.Count;
        Out.LoadedMods.AddRange(ModLoader.LoadedMods.Select(Mod => $"({(Mod.LoadedAssemblies ? "A" : "-")}{(Mod.LoadedAssets ? "A" : "-")}{(Mod.LoadedEntryPoints ? "E" : "-")}{(Mod.LoadFailed ? "F" : "-")}{(Mod.LoadFinished ? "F" : "-")}) {Mod.Info.Name} [WS: {Mod.Info.WorkshopHandle}]"));

        // List all harmony patches
        var PatchList = Harmony.GetAllPatchedMethods().ToArray();

        ConsoleWindow.Print($"Found {PatchList.Length} patches");
        foreach (var method in PatchList.OrderBy(x => $"{x.DeclaringType!.FullName}.{x.Name}"))
        {
            var PI = new PatchInfo
            {
                TargetMethod = $"{method.DeclaringType!.FullName}.{method.Name}"
            };
            Out.Patches.Add(PI);

            var patchInfo = Harmony.GetPatchInfo(method);

            if (patchInfo == null)
                continue;

            var patchType = "Prefix";
            PI.Patches.AddRange(patchInfo.Prefixes.Select(PatchDescriptor));

            patchType = "Postfix";
            PI.Patches.AddRange(patchInfo.Postfixes.Select(PatchDescriptor));

            patchType = "Transpiler";
            PI.Patches.AddRange(patchInfo.Transpilers.Select(PatchDescriptor));

            patchType = "Finalizer";
            PI.Patches.AddRange(patchInfo.Finalizers.Select(PatchDescriptor));

            patchType = "ILManipulator";
            PI.Patches.AddRange(patchInfo.ILManipulators.Select(PatchDescriptor));

            Out.PatchCount += PI.Patches.Count;
            
            continue;

            string PatchDescriptor(Patch patch) => $"{(patch.PatchMethod.ReturnParameter?.ParameterType == typeof(bool) ? "Prefix (Interrupting)" : patchType)}: {patch.PatchMethod.DeclaringType!.FullName}.{patch.PatchMethod.Name} ({patch.owner})";
        }

        GameManager.Clipboard = JsonConvert.SerializeObject(Out, Formatting.Indented);
        result = "SLP debug report has been copied to the system clipboard";
        return true;
    }
}