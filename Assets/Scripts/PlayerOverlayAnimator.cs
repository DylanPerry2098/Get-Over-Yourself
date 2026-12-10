using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.UI;

/// <summary>
/// Plays a full-screen PNG sequence on a UI Image when the player's tether
/// attaches (start) or detaches (end). Put this on the overlay Image in PlayerUI.
/// </summary>
public class PlayerOverlayAnimator : MonoBehaviour
{
    public PlayerController player;
    public Image overlay;

    [Header("Grapple Start")]
    public Sprite[] startFrames;
    public float startFps = 24f;

    [Header("Grapple End")]
    public Sprite[] endFrames;
    public float endFps = 24f;

    private Coroutine _playing;

#if UNITY_EDITOR
    [Header("Editor only: fill frames from folders")]
    public UnityEditor.DefaultAsset startFolder;
    public UnityEditor.DefaultAsset endFolder;

    // Right-click this component's header (or use the three-dot menu) and choose
    // "Fill Frames From Folders" after assigning the two folders above.
    [ContextMenu("Fill Frames From Folders")]
    private void FillFramesFromFolders()
    {
        startFrames = LoadSprites(startFolder);
        endFrames = LoadSprites(endFolder);
        UnityEditor.EditorUtility.SetDirty(this);
        Debug.Log($"Filled {startFrames.Length} start frames and {endFrames.Length} end frames.");
    }

    private static Sprite[] LoadSprites(UnityEditor.DefaultAsset folder)
    {
        if (folder == null) return new Sprite[0];
        string path = UnityEditor.AssetDatabase.GetAssetPath(folder);
        var sprites = new List<Sprite>();
        foreach (string guid in UnityEditor.AssetDatabase.FindAssets("t:Texture2D", new[] { path }))
        {
            string assetPath = UnityEditor.AssetDatabase.GUIDToAssetPath(guid);
            foreach (Object o in UnityEditor.AssetDatabase.LoadAllAssetsAtPath(assetPath))
                if (o is Sprite sprite) sprites.Add(sprite);
        }
        sprites.Sort((a, b) => UnityEditor.EditorUtility.NaturalCompare(a.name, b.name));
        return sprites.ToArray();
    }
#endif

    private void Awake()
    {
        if (overlay == null) overlay = GetComponent<Image>();
        if (player == null) player = FindFirstObjectByType<PlayerController>();
        overlay.enabled = false;
    }

    private void OnEnable()
    {
        if (player == null) return;
        player.GrappleStarted += OnGrappleStarted;
        player.GrappleEnded += OnGrappleEnded;
    }

    private void OnDisable()
    {
        if (player == null) return;
        player.GrappleStarted -= OnGrappleStarted;
        player.GrappleEnded -= OnGrappleEnded;
    }

    private void OnGrappleStarted() => Play(startFrames, startFps);
    private void OnGrappleEnded() => Play(endFrames, endFps);

    private void Play(Sprite[] frames, float fps)
    {
        if (frames == null || frames.Length == 0) return;
        if (_playing != null) StopCoroutine(_playing);
        _playing = StartCoroutine(PlayFrames(frames, fps));
    }

    // Frame is picked from elapsed unscaled time, so playback stays at the
    // configured fps regardless of display refresh rate, slow-mo, or the
    // brief hit-pause when the tether is thrown.
    private IEnumerator PlayFrames(Sprite[] frames, float fps)
    {
        overlay.enabled = true;
        float start = Time.unscaledTime;
        int index = 0;
        while (index < frames.Length)
        {
            overlay.sprite = frames[index];
            yield return null;
            index = (int)((Time.unscaledTime - start) * fps);
        }
        overlay.enabled = false;
        _playing = null;
    }
}
