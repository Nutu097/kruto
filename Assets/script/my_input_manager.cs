using System;
using UnityEngine;
using static UnityEngine.InputSystem.InputAction;

public class my_input_manger : MonoBehaviour
{
	public static event Action OnSpacePressed;
	private bool isshutfalkse = false;
	private Event_Bus _eventBus;
	public static event Action<Vector2> OnLookPressed;
	

	public static event Action<bool> OnShiftPressed;

	public static event Action<bool> OnAttackPressed;

	public void Initialized(Event_Bus B)
	{
		_eventBus = B;
	}
	public void OnSacePresde(CallbackContext input)
	{
		if (input.performed)
		{
			_eventBus?.OnSpaceTrigger();
		}
	}
	public void OnMoveCallback(CallbackContext input)
	{

		Vector2 move = input.ReadValue<Vector2>();
		_eventBus?.TriggerMove(move);


	}
	public void OnInteractCallback(CallbackContext input)
	{
		
		if (input.started) _eventBus.OnInteractTrigger();
	}

	public void OnAttackCallback(CallbackContext input)
	{

		if (input.started)
		{
			OnAttackPressed?.Invoke(true);
			//Debug.Log("Attack button pressed");
		}
		else if (input.canceled)
		{
			OnAttackPressed?.Invoke(false);
		}
	}

	public void OnLook(CallbackContext input)
	{
		
			Vector2 look = input.ReadValue<Vector2>();
			_eventBus?.OnLookTrigger(look);
	}
	public void OnNext(CallbackContext input)
	{

	}
	
	public void OnCrouch(CallbackContext input)
	{

	}
	public void OnPrevious(CallbackContext input)
	{

	}

	public void OnShiftPrse(CallbackContext input)
	{
		if (input.started)

		{
			OnShiftPressed?.Invoke(true);
			
		}

		else if (input.canceled)

		{
			OnShiftPressed?.Invoke(false);
			
		}
	}
	public void OnInventoryPressed(CallbackContext input)
	{
		if (input.started)
		{
			_eventBus?.oninventoryTrigger();
			
		}
	}
	public void OnPausePressed(CallbackContext input)
	{
		if (input.started)
		{
			_eventBus?.OnPauseTrigger();
			
		}
	}

}
