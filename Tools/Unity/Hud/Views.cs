using UnityEngine;
using UnityEditor;
using System;
using System.Linq;
using System.Reflection;
var flags = BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic;
var view = EditorWindow.GetWindow(typeof(EditorWindow).Assembly.GetType("UnityEditor.GameView"));
var sizesType = typeof(EditorWindow).Assembly.GetType("UnityEditor.GameViewSizes");
var sizes = sizesType.BaseType.GetProperty("instance",BindingFlags.Public | BindingFlags.Static).GetValue(null);
var group = sizesType.GetMethod("GetGroup",flags).Invoke(sizes,new[]{sizesType.GetProperty("currentGroupType",flags).GetValue(sizes)});
var names = (string[])group.GetType().GetMethod("GetDisplayTexts",flags).Invoke(group,null);
var selected = view.GetType().GetProperty("selectedSizeIndex",flags);
selected.SetValue(view,3);
for(int i=names.Length-1;i>=7;i--)
    if(names[i].StartsWith("HUD review")) group.GetType().GetMethod("RemoveCustomSize",flags).Invoke(group,new object[]{i});
sizesType.GetMethod("SaveToHDD",flags).Invoke(sizes,null);
view.Repaint();
return selected.GetValue(view)+" "+string.Join(", ",(string[])group.GetType().GetMethod("GetDisplayTexts",flags).Invoke(group,null));
