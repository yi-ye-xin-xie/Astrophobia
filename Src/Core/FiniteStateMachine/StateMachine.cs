using Godot;
using System;

namespace Astrophobia.Core.FiniteStateMachine;

public class StateMachine<TContext>
{
	public event Action<Type, Type> StateChanged; // 状态切换通知(from, to)
	private readonly TContext _context; // 共享上下文
	private State<TContext> _current; // 当前状态

	public StateMachine(TContext context)
	{
		_context = context;
	}

	public static StateMachine<TContext> Create<TInitial>(TContext context) where TInitial : State<TContext>, new()
	{
		var sm = new StateMachine<TContext>(context);
		sm.Change<TInitial>();
		return sm;
	}

	public void Change<TState>(Action<TState>? configure = null)
	    where TState : State<TContext>, new()
	{
		var from = _current;
		_current?.Exit(); // 退出当前状态
		var next = new TState { Context = _context, Owner = this };
		configure?.Invoke(next);                          // ① 关键插入点:状态配置
		_current = next;
		StateChanged?.Invoke(from?.GetType(), next.GetType()); // 通知切换
		next.Enter(from?.GetType()); // 进入新状态,并携带来源类型
	}

	public void Update(double delta) { _current.Update(delta); _current.TrySwitch(delta); }

	public void PhysicsUpdate(double delta) => _current.PhysicsUpdate(delta);
}
