using UnityEngine;

public class BottlePourController : MonoBehaviour
{
    [Header("状态控制")]
    public GameObject corkObject; 

    [Header("倾倒设置")]
    public float pourAngleThreshold = 85f; 
    public float visualEmptyThreshold = 0.3f; 
    
    [Header("视觉与特效")]
    public Renderer liquidRenderer; 
    public Transform liquidTransform; 
    public Transform pourPoint; 
    public GameObject liquidParticlesPrefab; 

    [Header("倒水参数")]
    public float pourSpeed = 0.3f; 
    public float maxShiftDistance = 0.05f; 
    public float shiftSpeed = 5f; 
    
    [Header("传水参数")]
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
                Debug.Log($"[{gameObject.name}] 成功提取到 FrontColor: {bottleLiquidColor}");
            }
            else
            {
                Debug.LogError($"[{gameObject.name}] 致命错误：材质中找不到名为 'FrontColor' 的属性！将使用默认绿色。");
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
            // 1. 开始产生粒子和探测锅
            StartPouring();
            
            // 🌟 2. 核心逻辑：如果探测到了锅，持续给锅加水并混色
            if (targetPot != null)
            {
                targetPot.ReceiveWater(waterPerSecond * Time.deltaTime, bottleLiquidColor);
            }

            // 3. 扣除瓶子里的水量
            float tiltRatio = Mathf.InverseLerp(pourAngleThreshold, 180f, tiltAngle);
            float currentSpeed = pourSpeed * Mathf.Lerp(1f, 2.5f, tiltRatio);
            currentFillAmount -= currentSpeed * Time.deltaTime;
            
            if (currentFillAmount <= visualEmptyThreshold)
            {
                currentFillAmount = 0f; 
                StopPouring(); 
            }
            
            liquidMaterial.SetFloat("_FillAmount", currentFillAmount);

            // 视觉欺骗平移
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
        
        // 🌟 发射一条向下的射线（长度为 0.5 米），看看正下方是不是锅
        RaycastHit hit;
        if (Physics.Raycast(pourPoint.position, Vector3.down, out hit, 0.5f))
        {
            // 尝试获取锅身上的脚本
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
        targetPot = null; // 不倒了，断开与锅的连线
    }
}