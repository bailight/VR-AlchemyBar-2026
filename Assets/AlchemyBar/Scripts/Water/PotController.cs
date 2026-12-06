using UnityEngine;

public class PotController : MonoBehaviour
{
    public Renderer waterRenderer; 
    public float initialWaterHeight = 0.5f; 
    public float maxWaterHeight = 1.0f;     
    
    public float heightPerDrop = 0.02f;
    public float colorMixSpeed = 1.5f;

    private float currentWaterHeight;
    private Color currentColor; 
    private Color targetColor;
    private Material waterMat;

    void Start()
    {
        if (waterRenderer != null)
        {
            waterMat = waterRenderer.material;
            currentWaterHeight = initialWaterHeight;
            
            if (waterMat.HasProperty("_FillAmount")) 
                waterMat.SetFloat("_FillAmount", currentWaterHeight);
            if (waterMat.HasProperty("_BaseColor")) 
            {
                currentColor = waterMat.GetColor("_BaseColor");
                targetColor = currentColor;
            }
        }
    }

    void Update()
    {
        if (waterMat != null && currentColor != targetColor)
        {
            currentColor = Color.Lerp(currentColor, targetColor, Time.deltaTime * colorMixSpeed);
            if (waterMat.HasProperty("_BaseColor"))
                waterMat.SetColor("_BaseColor", currentColor);
        }
    }

    public void ReceiveWater(float amount, Color incomingColor)
    {
        if (waterMat == null) return;

        targetColor = incomingColor;

        if (currentWaterHeight < maxWaterHeight)
        {
            currentWaterHeight = Mathf.Clamp(currentWaterHeight + amount, 0f, maxWaterHeight);
            if (waterMat.HasProperty("_FillAmount"))
                waterMat.SetFloat("_FillAmount", currentWaterHeight);
        }
    }
}