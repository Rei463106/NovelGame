using System;
using System.Collections.Generic;
using System.Linq;
using UnityEditor;
using UnityEngine;

public class Test : EditorWindow
{
    private Type[] _types;
    private string[] _names;
    private int _selectedIndex;


    [MenuItem("Novel/Test")]
    private static void Open() => GetWindow<Test>();

    private void OnEnable()
    {
        _types = TypeCache.GetTypesDerivedFrom<ITest>().Where(type =>
        !type.IsAbstract && !type.ContainsGenericParameters).ToArray();

        _names = _types.Select(type => type.Name).ToArray();
    }

    private void OnGUI()
    {

        _selectedIndex = EditorGUILayout.Popup(
            "クラス選択",
            _selectedIndex,
            _names);

        if (GUILayout.Button("追加"))
        {
            Type selectedType = _types[_selectedIndex];
            // インスタンス生成
            object instance = Activator.CreateInstance(selectedType);

            // メソッド取得
            var method = selectedType.GetMethod("Execute");

            // メソッド実行
            method.Invoke(instance, null);
        }

        GenericMenu menu = new GenericMenu();

        foreach (var type in TypeCache.GetTypesDerivedFrom<ITest>())
        {
            if (type.IsAbstract || type.ContainsGenericParameters)
                continue;

            menu.AddItem(
                new GUIContent(type.Name),
                false,
                () =>
                {
                    Debug.Log(type.FullName);
                }
            );
        }

        if (GUILayout.Button("rarara"))
            menu.ShowAsContext();
    }
}

[Serializable]
public class TestItem : ITest
{
    public void Execute()
    {
        Debug.Log("Hello");
    }
}

public class TestItem2 : ITest
{
    public void Execute()
    {
        Debug.Log("GoodBye");
    }
}

[Serializable]
public class TestList
{
    [SerializeReference] private List<ITest> _testList = new();

    public TestList()
    {
        _testList.Add(new TestItem());

    }
}

public interface ITest
{
    public void Execute();
}