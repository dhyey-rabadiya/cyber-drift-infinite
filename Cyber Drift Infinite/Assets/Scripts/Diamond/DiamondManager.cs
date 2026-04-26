using UnityEngine;

public class DiamondManager : MonoBehaviour
{
    public static DiamondManager Instance;

    public int DiamondsCollected { get; private set; }

    void Awake()
    {
        Instance = this;
        DiamondsCollected = 0;
    }

    public void AddDiamond()
    {
        DiamondsCollected++;
    }
}