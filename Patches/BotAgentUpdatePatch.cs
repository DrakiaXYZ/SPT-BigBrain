#if SPT5_IL2CPP
using SPTushonka.Reflection.Patching;
#else
using SPT.Reflection.Patching;
#endif
using DrakiaXYZ.BigBrain.Internal;
using HarmonyLib;
using System;
using System.Collections;
using System.Reflection;

namespace DrakiaXYZ.BigBrain.Patches
{
    /**
     * Patch the bot agent update method so we can trigger a Start() method on custom logic actions
     **/
    internal class BotAgentUpdatePatch : ModulePatch
    {
        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.Method(typeof(AICoreAgent<BotLogicDecision>), "Update");
        }

        [PatchPrefix]
        public static bool PatchPrefix(AICoreAgent<BotLogicDecision> __instance)
        {
#if DEBUG
            try {
#endif
                // Update the brain, this is instead of method_10 in the original code
                __instance._strategy.ManualUpdate();

                // Call the brain update
                var result = __instance._strategy.Update(__instance._lastResult);
#if SPT5_IL2CPP
                if (result != null && result.HasValue)
#else
                if (result != null)
#endif
                {
                    var nextResult = result.Value;
                    // If an instance of our action doesn't exist in our dict, add it
                    BotLogicDecision action = nextResult.Action;
                    AICoreNode nodeInstance;
                    if (!__instance._nodesDictionary.TryGetValue(action, out nodeInstance))
                    {
#if SPT5_IL2CPP
                        nodeInstance = __instance._lazyGetter.Invoke(action);
#else
                        nodeInstance = __instance._lazyGetter(action);
#endif

                        if (nodeInstance != null)
                        {
                            __instance._nodesDictionary.Add(action, nodeInstance);
                        }
                    }

                    if (nodeInstance != null)
                    {
                        // If we're switching to a new action, call Start() on the new logic
                        if (__instance._lastResult.Action != nextResult.Action)
                        {
#if SPT5_IL2CPP
                            nodeInstance.TryCast<CustomLogicWrapper>()?.Start();
#else
                            (nodeInstance as CustomLogicWrapper)?.Start();
#endif
                        }

                        nodeInstance.UpdateNodeByMain(__instance._lastResult.Data);
                    }

                    __instance._lastResult = nextResult;
                }

                return false;

#if DEBUG
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                throw;
            }
#endif
        }
    }
}
