using System;
using Godot;
using System.Collections.Generic;

namespace Astrophobia.GameData
{
    public abstract class Registry {}

    public class Registry<T> : Registry
    {
        private readonly Dictionary<StringName, Func<T>> _factories = [];

        public void Register(StringName id, Func<T> factory, bool overwrite = false)
        {
            if (_factories.ContainsKey(id) && !overwrite) return;
            _factories[id] = factory;
        }


        public T Create(StringName id)
        {
            if (!_factories.TryGetValue(id, out var factory))
            {
                throw new KeyNotFoundException($"未注册的 Id: {id}");
            }
            return factory();
        }

        public bool TryCreate(StringName id, out T result)
        {
            if (_factories.TryGetValue(id, out var factory))
            {
                result = factory();
                return true;
            }
            result = default;
            return false;
        }
    }
}
