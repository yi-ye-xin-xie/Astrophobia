using System.Collections.Generic;
using Godot;
using Astrophobia.GameData;

namespace Astrophobia.BuffManage;
public abstract partial class BuffManageBase : Node
{
    public abstract void AddBuff(StringName buff);
    public abstract void RemoveBuff(StringName buff, int stacks);
}
public partial class BuffManage<TContext> : BuffManageBase
{
    private readonly Dictionary<StringName,BuffBase> _activeBuffs = [];
    private readonly  List<StringName> _pendingAddBuffs = [];
    private readonly Dictionary<StringName, int> RemoveBuffs = [];
    private bool _IsUpdating;
    
    private Registry<BuffBase> Buffs;
    public TContext Context { get; set; }

    public override void _Ready()
    {
        Buffs = GameDatabase.GetRegistry<BuffBase>("Buffs");
    }
    public override void AddBuff(StringName buff)
    {
        _pendingAddBuffs.Add(buff);
    }

    public override void RemoveBuff(StringName buff, int stacks)
    {
        RemoveBuffs.TryGetValue(buff, out int cur);
        RemoveBuffs[buff] = cur + stacks;
    }

    public bool HasBuff(StringName buff)
    {
        return _activeBuffs.ContainsKey(buff);
    }
    
    public override void _Process(double delta)
    {
        foreach (var buff in _activeBuffs.Values)
        {
            buff.Update(delta);
        }
        for (int i = _pendingAddBuffs.Count - 1; i >= 0; i--)
        {
            StringName buff = _pendingAddBuffs[i];
            if (!_activeBuffs.ContainsKey(buff))
            {
                if (!Buffs.TryCreate(buff, out BuffBase buffBase)) continue;
                buffBase.Owen = this;
                _activeBuffs.Add(buff, buffBase);
                _pendingAddBuffs.RemoveAt(i);
            }
            else
            {
                _activeBuffs[buff].stacks++;
                _pendingAddBuffs.RemoveAt(i);
            }
        }
        foreach (var Remove in RemoveBuffs)
        {
            if(_activeBuffs.TryGetValue(Remove.Key,out BuffBase buff))
                buff.stacks -= Remove.Value;
        }
        
        RemoveBuffs.Clear();
        
        List < StringName > pendingRemovList = [];
        foreach (var buff in _activeBuffs)
        {
            if (buff.Value.stacks <= 0)
            {
                pendingRemovList.Add(buff.Key);
            }
        }

        foreach (var Remov in pendingRemovList)
        {
            _activeBuffs.Remove(Remov);
        }
    }
}
