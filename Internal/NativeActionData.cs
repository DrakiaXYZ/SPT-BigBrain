#if SPT5_IL2CPP
using DrakiaXYZ.BigBrain.Brains;
using Il2CppInterop.Runtime.Injection;
using System;

namespace DrakiaXYZ.BigBrain.Internal
{
    // Keep a managed mod's ActionData in an injected object that can travel with the native decision.
    internal sealed class NativeActionData : CoreActionResultParams
    {
        internal readonly CustomLayer.ActionData Value;

        public NativeActionData(IntPtr pointer) : base(pointer) { }

        internal NativeActionData(CustomLayer.ActionData value)
            : this(ClassInjector.DerivedConstructorPointer<NativeActionData>())
        {
            ClassInjector.DerivedConstructorBody(this);
            ClassInjector.InvokeBaseConstructor<CoreActionResultParams>(this);
            Value = value;
        }
    }
}
#endif
