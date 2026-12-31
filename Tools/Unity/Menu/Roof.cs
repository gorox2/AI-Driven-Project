using UnityEngine;
using UnityEditor;
using UnityEditor.SceneManagement;
using System.Linq;
var scene = UnityEngine.SceneManagement.SceneManager.GetActiveScene();
if (scene.name != "MainMenu" || scene.isDirty || Application.isPlaying) throw new System.Exception("Open MainMenu");
const string path = "Assets/Art/Environments/Shared/";
var roof = (GameObject)PrefabUtility.InstantiatePrefab(AssetDatabase.LoadAssetAtPath<GameObject>(path+"SM_Landing.fbx"),scene);
roof.name = "Rooftop";
var surface = roof.GetComponentInChildren<MeshRenderer>();
surface.sharedMaterial = AssetDatabase.LoadAssetAtPath<Material>(path+"M_Kroskow_Stone.mat");
var bounds = surface.bounds;
roof.transform.localScale = new Vector3(3.6f,.75f,4.2f);
roof.transform.position = new Vector3(1.1f,-.65f,0) - new Vector3(surface.bounds.center.x,surface.bounds.max.y,surface.bounds.center.z);
PrefabUtility.RecordPrefabInstancePropertyModifications(surface);
PrefabUtility.RecordPrefabInstancePropertyModifications(roof.transform);
EditorSceneManager.MarkSceneDirty(scene);
return bounds+" / "+surface.bounds;

