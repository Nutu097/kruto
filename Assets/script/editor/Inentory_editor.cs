using UnityEditor;
using UnityEngine;
[CustomEditor(typeof(Inventory_Controller))] 
public class InventoryEditor : Editor 
{ 
public override void OnInspectorGUI() 

{ 
DrawDefaultInspector(); 

EditorGUILayout.Space(8); 

var controller = (Inventory_Controller)target;

if (GUILayout.Button("Collect Cells", GUILayout.Height(30)))

{ 
Undo.RecordObject(controller, "Collect Inventory Cells"); 
controller.CollectCells(); EditorUtility.SetDirty(controller);

} 
	} 
		}