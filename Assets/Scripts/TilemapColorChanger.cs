using UnityEngine;
using UnityEngine.Tilemaps;

public class TilemapColorChanger : MonoBehaviour
{   
    public GameObject gem;
    public Material newMaterial;
    private TilemapRenderer tilemapRenderer;

    void Start()
    {
        tilemapRenderer = GetComponent<TilemapRenderer>();
    }

    void Update()
    {
        if (gem == null)
        {
            RemoveMaterial();
        }
    }

    public void RemoveMaterial()
    {
        tilemapRenderer.material = newMaterial;
    }
}
