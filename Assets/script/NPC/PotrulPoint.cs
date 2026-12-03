using UnityEngine;

public class PotrulPoint : MonoBehaviour
{
 #if UNITY_EDITOR 

	private void OnDrawGizmos()
	{
		Gizmos.color = Color.blue;
		Gizmos.DrawSphere(transform.position, 0.2f);
	}
#endif










































}
