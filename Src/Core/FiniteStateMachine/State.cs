using System;

namespace Astrophobia.Core.FiniteStateMachine;

//泛型状态基类:持有上下文与所属状态机,提供各生命周期钩子
public abstract class State<TContext>
{
	public TContext Context { get; set; } // 共享上下文

	public StateMachine<TContext> Owner { get; set; } // 所属状态机

	public virtual void Enter(Type? from) { } // 带来源状态的进入回调

	public virtual void Exit() { } // 退出状态时调用

	public virtual void Update(double delta) { } // 每帧更新

	public virtual void TrySwitch(double delta) { } // 每帧检测切换

	public virtual void PhysicsUpdate(double delta) { } // 每物理帧更新

}
