using UnityEngine;
using UnityEngine.UI;

public class ManagerUi : MonoBehaviour
{
	public Event_Bus _eventBus { get; private set; }
	
	public UiState _currentUiState { get; private set; } = UiState.SYSTEM;
	public UASubState _currentSubUiState { get; private set; } = UASubState.GAMEPLAY;

	public void Init(Event_Bus eventBus)
	{
		_eventBus = eventBus;
		_eventBus.OnButtonClick += GetButtonTypes;
		_eventBus.OnGameStateChanged += OnGameStateChanged;
		_eventBus.OnInventaryPressed += OnInventoryRequest;
		_eventBus.OnPausePressed += OnPauseRequest;
	}
	
	private void OnGameStateChanged(GameState newState)
	{
		switch (newState)
		{
			case GameState.GAME:
			UiChangeRequest(UiState.GAME);
				break;
			case GameState.MENU:
			UiChangeRequest(UiState.MENU);
				break;
			case GameState.LOADING:
				UiChangeRequest(UiState.LOADING);
				break;
		}
	}
	private void  UiSubChangeRequest(UASubState newState)
	{
	Debug.Log("UiSubChangeRequest");
		if (_currentUiState != UiState.GAME) return;
		/*switch (newState)
		{
			case UiState.GAME:
			UiChangeRequest(UiState.GAME);
				break;
			case UiState.MENU:
				UiChangeRequest(UiState.MENU);
				break;
			case UiState.LOADING:
				UiChangeRequest(UiState.LOADING); 
				break;
		}*/
		
		_currentSubUiState = newState;
		_eventBus.OnUiSubStateChangeTrigger(newState);
	}
	private void UiChangeRequest(UiState newState)
	{
		if (_currentUiState == newState) return;
		switch (newState)
		{
			case UiState.GAME:
				break;
			case UiState.MENU:
				break;
			case UiState.SYSTEM:
				break;
			case UiState.LOADING:
				break;
			
		}
		_currentUiState = newState;
		_eventBus.OnUiStateChangeTrigger(newState);
	}
	private void OnPauseRequest()
	{
	
		if (_currentSubUiState == UASubState.GAMEPLAY)
		{
		
			UiSubChangeRequest(UASubState.PAUSE);
		}
		else if (_currentSubUiState == UASubState.PAUSE)
		{
			UiSubChangeRequest(UASubState.GAMEPLAY);
		}
	}
	private void OnInventoryRequest()
	{
		if (_currentSubUiState == UASubState.GAMEPLAY)
		{
			UiSubChangeRequest(UASubState.INVENTORY);
		}
		else if (_currentSubUiState == UASubState.INVENTORY)
		{
			UiSubChangeRequest(UASubState.GAMEPLAY);
		}
	}
	private void GetButtonTypes(ButtonType buttonType)
	{
	GameState state = GameManager.Instance.currentGameState;
		switch (buttonType)
		{
			case ButtonType.GAME:
			if (state == GameState.MENU)
			{
			_eventBus.OnGameChangeRequestTrigger(GameState.GAME);
				}
				break;
			case ButtonType.MENU:
				break;
			case ButtonType.SETTINGS:
			UiChangeRequest(UiState.SYSTEM); 
				break;
		}
	}
	
}
public enum UiState
{
	SYSTEM = 0,
	GAME = 1,
	MENU = 2,
	LOADING = 3,
}

public enum  UASubState
{
	GAMEPLAY = 0,
	INVENTORY = 1,
	PAUSE = 2,
}