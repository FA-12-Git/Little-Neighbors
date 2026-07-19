using UnityEngine;
using UnityEngine.InputSystem;

public class MascotInput : MonoBehaviour
{
    private MascotController controller;
    private Collider2D mascotCollider;
    void Start()
    {
        controller = GetComponent<MascotController>();
        mascotCollider = GetComponent<Collider2D>();
        if (mascotCollider == null)
        {
        Debug.LogError("エラー：MascotオブジェクトにCollider2Dがアタッチされていません！");
        }
    }

    void Update()
{
    if (mascotCollider == null || Camera.main == null)
    {
    return;
    }
    
    if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
    {
        // マウス位置の座標（Z軸にはカメラの最短距離を代入）
        Vector3 mouseScreenPos = Mouse.current.position.ReadValue();
        mouseScreenPos.z = -Camera.main.transform.position.z; 
        Vector3 mouseWorldPos = Camera.main.ScreenToWorldPoint(mouseScreenPos);

        bool isHit = mascotCollider.OverlapPoint(mouseWorldPos);
        
        Debug.Log($"判定結果: {isHit} / クリック座標: {mouseWorldPos}");

        if(isHit)
        {
            Debug.Log("なでられた！");
            if(controller != null)
            {
                controller.ReactToTouch();
            }
        }


    }
}
}
