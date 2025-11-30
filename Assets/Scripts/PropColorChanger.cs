using UnityEngine;

public class PropColorChanger : MonoBehaviour
{

    public GameObject gem;
    public Material normalMaterial;
    public SpriteRenderer spriteRenderer;
    private bool changedMat = false;

    void Update()
    {
        if(changedMat == false)
        {
            if(gem == null)
            {
                changedMat = true;
                ChangeMaterial();
            }
        }
    }
    public void ChangeMaterial()
    {
        spriteRenderer.sharedMaterial = normalMaterial;
    }
}
