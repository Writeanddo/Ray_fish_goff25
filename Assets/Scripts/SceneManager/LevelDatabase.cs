using UnityEngine;

[CreateAssetMenu(fileName = "LevelDatabase", menuName = "Game/Level Database")]
public class LevelDatabase : ScriptableObject
{
    public LevelData[] levels;

    public LevelData GetLevelByIndex(int index)
    {
        if (index < 0 || index >= levels.Length)
            return null;

        return levels[index];
    }

    public LevelData GetFirstLevel()
    {
        return levels.Length > 0 ? levels[0] : null;
    }
}
