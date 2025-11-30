using System.Collections.Generic;
using UnityEngine;

[CreateAssetMenu(fileName = "KeywordGroupingConfig", menuName = "Tools/Keyword Grouping Config")]
public class KeywordGroupingConfig : ScriptableObject
{
    // List of keyword entries
    [System.Serializable]
    public class KeywordEntry
    {
        public string keyword;
        public string parentName;
    }

    public List<KeywordEntry> entries = new List<KeywordEntry>();
}
