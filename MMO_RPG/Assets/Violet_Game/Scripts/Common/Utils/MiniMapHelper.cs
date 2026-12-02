using UnityEngine;

public class MiniMapHelper : MonoBehaviour
{
    public static MiniMapHelper Instance { get; private set; }

    private void Awake()
    {
        Instance = this;
    }
}
