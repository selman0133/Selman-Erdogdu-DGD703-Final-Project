using UnityEngine;
using UnityEngine.SceneManagement;

// Oyunu her pencere boyutunda 9:16 (telefon) oranında ortada tutar, yanlarını düz renkle doldurur.
// Sahne dosyalarına dokunmaz: her sahne yüklenince kodla kurulur.
public class ViewportFitter : MonoBehaviour
{
    private const float TargetAspect = 9f / 16f;
    private static readonly Color BarColor = new Color(0.07f, 0.14f, 0.28f, 1f);

    private Camera mainCamera;
    private int lastWidth;
    private int lastHeight;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    private static void Init()
    {
        SceneManager.sceneLoaded += (scene, mode) => Install();
        Install();
    }

    private static void Install()
    {
        if (Object.FindFirstObjectByType<ViewportFitter>() != null) return;

        Camera cam = Camera.main;
        if (cam == null) return;

        GameObject go = new GameObject("ViewportFitter");
        ViewportFitter fitter = go.AddComponent<ViewportFitter>();
        fitter.mainCamera = cam;
        fitter.Setup();
    }

    private void Setup()
    {
        // Yan boşlukları dolduran arka kamera.
        GameObject barGo = new GameObject("BarCamera");
        barGo.transform.SetParent(transform, false);
        Camera bar = barGo.AddComponent<Camera>();
        bar.clearFlags = CameraClearFlags.SolidColor;
        bar.backgroundColor = BarColor;
        bar.cullingMask = 0;
        bar.depth = mainCamera.depth - 10f;
        bar.rect = new Rect(0f, 0f, 1f, 1f);
        AudioListener listener = barGo.GetComponent<AudioListener>();
        if (listener != null) Destroy(listener);

        // Arayüzü ana kameranın (9:16) görüş alanına bağla.
        Canvas[] canvases = Object.FindObjectsByType<Canvas>(FindObjectsInactive.Include, FindObjectsSortMode.None);
        foreach (Canvas canvas in canvases)
        {
            if (!canvas.isRootCanvas || canvas.renderMode != RenderMode.ScreenSpaceOverlay) continue;
            canvas.renderMode = RenderMode.ScreenSpaceCamera;
            canvas.worldCamera = mainCamera;
            canvas.planeDistance = 5f;
        }

        Apply();
    }

    private void Update()
    {
        if (Screen.width != lastWidth || Screen.height != lastHeight) Apply();
    }

    private void Apply()
    {
        lastWidth = Screen.width;
        lastHeight = Screen.height;
        if (mainCamera == null || Screen.height <= 0) return;

        float screenAspect = (float)Screen.width / Screen.height;
        Rect rect;
        if (screenAspect > TargetAspect)
        {
            float width = TargetAspect / screenAspect;
            rect = new Rect((1f - width) * 0.5f, 0f, width, 1f);
        }
        else
        {
            float height = screenAspect / TargetAspect;
            rect = new Rect(0f, (1f - height) * 0.5f, 1f, height);
        }
        mainCamera.rect = rect;
    }
}
