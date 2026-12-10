using System;
using System.Collections.Generic;
using UnityEditorInternal;
using UnityEngine;
using UnityEngine.AI;
//COPY!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!!
[RequireComponent(typeof(NavMeshAgent))]
public abstract class NPCBAse : MonoBehaviour
{
	public NPCType _Type { get; private set; }
	public NPCName _Name { get; private set; }
	public AIState _CurrentState { get; protected set; }

	[SerializeField] protected NPCMover _Mover;
	protected List<PotrulPoint> _points = new List<PotrulPoint>();
	protected int _currentPointIndex = -1;
	private void Start()
	{
		_Mover.Initialized(5f);
	}
	public virtual void Initialize(NPSStats stats)
	{
		_Type = stats.Type;
		_Name = stats.Name;
		_Mover.Initialized(stats.Speed);
	}
	protected void ChangeState(AIState aIstate)
	{
	if (_CurrentState == aIstate)
		{
			return;
		}
		_CurrentState = aIstate;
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

