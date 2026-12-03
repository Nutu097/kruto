using Unity.VisualScripting;
using UnityEngine;
using UnityEngine.AI;

public class NPCMover : MonoBehaviour
{
	private Transform _target;
	private float _speed = 1f;
	private Vector3 _startPosition;
	[SerializeField] private float _patrolRadius = 5f;
	[SerializeField] private NavMeshAgent _Agent;
	private Vector3 _targetPosition;
	public void moveTo()
	{
		if (_target != null && _Agent != null)
		{
			_Agent.SetDestination(_targetPosition);
			_Agent.speed = _speed;
		}
		else
		{
			_targetPosition = _startPosition;
			_Agent.SetDestination(_targetPosition);

		}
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
	public void Initialized(float f)
	{
		_speed = f;
		_startPosition = transform.position;
	}
}