using UnityEngine;

public class Enemy : NPCBAse
{
	//VORUYYY!!!!!!!!!!!!!!!!!
	protected override void OnTickAi(float deltaTime)
	{
		FindPlayer();
	}
	protected override void OnTickAnim(float deltaTime)
	{
		_Mover.moveTo();
	}
	protected override void OnTickPhisycs(float deltaTime)
	{

	}
	private void FindPlayer()
	{
		Collider[] Kit = Physics.OverlapSphere(transform.position, 10f);
		foreach (Collider col in Kit)
		{
			if (col.gameObject.TryGetComponent<MyplayerControl>(out MyplayerControl cont))
			{
				_Mover.GetDestionationPoint(cont.transform);
			}
			else
			{
				_Mover.GetDestionationPoint(null);
			}
		}
	}
}