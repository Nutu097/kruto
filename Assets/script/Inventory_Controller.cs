
using NUnit.Framework;
using System.Collections.Generic;
using UnityEngine;

public class Inventory_Controller : MonoBehaviour
{
	[SerializeField] private List<inventoryCell> _inventoryCells = new List<inventoryCell>();
	[SerializeField] private GameObject _panel;
	public Event_Bus _eventBus { get; private set; }
	private void ROVno(UASubState state)
	{
	Debug.Log("ROVno");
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
		_eventBus = GameManager.Instance._eventBus;
		_eventBus.OnUiSubStateChanged += ROVno;
	}
	private void OnDisable()
	{
		_eventBus.OnUiSubStateChanged -= ROVno;
	}

	private void chtotoTam(bool T)
    {
    _panel.SetActive(T);
	}
	public void CollectCells()
	{
		_inventoryCells.Clear();
		if (_panel == null) return;
		_inventoryCells.AddRange(_panel.GetComponentsInChildren<inventoryCell>());
	}
}
