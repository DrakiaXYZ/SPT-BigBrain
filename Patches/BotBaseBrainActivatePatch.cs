#if SPT5_IL2CPP
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using DrakiaXYZ.BigBrain.Brains;
using DrakiaXYZ.BigBrain.Internal;
using EFT;
using HarmonyLib;
using System;
using System.Linq;
using System.Reflection;

namespace DrakiaXYZ.BigBrain.Patches
{
    /**
     * Patch the base brain activate method so we can inject our custom brain layers
     **/
    internal class BotBaseBrainActivatePatch : ModulePatch
    {
#if SPT5_IL2CPP
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.DeclaredMethod(typeof(AICoreStrategy<BotLogicDecision>),
                nameof(AICoreStrategy<BotLogicDecision>.Activate), new[] { typeof(AICoreAgentBase) });
        }

        [PatchPrefix]
        public static void PatchPrefix(AICoreStrategy<BotLogicDecision> __instance)
        {
            var brain = __instance.TryCast<BaseBrain>();
            var owner = brain?._owner;
            if (owner == null)
                return;

            foreach (var layerInfo in BrainManager.Instance.CustomLayers.Values)
            {
                try
                {
                    if (!layerInfo.AffectsBot(owner))
                        continue;

                    var layer = new CustomLayerWrapper(layerInfo.customLayerType, owner, layerInfo.customLayerPriority);
                    if (!brain.TryAddLayer(layerInfo.customLayerId, layer, true))
                        Logger.LogWarning($"Could not add BigBrain layer {layerInfo.customLayerType.FullName} to {owner.name}");
                }
                catch (Exception error)
                {
                    Logger.LogError($"Could not add BigBrain layer {layerInfo.customLayerType.FullName}: {error}");
                }
            }
        }
#else
        private static FieldInfo _botOwnerField;
        private static MethodInfo _addLayerMethod;
        protected override MethodBase GetTargetMethod()
        {
            Type baseBrainType = typeof(BaseBrain);
            Type aiCoreStrategyType = baseBrainType.BaseType;

            _botOwnerField = AccessTools.GetDeclaredFields(baseBrainType).Single(x => x.FieldType == typeof(BotOwner));
            _addLayerMethod = AccessTools.GetDeclaredMethods(aiCoreStrategyType).Single(x =>
            {
                var parms = x.GetParameters();
                return (parms.Length == 3 && parms[0].Name == "index" && parms[1].Name == "layer");
            });

            return AccessTools.Method(aiCoreStrategyType, "Activate");
        }

        [PatchPrefix]
        public static void PatchPrefix(object __instance)
        {
            try
            {
                BaseBrain botBrain = __instance as BaseBrain;
                BotOwner botOwner = (BotOwner)_botOwnerField.GetValue(botBrain);

                foreach (BrainManager.LayerInfo layerInfo in BrainManager.Instance.CustomLayers.Values)
                {
                    if (!layerInfo.AffectsBot(botOwner))
                    {
                        continue;
                    }

                    CustomLayerWrapper customLayerWrapper = new CustomLayerWrapper(layerInfo.customLayerType, botOwner, layerInfo.customLayerPriority);
#if DEBUG
                    Logger.LogDebug($"  Injecting {customLayerWrapper.Name()}({layerInfo.customLayerId}) with priority {layerInfo.customLayerPriority}");
#endif
                    _addLayerMethod.Invoke(botBrain, new object[] { layerInfo.customLayerId, customLayerWrapper, true });
                }
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
            }
        }
#endif
    }
}
