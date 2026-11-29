using DrakiaXYZ.BigBrain.Brains;
using EFT;
using System;
#if SPT5_IL2CPP
using Il2CppInterop.Runtime.Injection;
#endif

namespace DrakiaXYZ.BigBrain.Internal
{
    internal class CustomLogicWrapper : MoveNode<CoreActionResultParams>
    {
        private CustomLogic customLogic;

#if SPT5_IL2CPP
        public CustomLogicWrapper(IntPtr pointer) : base(pointer) { }

        public CustomLogicWrapper(Type logicType, BotOwner bot)
            : this(ClassInjector.DerivedConstructorPointer<CustomLogicWrapper>())
#else
        public CustomLogicWrapper(Type logicType, BotOwner bot) : base(bot)
#endif
        {
#if SPT5_IL2CPP
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<MoveNode<CoreActionResultParams>>(this, bot);
#endif
            customLogic = (CustomLogic)Activator.CreateInstance(logicType, new object[] { bot });
        }

        public override void UpdateNodeByBrain(CoreActionResultParams data)
        {
#if SPT5_IL2CPP
            customLogic.Update(data?.TryCast<NativeActionData>()?.Value);
#else
            customLogic.Update((CustomLayer.ActionData)data);
#endif
        }

        public void Start()
        {
            customLogic.Start();
        }

        public void Stop()
        {
            customLogic.Stop();
        }

        internal CustomLogic CustomLogic()
        {
            return customLogic;
        }
    }
}
