using UnityEngine;

[System.Serializable]
public class AudioData
{
    public string id;   
    public AudioClip[] clips;      
    [Range(0f, 1f)] public float volume = 1f;
    public Vector2 pitchRange = new Vector2(1f, 1f); 
}
