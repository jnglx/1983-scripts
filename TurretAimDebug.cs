using UnityEngine;


public class TurretAimDebug : MonoBehaviour
{
    [Tooltip("Камера прицела")]
    public Camera sightCamera;
    [Tooltip("Точка вылета снаряда")]
    public Transform barrelEnd;
    [Tooltip("Максимальная дистанция raycast")]
    public float maxRange = 5000f;

    // Запоминаем последний выстрел для Gizmo
    private Vector3 _lastAimStart;
    private Vector3 _lastAimEnd;
    private Vector3 _lastBarrelStart;
    private Vector3 _lastBarrelDir;
    private bool _hasData = false;

    void Update()
    {
        if (sightCamera == null) return;

        
        Ray aimRay = new Ray(sightCamera.transform.position, sightCamera.transform.forward);

        if (Physics.Raycast(aimRay, out RaycastHit hit, maxRange))
        {
            
            _lastAimEnd = hit.point;

            if (barrelEnd != null)
            {
             
                Vector3 toTarget = (hit.point - barrelEnd.position).normalized;
                
            }
        }
        

        _lastAimStart = aimRay.origin;
        _hasData = true;
    }
}