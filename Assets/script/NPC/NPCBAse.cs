using System;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.AI;

[RequireComponent(typeof(NavMeshAgent))]
public abstract class NPCBAse : MonoBehaviour
{
	public NPCType _Type { get; private set; }
	public NPCName _Name { get; private set; }
	public AIState _CurrentState { get; protected set; }

	[SerializeField] protected NPCMover _Mover;
	protected List<PotrulPoint> _points = new List<PotrulPoint>();
	protected int _currentPointIndex = -1;
	protected float _lifeRadius = 10f;
	protected float _SingleRadius = 1f;
	protected float _timer = 0f;
	protected float _lastPointTime = 0f;
	protected float _idleChance = 0.5f;
	private void Start()
	{
		_Mover.Initialized(5, _lifeRadius, 1);
	}
	public virtual void Initialize(NPSStats stats)
	{
		_Type = stats.Type;
		_Name = stats.Name;
		_Mover.Initialized(stats.Speed, _lifeRadius, 1f);
	}
	protected void ChangeState(AIState aIstate)
	{
	if (_CurrentState == aIstate)
		{
			return;
		}
		_CurrentState = aIstate;
	}
	private bool timer()
	{
	bool boolt = false;
		_lastPointTime -= Time.deltaTime;
		if (_lastPointTime >- _timer)
		{
			boolt = true;
			_lastPointTime = 0f;
		}
		return true;
		
		
	}
	protected abstract void OnTickAi(float deltaTime);
	protected abstract void OnTickPhisycs(float deltaTime);
	protected abstract void OnTickAnim(float deltaTime);
	private void Update()
	{
		OnTickAi(Time.deltaTime);
	}
	private void FixedUpdate()
	{
		OnTickPhisycs(Time.fixedDeltaTime);
	}
	private void LateUpdate()
	{
		OnTickAnim(Time.deltaTime);
	}
	
}
public enum AIState
{
	Idle,
	Patrol,
	Chase,
	Attack
}

