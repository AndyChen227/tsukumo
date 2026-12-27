using System;
using System.Collections;
using UnityEngine;
using UnityEngine.Rendering;
using UnityEngine.Rendering.Universal;

namespace Tsukumo.Desktop
{
    // Put this on the camera that films the character. In the built Windows app
    // the character stands on the desktop: no background, no frame, always on
    // top, draggable by the body, and clicks beside the body reach the apps
    // behind. In the Unity editor it does nothing.
    [RequireComponent(typeof(Camera)), DisallowMultipleComponent]
    public sealed class DesktopCompanion : MonoBehaviour
    {
        [Tooltip("Height of the camera's view as a share of the main screen's height.")]
        [Range(0.1f, 1f)] public float heightOnScreen = 0.285f;
        [Tooltip("Extra window above that view, as a share of it, for raised arms.")]
        [Range(0f, 1f)] public float headroom = 0.2f;
        [Tooltip("Width of the camera's view divided by its height.")]
        [Range(0.2f, 2f)] public float aspect = 0.6f;
        [Tooltip("Gap in pixels between the body and the right screen edge at start.")]
        [Min(0)] public int rightGap = 40;
        [Tooltip("The picture is drawn this many times larger, then averaged for smooth edges.")]
        [Range(1, 4)] public int oversample = 3;
        [Tooltip("Pictures per second. She always moves a little, so this stays the same all the time.")]
        [Range(15, 240)] public int frameRate = 60;
        [SerializeField, HideInInspector] Shader presentShader;

        // The other mouse button was clicked on her body.
        public event Action MenuRequested;

#if UNITY_EDITOR
        void Reset() => FindShader();
        void OnValidate() => FindShader();
        void FindShader()
        {
            if (presentShader == null) presentShader = Shader.Find("Hidden/Tsukumo/DesktopPresent");
        }
#endif

#if UNITY_STANDALONE_WIN && !UNITY_EDITOR
        const byte SolidAlpha = 40; // out of 255: fainter pixels do not catch the mouse

        NativeWindow window;
        RectInt area;
        Camera view;
        int viewHeight; // the window without the headroom
        Material present;
        RenderTexture picture, maskPicture;
        byte[] mask;
        bool maskPending, placed, wasDown, menuWasDown, dragging;
        Vector2Int grab;

        // Shows the Unity start logo without a frame, where the character will stand.
        [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.BeforeSplashScreen)]
        static void PrepareWindow()
        {
            NativeWindow early = NativeWindow.FindPlayer();
            if (early == null) return;
            early.MakeTransparent();
            early.Place(StartArea(Screen.width, Screen.height, 40));
        }

        static RectInt StartArea(int width, int height, int gap)
        {
            RectInt work = NativeWindow.WorkArea;
            return new RectInt(work.xMax - width - gap, work.yMax - height, width, height);
        }

        IEnumerator Start()
        {
            window = NativeWindow.FindPlayer();
            if (window == null || presentShader == null)
            {
                Debug.LogError("Desktop window could not be set up.");
                enabled = false;
                yield break;
            }
            QualitySettings.vSyncCount = 0;
            Application.targetFrameRate = frameRate;
            Application.runInBackground = true;

            RectInt work = NativeWindow.WorkArea;
            viewHeight = Mathf.RoundToInt(work.height * heightOnScreen);
            area = StartArea(Mathf.RoundToInt(viewHeight * aspect), Mathf.RoundToInt(viewHeight * (1f + headroom)), rightGap);
            Screen.SetResolution(area.width, area.height, FullScreenMode.Windowed);
            yield return null; // the resize happens at the end of the frame
            yield return null;
            window.MakeTransparent();
            window.SetClickThrough(true);
            window.Place(area);
            SetUpPicture();
        }

