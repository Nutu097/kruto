
using UnityEngine;

public class MyplayerControl : MonoBehaviour
{
	private Event_Bus _eventBus;
	private bool _isDead;

	[SerializeField] private PlayerAnimationController _animationController;
	[SerializeField] private PlayerCameraController _cameraController;
	[SerializeField] private PlayerMoveController _moveController;
	[SerializeField] private PlayerShootController _shootController;
	[SerializeField] private graund_detector _groundDetector;
	[SerializeField] private INTERACTOR _interactor;

	
	

	private void OnEnable()
	{
		_eventBus = GameManager.Instance._eventBus;

		_moveController.Initialize(_animationController);

		_eventBus.OnMovePressed += OnMoveInput;
		_eventBus.OnAttackPressed += OnAttackInput;
		_eventBus.OnShiftPressed += OnShiftInput;
		_eventBus.OnLookPressed += OnLookInput;
		_eventBus.OnSpacePressed += OnSpaceInput;
		_eventBus.OnInteractPressed += OnInteractInput;
		
	}

	private void OnDisable()
	{
		_eventBus.OnMovePressed -= OnMoveInput;
		_eventBus.OnAttackPressed -= OnAttackInput;
		_eventBus.OnShiftPressed -= OnShiftInput;
		_eventBus.OnLookPressed -= OnLookInput;
		_eventBus.OnSpacePressed -= OnSpaceInput;
		_eventBus.OnInteractPressed -= OnInteractInput;
	}

	private void OnMoveInput(Vector2 data)
	{
		if (_isDead) return;
		_moveController.GetMoveInput(data);
	}

	private void OnLookInput(Vector2 input)
	{
	if (_isDead) return;
		_cameraController.RotateCamera(input);
		_moveController.GetLookInput(input);
		
	}

	private void OnAttackInput(bool isPressed)
	{
		if (_isDead) return;
	}
	private void OnInteractInput()
	{
		if (_isDead) return;
		_interactor.GetInteractInput();
		Debug.Log("Interact input received in MyplayerControl");
	}
	private void OnShiftInput(bool isPressed)
	{
		if (_isDead) return;
		_moveController.GetShiftInput(isPressed);
	}

	private void OnSpaceInput()
	{
		if (_isDead) return;
		_moveController.GetSpaceInput();
	}
	private void TifayGraunded()
	{
		if (_isDead) return;
		bool isGrounded = _groundDetector.IsGrounded();
		_moveController.GetGraundInfo(isGrounded);
	}
	private void FixedUpdate()
	{
		TifayGraunded();
	}
}
