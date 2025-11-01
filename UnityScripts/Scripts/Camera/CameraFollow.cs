using UnityEngine;

/// <summary>
/// Script para fazer a câmera seguir um alvo suavemente
/// Útil para câmeras de terceira pessoa
/// </summary>
public class CameraFollow : MonoBehaviour
{
    [Header("Alvo")]
    [SerializeField] private Transform target;
    
    [Header("Configurações de Posição")]
    [SerializeField] private Vector3 offset = new Vector3(0f, 2f, -5f);
    [SerializeField] private float smoothSpeed = 0.125f;
    
    [Header("Configurações de Rotação")]
    [SerializeField] private bool lookAtTarget = true;
    [SerializeField] private float rotationSmoothSpeed = 5f;
    
    [Header("Configurações de Zoom")]
    [SerializeField] private float minDistance = 2f;
    [SerializeField] private float maxDistance = 10f;
    [SerializeField] private float zoomSpeed = 2f;
    
    private float currentDistance;
    
    void Start()
    {
        currentDistance = offset.magnitude;
    }
    
    void LateUpdate()
    {
        if (target == null)
        {
            Debug.LogWarning("CameraFollow: Nenhum alvo definido!");
            return;
        }
        
        HandleZoom();
        FollowTarget();
        
        if (lookAtTarget)
        {
            LookAtTarget();
        }
    }
    
    private void HandleZoom()
    {
        float scroll = Input.GetAxis("Mouse ScrollWheel");
        
        if (scroll != 0f)
        {
            currentDistance -= scroll * zoomSpeed;
            currentDistance = Mathf.Clamp(currentDistance, minDistance, maxDistance);
            
            offset = offset.normalized * currentDistance;
        }
    }
    
    private void FollowTarget()
    {
        Vector3 desiredPosition = target.position + target.TransformDirection(offset);
        Vector3 smoothedPosition = Vector3.Lerp(transform.position, desiredPosition, smoothSpeed);
        transform.position = smoothedPosition;
    }
    
    private void LookAtTarget()
    {
        Quaternion targetRotation = Quaternion.LookRotation(target.position - transform.position);
        transform.rotation = Quaternion.Slerp(transform.rotation, targetRotation, rotationSmoothSpeed * Time.deltaTime);
    }
    
    // Método público para definir o alvo dinamicamente
    public void SetTarget(Transform newTarget)
    {
        target = newTarget;
    }
    
    // Método público para definir o offset
    public void SetOffset(Vector3 newOffset)
    {
        offset = newOffset;
        currentDistance = offset.magnitude;
    }
}
