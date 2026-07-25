namespace Rezin.Reflection;

/// <summary>
/// Base class for objects that want to expose their dynamic (most-derived)
/// type through RTTI even when only a base-class reference is held
/// (mirrors ezReflectedClass::GetDynamicRTTI()).
/// </summary>
[Reflected]
public abstract class ReflectedObject
{
    public RttiType GetDynamicRtti() => RttiRegistry.GetOrRegisterType(GetType());
}
