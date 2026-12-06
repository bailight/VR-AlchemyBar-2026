using UnityEngine;

public class BottlePourController : MonoBehaviour
{
    public GameObject corkObject; 

    public float pourAngleThreshold = 85f; 
    public float visualEmptyThreshold = 0.3f; 
    
    public Renderer liquidRenderer; 
    public Transform liquidTransform; 
    public Transform pourPoint; 
    public GameObject liquidParticlesPrefab; 

    public float pourSpeed = 0.3f;
    public float maxShiftDistance = 0.05f;
    public float shiftSpeed = 5f;
    
    public float waterPerSecond = 0.2f;
    private Color bottleLiquidColor = Color.green;
    private PotController targetPot;

    private float currentFillAmount;
    private Material liquidMaterial;
    private GameObject currentParticlesInstance;
    private Vector3 initialLiquidLocalPos; 

    void Start()
    {
        if (liquidRenderer != null)
        {
            liquidMaterial = liquidRenderer.material; 
            
            currentFillAmount = liquidMaterial.GetFloat("_FillAmount");
            
            if (liquidMaterial.HasProperty("_FrontColor"))
            {
                bottleLiquidColor = liquidMaterial.GetColor("_FrontColor");
            }
        }

        if (liquidTransform != null)
        {
            initialLiquidLocalPos = liquidTransform.localPosition;
        }
    }

    void Update()
    {
        bool canPour = (corkObject == null || !corkObject.activeSelf) && currentFillAmount > 0f;
        float tiltAngle = Vector3.Angle(transform.up, Vector3.up);

        if (canPour && tiltAngle > pourAngleThreshold)
        {
            StartPouring();
            
            if (targetPot != null)
            {
                targetPot.ReceiveWater(waterPerSecond * Time.deltaTime, bottleLiquidColor);
            }

            float tiltRatio = Mathf.InverseLerp(pourAngleThreshold, 180f, tiltAngle);
            float currentSpeed = pourSpeed * Mathf.Lerp(1f, 2.5f, tiltRatio);
            currentFillAmount -= currentSpeed * Time.deltaTime;
            
            if (currentFillAmount <= visualEmptyThreshold)
            {
                currentFillAmount = 0f; 
                StopPouring(); 
            }
            
            liquidMaterial.SetFloat("_FillAmount", currentFillAmount);

            if (liquidTransform != null)
            {
                Vector3 targetPos = initialLiquidLocalPos + new Vector3(0, 0, maxShiftDistance);
                liquidTransform.localPosition = Vector3.Lerp(liquidTransform.localPosition, targetPos, Time.deltaTime * shiftSpeed);
            }
        }
        else
        {
            StopPouring();
            if (liquidTransform != null)
            {
                liquidTransform.localPosition = Vector3.Lerp(liquidTransform.localPosition, initialLiquidLocalPos, Time.deltaTime * shiftSpeed);
            }
        }
    }

    void StartPouring()
    {
        if (currentParticlesInstance == null && liquidParticlesPrefab != null && pourPoint != null)
        {
            currentParticlesInstance = Instantiate(liquidParticlesPrefab, pourPoint.position, pourPoint.rotation);
            currentParticlesInstance.transform.SetParent(pourPoint);
        }
        
        RaycastHit hit;
        if (Physics.Raycast(pourPoint.position, Vector3.down, out hit, 0.5f))
        {
            targetPot = hit.collider.GetComponent<PotController>();
            if (targetPot == null)
            {
                targetPot = hit.collider.GetComponentInParent<PotController>();
            }
        }
        else
        {
            targetPot = null;
        }
    }

    void StopPouring()
    {
        if (currentParticlesInstance != null)
        {
            var ps = currentParticlesInstance.GetComponent<ParticleSystem>();
            if (ps != null) ps.Stop(true, ParticleSystemStopBehavior.StopEmittingAndClear);
            Destroy(currentParticlesInstance);
            currentParticlesInstance = null;
        }
        targetPot = null;
    }
}