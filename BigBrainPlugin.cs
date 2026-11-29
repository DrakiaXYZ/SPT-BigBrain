using BepInEx;
using DrakiaXYZ.BigBrain.Patches;
using DrakiaXYZ.BigBrain.VersionChecker;
using System;
using BepInEx.Configuration;
using BepInEx.Logging;
#if SPT5_IL2CPP
using BepInEx.Unity.IL2CPP;
using DrakiaXYZ.BigBrain.Internal;
using Il2CppInterop.Runtime.Injection;
#endif

namespace DrakiaXYZ.BigBrain
{
    [BepInPlugin("xyz.drakia.bigbrain", BigBrainPlugin.PluginName, BigBrainPlugin.PluginVersion)]
#if SPT5_IL2CPP
    [BepInDependency("com.sptushonka.core", "5.0.0")]
#elif !DEBUG
    [BepInDependency("com.SPT.core", "4.1.0")]
#endif
#if SPT5_IL2CPP
    internal class BigBrainPlugin : BasePlugin
#else
    internal class BigBrainPlugin : BaseUnityPlugin
#endif
    {
        private const string PluginName = "DrakiaXYZ-BigBrain";
        private const string PluginVersion = "1.5.0";

        // This needs to be initialized because other mods could interact with BrainManager before this plugin has loaded
        internal static ManualLogSource BigBrainLogger { get; private set; } = new ManualLogSource(PluginName);

#if SPT5_IL2CPP
        public override void Load() => Initialize(Log, null);
#else
        public void Awake() => Initialize(Logger, Config);
#endif

        private void Initialize(ManualLogSource logger, ConfigFile config)
        {
            logger.LogInfo($"Loading: {PluginName}");
            BigBrainLogger = logger;

            if (!TarkovVersion.CheckEftVersion(logger, PluginName, PluginVersion, config))
            {
                throw new Exception($"Invalid EFT Version");
            }

            try
            {
#if SPT5_IL2CPP
                ClassInjector.RegisterTypeInIl2Cpp<NativeActionData>();
                ClassInjector.RegisterTypeInIl2Cpp<CustomLayerWrapper>();
                ClassInjector.RegisterTypeInIl2Cpp<CustomLogicWrapper>();
#endif
                new BotBaseBrainActivatePatch().Enable();
                new BotBrainCreateLogicNodePatch().Enable();

                new BotBaseBrainUpdatePatch().Enable();
                new BotAgentUpdatePatch().Enable();

                new BotBaseBrainActivateLayerPatch().Enable();

                new BotStandartBotBrainActivatePatch().Enable();
            }
            catch (Exception ex)
            {
                logger.LogError($"{GetType().Name}: {ex}");
                throw;
            }

            logger.LogInfo($"Completed: {PluginName}");
        }
    }
}
