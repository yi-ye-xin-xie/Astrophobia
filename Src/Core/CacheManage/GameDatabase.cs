using System;
using System.Collections.Generic;
using Godot;

namespace Astrophobia.GameData;
public static class GameDatabase
{
    private static readonly Dictionary<StringName, Registry> Registries = [];

    public static void Register(StringName id, Registry registry, bool overwrite = false)
    {
        if (Registries.ContainsKey(id) && !overwrite) return;
        Registries[id] = registry;
    }

    public static Registry<T> GetRegistry<T>(StringName name)
    {
        if (!Registries.TryGetValue(name, out var registry))
            throw new KeyNotFoundException($"未注册的 Id: {name}");
        if(registry is not Registry<T> type)
            throw new InvalidCastException($"Id: {name} 不是 Registry<{typeof(T).Name}>，实际类型为 {registry.GetType().Name}");
        return type;
    }

    public static bool TryGetRegistry<T>(StringName name, out Registry<T> registry)
    {
        if (Registries.TryGetValue(name, out var raw) && raw is Registry<T> typed)
        {
            registry = typed;
            return true;
        }
        registry = null;
        return false;
    }
}
