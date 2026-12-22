using UnityEngine;

public class Pause_Controll : MonoBehaviour
{
	[SerializeField] private GameObject _PausePanel;
	public Event_Bus _eventBus { get; private set; }
	private void Pausee (UASubState state)
	{
	Debug.Log("Pausee");
		if (state == UASubState.PAUSE)
		{
		
			TamChtoto(true);

		}
		else
		{
			TamChtoto(false);
		}
	}
	private void OnEnable()
	{
		_eventBus = GameManager.Instance._eventBus;
		_eventBus.OnUiSubStateChanged += Pausee;
	}
	private void OnDisable()
	{
		_eventBus.OnUiSubStateChanged -= Pausee;
	}

	private void TamChtoto(bool T)
	{
		_PausePanel.SetActive(T);
	}

}
