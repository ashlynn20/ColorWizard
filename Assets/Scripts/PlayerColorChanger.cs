using UnityEngine;
using UnityEngine.InputSystem;

public class ColorChanger : MonoBehaviour
{
    [Header("Materials")]
    public Material shadedMaterial;
    public Material normalMaterial;
    
  
   [Header("Sprite Renderers")]
    public SpriteRenderer baseSpriteRenderer;
    public SpriteRenderer redSpriteRenderer;
    public SpriteRenderer orangeSpriteRenderer;
    public SpriteRenderer yellowSpriteRenderer;
    public SpriteRenderer greenSpriteRenderer;
    public SpriteRenderer blueSpriteRenderer;
    public SpriteRenderer indigoSpriteRenderer;
    public SpriteRenderer violetSpriteRenderer;
    
   
    [Header("Gems")]
    public GameObject redGem;
    public GameObject orangeGem;
    public GameObject yellowGem;
    public GameObject greenGem;
    public GameObject blueGem;
    public GameObject indigoGem;
    public GameObject violetGem;


    [Header("Color States")]
    public bool isBase = true;
    public bool isRed = false;
    public bool isOrange = false;
    public bool isYellow = false;
    public bool isGreen = false;
    public bool isBlue = false;
    public bool isIndigo = false;
    public bool isViolet = false;

    private string[] colors = new string[7];
    private int colorsIndex = 0;
    private bool changedMat = false;

    void Start()
    {
        baseSpriteRenderer.enabled = true;
        redSpriteRenderer.enabled = false;
        orangeSpriteRenderer.enabled = false;
        yellowSpriteRenderer.enabled = false;
        greenSpriteRenderer.enabled = false;
        blueSpriteRenderer.enabled = false;
        indigoSpriteRenderer.enabled = false;
        violetSpriteRenderer.enabled = false;
    }

    void Update()
    {
        if(changedMat == false)
        {
            if(redGem == null || orangeGem == null || yellowGem == null || greenGem == null || blueGem == null || indigoGem == null || violetGem == null)
            {
                changedMat = true;
                ChangeMaterial();
                isBase = false;
                baseSpriteRenderer.enabled = false;
            }
        }
        if(redGem == null && ColorsChecker("red") == false)
        {
            ChangeColor("red");
            colors[colorsIndex] = "red";
            colorsIndex++;
            isRed = true;
            isOrange = false;
            isYellow = false;
            isGreen = false;
            isBlue = false;
            isIndigo = false;
            isViolet = false;
        }
        if(orangeGem == null && ColorsChecker("orange") == false)
        {
            ChangeColor("orange");
            colors[colorsIndex] = "orange";
            colorsIndex++;
            isOrange = true;
            isRed = false;
            isYellow = false;
            isGreen = false;
            isBlue = false;
            isIndigo = false;
            isViolet = false;
        }
        if(yellowGem == null && ColorsChecker("yellow") == false)
        {
            ChangeColor("yellow");
            colors[colorsIndex] = "yellow";
            colorsIndex++;
            isRed = false;
            isOrange = false;
            isYellow = true;
            isGreen = false;
            isBlue = false;
            isIndigo = false;
            isViolet = false;
        }
        if(greenGem == null && ColorsChecker("green") == false)
        {
            ChangeColor("green");
            colors[colorsIndex] = "green";
            colorsIndex++;
            isRed = false;
            isOrange = false;
            isYellow = false;
            isGreen = true;
            isBlue = false;
            isIndigo = false;
            isViolet = false;
        }
        if(blueGem == null && ColorsChecker("blue") == false)
        {
            ChangeColor("blue");
            colors[colorsIndex] = "blue";
            colorsIndex++;
            isRed = false;
            isOrange = false;
            isYellow = false;
            isGreen = false;
            isBlue = true;
            isIndigo = false;
            isViolet = false;
        }
        if(indigoGem == null && ColorsChecker("indigo") == false)
        {
            ChangeColor("indigo");
            colors[colorsIndex] = "indigo";
            colorsIndex++;
            isRed = false;
            isOrange = false;
            isYellow = false;
            isGreen = false;
            isBlue = false;
            isIndigo = true;
            isViolet = false;
        }
        if(violetGem == null && ColorsChecker("violet") == false)
        {
            ChangeColor("violet");
            colors[colorsIndex] = "violet";
            colorsIndex++;
            isRed = false;
            isOrange = false;
            isYellow = false;
            isGreen = false;
            isBlue = false;
            isIndigo = false;
            isViolet = true;
        }
    }

    public void ChangeMaterial()
    {
        baseSpriteRenderer.sharedMaterial = normalMaterial;
    }

    public void ChangeColor(string color)
    {
        redSpriteRenderer.enabled = false;
        orangeSpriteRenderer.enabled = false;
        yellowSpriteRenderer.enabled = false;
        greenSpriteRenderer.enabled = false;
        blueSpriteRenderer.enabled = false;
        indigoSpriteRenderer.enabled = false;
        violetSpriteRenderer.enabled = false;
        if(color == "red")
        {
            redSpriteRenderer.enabled = true;
        }
        else if(color == "orange")
        {
            orangeSpriteRenderer.enabled = true;
        }
        else if(color == "yellow")
        {
            yellowSpriteRenderer.enabled = true;
        }
        else if(color == "green")
        {
            greenSpriteRenderer.enabled = true;
        }
        else if(color == "blue")
        {
            blueSpriteRenderer.enabled = true;
        }
        else if(color == "indigo")
        {
            indigoSpriteRenderer.enabled = true;
        }
        else if(color == "violet")
        {
            violetSpriteRenderer.enabled = true;
        }
        else
        {
            baseSpriteRenderer.enabled = true;
        }
    }

    public bool ColorsChecker(string color)
    {
        for(int i = 0; i < colors.Length; i++)
        {
            if(colors[i] == color)
            {
                return true;
            }
        }
        return false;
    }
}
