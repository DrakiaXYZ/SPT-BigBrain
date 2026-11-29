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
     * Patch the bot brain class lazy loader class so we can lazily load our custom logics
     **/
    internal class BotBrainCreateLogicNodePatch : ModulePatch
    {

        protected override MethodBase GetTargetMethod()
        {
            return AccessTools.GetDeclaredMethods(typeof(StandartBotBrain)).Single(x =>
            {
                var parms = x.GetParameters();
#if SPT5_IL2CPP
                return x.ReturnType == typeof(AICoreNode) && parms.Length == 1 &&
                    parms[0].ParameterType == typeof(BotLogicDecision) && parms[0].Name == "decision";
#else
                return (parms.Length == 1 && parms[0].ParameterType == typeof(BotLogicDecision) && parms[0].Name == "decision");
#endif
            });
        }

        [PatchPrefix]
#if SPT5_IL2CPP
        public static bool PatchPrefix(StandartBotBrain __instance, BotLogicDecision decision, ref AICoreNode __result)
#else
        public static bool PatchPrefix(StandartBotBrain __instance, BotLogicDecision decision, ref object __result)
#endif
        {
#if DEBUG
            try
            {
#endif

                int logicIndex = (int)decision;
                if (logicIndex >= BrainManager.START_LOGIC_ID)
                {
                    // Get the offset in the logic list
                    logicIndex -= BrainManager.START_LOGIC_ID;

                    Type logicType = BrainManager.Instance.CustomLogicList[logicIndex];
                    CustomLogicWrapper customLogicWrapper = new CustomLogicWrapper(logicType, __instance._owner);
                    __result = customLogicWrapper;
#if DEBUG
                    Logger.LogDebug($"Setting bot {__instance._owner.name} logic to {logicType.FullName}");
#endif

                    return false;
                }

                return true;

#if DEBUG
            }
            catch (Exception ex)
            {
                Logger.LogError(ex);
                throw ex;
            }
#endif
        }
    }
}
