using Godot;
using System;
using Astrophobia.BuffManage;

public partial class BuffBase
{
    public BuffManageBase Owen;
    public int stacks = 1;
    public int maxStacks = 100;
    public virtual void Update(double delta)
    {
    }
}