        void SetUpPicture()
        {
            present = new Material(presentShader);
            present.SetInt("_Oversample", oversample);
            picture = new RenderTexture(area.width * oversample, area.height * oversample, 24,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB)
            { filterMode = FilterMode.Point };
            maskPicture = new RenderTexture(area.width / 2, area.height / 2, 0,
                RenderTextureFormat.ARGB32, RenderTextureReadWrite.Linear);

            view = GetComponent<Camera>();
            view.targetTexture = picture;
            view.clearFlags = CameraClearFlags.SolidColor;
            view.backgroundColor = Color.clear;
            view.allowHDR = false;
            // URP's post-processing overwrites alpha; oversampling smooths the edges instead.
            if (view.TryGetComponent(out UniversalAdditionalCameraData data))
            {
                data.renderPostProcessing = false;
                data.antialiasing = AntialiasingMode.None;
            }
            RenderPipelineManager.endFrameRendering += Present;
        }

        // Adds the headroom to the top of the picture only, so that she keeps
        // her size, her place and her look however large the headroom is.
        void LateUpdate()
        {
            if (view == null) return;
            float half = view.nearClipPlane * Mathf.Tan(view.fieldOfView * 0.5f * Mathf.Deg2Rad);
            float side = half * area.width / viewHeight;
            float top = 2f * half * area.height / viewHeight - half;
            view.projectionMatrix = Matrix4x4.Frustum(-side, side, -half, top, view.nearClipPlane, view.farClipPlane);
        }

        void OnDestroy()
        {
            RenderPipelineManager.endFrameRendering -= Present;
            if (present != null) Destroy(present);
            if (picture != null) picture.Release();
            if (maskPicture != null) maskPicture.Release();
        }

        void Present(ScriptableRenderContext context, Camera[] cameras)
        {
            Graphics.Blit(picture, (RenderTexture)null, present, 0);
            if (maskPending) return;
            maskPending = true;
            Graphics.Blit(picture, maskPicture, present, 1);
            AsyncGPUReadback.Request(maskPicture, 0, TextureFormat.R8, ReadMask);
        }

        void ReadMask(AsyncGPUReadbackRequest request)
        {
            maskPending = false;
            if (request.hasError) return;
            var data = request.GetData<byte>();
            if (mask == null || mask.Length != data.Length) mask = new byte[data.Length];
            data.CopyTo(mask);
            if (!placed) StandOnTaskbar();
        }

        // First picture only: use the visible body, not the window, for the position.
        void StandOnTaskbar()
        {
            int w = maskPicture.width, h = maskPicture.height, lowest = h, right = -1;
            for (int y = 0; y < h; y++)
            for (int x = 0; x < w; x++)
            {
                if (mask[y * w + x] < SolidAlpha) continue;
                lowest = Mathf.Min(lowest, y);
                right = Mathf.Max(right, x);
            }
            if (right < 0) return;
            placed = true;
            RectInt work = NativeWindow.WorkArea;
            area.x = work.xMax - rightGap - right * area.width / w;
            area.y = work.yMax - area.height + lowest * area.height / h;
            window.Place(area);
        }

        bool IsOnBody(Vector2Int cursor)
        {
            if (mask == null || !area.Contains(cursor)) return false;
            int w = maskPicture.width, h = maskPicture.height;
            int x = Mathf.Min((cursor.x - area.x) * w / area.width, w - 1);
            int y = Mathf.Min((area.yMax - 1 - cursor.y) * h / area.height, h - 1);
            return mask[y * w + x] >= SolidAlpha;
        }

        void Update()
        {
            if (picture == null || !NativeWindow.TryGetCursor(out Vector2Int cursor)) return;
            bool down = NativeWindow.PrimaryButtonDown;
            bool onBody = IsOnBody(cursor);

            if (dragging)
            {
                if (!down) dragging = false;
                else area.position = cursor - grab;
            }
            else if (down && !wasDown && onBody && window.IsFrontAt(cursor))
            {
                dragging = true;
                grab = cursor - area.position;
            }
            wasDown = down;

            bool menuDown = NativeWindow.SecondaryButtonDown;
            if (menuDown && !menuWasDown && onBody && !dragging && window.IsFrontAt(cursor)) MenuRequested?.Invoke();
            menuWasDown = menuDown;

            // Windows may resize the window when it moves to a screen with other
            // scaling, or drop it behind; put it back whenever it differs.
            if (!window.Area.Equals(area) || !window.IsTopmost) window.Place(area);
            window.SetClickThrough(!dragging && !onBody);
            Application.targetFrameRate = frameRate;
        }
#endif
    }
}
