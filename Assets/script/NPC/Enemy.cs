using NUnit.Framework;
using System.Collections.Generic;
using Unity.VisualScripting;
using UnityEngine;

public class Enemy : NPCBAse
{

	protected override void OnTickAi(float deltaTime)
	{
		FindPlayer();
		
		switch (_CurrentState)
		{
			case AIState.Idle:
				FindPointOfInterest();
				break;
			case AIState.Patrol:
				CheackPatrol();
				break;
			case AIState.Chase:
				break;
			case AIState.Attack:
				break;
			default:
				break;
		}

	}

	private void CheackPatrol()
	{ 
	if (_Mover.IsTargetReached())
		{
			if (_currentPointIndex != -1)
			{
				_points.RemoveAt(_currentPointIndex);
			}
			//встановити  індекс 

			//ChangeState(AIState.Idle);
		}

	}
	private void FindPointOfInterest() 
	{
		Collider[] collider = Physics.OverlapSphere(_Mover._startPosition, 10f);
		foreach (Collider col in collider)

		{
			if (col.gameObject.TryGetComponent<PotrulPoint>(out PotrulPoint point))
			{
				_points.Add(point);
			}
			
			
		}
		if (ONCheckNumberOfPoint())
		{
		ChangeState(AIState.Patrol);
		}
		

	}
	private bool ONCheckNumberOfPoint()
	{
		return _points.Count > 0;

	}
	protected override void OnTickAnim(float deltaTime)
	{
		
	}
	protected override void OnTickPhisycs(float deltaTime)
	{
		_Mover.moveTo();
	}
	private void FindPlayer()
	{
		Collider[] Kit = Physics.OverlapSphere(transform.position, 10f);
		foreach (Collider col in Kit)
		{
			if (col.gameObject.TryGetComponent<MyplayerControl>(out MyplayerControl cont))
			{
				_Mover.GetDestionationPoint(cont.transform);
				ChangeState(AIState.Chase);
			}
			else
			{
				_Mover.GetDestionationPoint(null);
				ChangeState(AIState.Idle);
			}
		}
	}
}