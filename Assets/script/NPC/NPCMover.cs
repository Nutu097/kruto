
using UnityEngine;
using UnityEngine.AI;

public class NPCMover : MonoBehaviour
{
	private Transform _target;
	private float _speed = 1f;
	public Vector3 _startPosition{ get; private set; }
	private float _patrolRadius = 5f;
	[SerializeField] private NavMeshAgent _Agent;
	private Vector3 _targetPosition;
	private float _acsileration;
	public void moveTo()
	{
		if (_target != null && _Agent != null)
		{
			_Agent.SetDestination(_targetPosition);
		
		}
		else
		{
			_targetPosition = _startPosition;
			_Agent.SetDestination(_targetPosition);

		}
	}
	public bool IsTargetReached()
	{
		if (_Agent.remainingDistance <= _Agent.stoppingDistance && !_Agent.pathPending)
		{
			return true;
		}
		return false;
	}
	public void GetDestionationPoint(Transform cord)
	{
		_target = cord;
		if (_target == null)
		{
			return;
		}

		_targetPosition = _target.position;
	}
	public void Initialized(float f, float g, float h)
	{
		_speed = f;
		_patrolRadius = g;
		_acsileration = h;
		_startPosition = transform.position;
		_Agent.speed = _speed;
		_Agent.acceleration = _acsileration;
		
	}
}