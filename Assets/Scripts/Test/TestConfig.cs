using System;
using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "New Config", menuName = "Doc/Data")]
public class TestConfig : ScriptableObject
{
    [Serializable]
    public class TestData
    {
        public int age;  
        public string name;
    }

    public List<TestDataEntry> dataEntries = new List<TestDataEntry>();

    private Dictionary<int, TestData> _runtimeDict;

    [Serializable]
    public class TestDataEntry
    {
        public int id;     
        public TestData data; 
    }

    // ³õÊ¼»¯×Öµä
    public void OnValidate()
    {
        _runtimeDict = new Dictionary<int, TestData>();
        foreach (var entry in dataEntries)
        {
            if (!_runtimeDict.ContainsKey(entry.id))
            {
                _runtimeDict.Add(entry.id, entry.data);
            }
        }
    }

}