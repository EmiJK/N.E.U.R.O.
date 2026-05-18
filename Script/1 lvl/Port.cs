using UnityEngine;

public class Port : MonoBehaviour
{
    [Header("Port settings")]
    public string portID; // pvz. "Red", "Blue", "Green"

    [HideInInspector] public bool isConnected = false;
    [HideInInspector] public Port connectedTo = null;

    // Grąžina spalvą iš child SpriteRenderer
    public Color GetColor()
    {
        SpriteRenderer sr = GetComponentInChildren<SpriteRenderer>();
        return Color.gray;
    }
}
