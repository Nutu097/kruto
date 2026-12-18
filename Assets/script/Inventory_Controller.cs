using UnityEngine;

public class Inventory_Controller : MonoBehaviour
{
    [SerializeField] private GameObject _panel;
	public Event_Bus _eventBus { get; private set; }
	private void ROVno(UASubState state)
	{
	if (state == UASubState.INVENTORY)
		{
			chtotoTam(true);
		}
		else
		{
			chtotoTam(false);
		}
	}
	private void OnEnable()
	{
	_eventBus.OnUiSubStateChanged += ROVno;
	}

	private void chtotoTam(bool T)
    {
    _panel.SetActive(T);
	}
}
