using DG.Tweening;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class CameraFit : MonoBehaviour
{
    [SerializeField] private float padding = 1f;
    [SerializeField] private float camSizeDefault = 4f;
    [SerializeField] private float duration = 0.5f;
    private Camera cam;
    private Tween camSizeTween;
    private void Awake()
    {
        cam = GetComponent<Camera>();
    }

    public void FitToLevel(Transform levelRoot)
    {
        // 1.Tinh bounds bao tron tat ca block
        Bounds bounds = CaculateBounds(levelRoot);

        // 2. Di chuyen den tam bounds
        Vector3 center = bounds.center;
        center.z = transform.position.z;
        transform.position = center;

        float targetSize = CaculateCameraSize(bounds);
        cam.orthographicSize = 50f;
        camSizeTween = cam.DOOrthoSize(targetSize, duration).SetEase(Ease.OutQuart);

    }

    private float CaculateCameraSize(Bounds bounds)
    {
        float screenRatio = (float)Screen.width / Screen.height;
        float boundsRatio = bounds.size.x/bounds.size.y;
        if(bounds.size.x + padding < camSizeDefault * 2f * screenRatio 
            && bounds.size.y < camSizeDefault * 2f * 0.6) { return camSizeDefault;}
        
        if (boundsRatio > screenRatio)
            return (bounds.size.x / screenRatio) / 2f + padding;
        else
            return bounds.size.y / 2f + padding + 2.5f;
    }
    private Bounds CaculateBounds(Transform levelRoot)
    {
        Renderer[] renderers = levelRoot.GetComponentsInChildren<Renderer>();

        Bounds bounds = renderers[0].bounds;
        foreach(var r in renderers)
        {
            bounds.Encapsulate(r.bounds);
        }
        return bounds;
    }
}
