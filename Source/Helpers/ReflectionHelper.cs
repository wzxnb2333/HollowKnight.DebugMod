using System;
using System.Reflection;

namespace DebugMod
{
    internal static class ReflectionHelper
    {
        private const BindingFlags InstanceFlags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
        private const BindingFlags StaticFlags = BindingFlags.Static | BindingFlags.Public | BindingFlags.NonPublic;

        internal static TField GetField<TObject, TField>(TObject target, string name)
        {
            FieldInfo field = typeof(TObject).GetField(name, InstanceFlags);
            if (field == null) throw new MissingFieldException(typeof(TObject).FullName, name);
            return (TField)field.GetValue(target);
        }

        internal static TField GetField<TField>(Type type, string name)
        {
            FieldInfo field = type.GetField(name, StaticFlags);
            if (field == null) throw new MissingFieldException(type.FullName, name);
            return (TField)field.GetValue(null);
        }

        internal static void SetField<TObject, TField>(TObject target, string name, TField value)
        {
            FieldInfo field = typeof(TObject).GetField(name, InstanceFlags);
            if (field == null) throw new MissingFieldException(typeof(TObject).FullName, name);
            field.SetValue(target, value);
        }

        internal static void SetField<TField>(Type type, string name, TField value)
        {
            FieldInfo field = type.GetField(name, StaticFlags);
            if (field == null) throw new MissingFieldException(type.FullName, name);
            field.SetValue(null, value);
        }

        internal static void CallMethod(object target, string name, params object[] arguments)
        {
            Type type = target as Type ?? target.GetType();
            Type[] argumentTypes = new Type[arguments.Length];
            for (int i = 0; i < arguments.Length; i++)
            {
                argumentTypes[i] = arguments[i].GetType();
            }

            bool isStatic = target is Type;
            MethodInfo method = type.GetMethod(name, isStatic ? StaticFlags : InstanceFlags, null, argumentTypes, null);
            if (method == null) throw new MissingMethodException(type.FullName, name);
            method.Invoke(isStatic ? null : target, arguments);
        }
    }
}
