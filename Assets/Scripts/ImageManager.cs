using System.Collections;
using System.IO;
using NaughtyAttributes;
using NaughtyAttributes.Test;
using Unity.VisualScripting;
using UnityEditor;
using UnityEngine;
using UnityEngine.InputSystem;
using static TMPro.SpriteAssetUtilities.TexturePacker_JsonArray;

public enum ImagingStatus
{
    ReneringImage,
    Idle
}
public class RecordingManager : MonoBehaviour
{
    public string imageName;
    public int numSamplesPerPixel;
    public Vector2Int resolution;
    [ReadOnly]
    public ImagingStatus imagingStatus;
    [ReadOnly]
    public int currentSample;

    //objects
    public MainSettings settings;
    public ImageEffectManager imageEffectManager;
    public ShaderManager renderManager;
    [HideInInspector]
    public Texture2D currentPlaybackFrame;
    //variables
    private MainSettings imageSettings;
    private Vector2Int oldResolution;

    //main loops
    [Button]
    public void RenderImage()
    {
        if (imagingStatus == ImagingStatus.ReneringImage)
        {
            //end rendering image
            Debug.Log("Ended Rendering Image");
            imagingStatus = ImagingStatus.Idle;
            return;
        }

        if (imagingStatus == ImagingStatus.Idle)
        {
            //create directory
            if (!Directory.Exists($"Assets/Images/{imageName}"))
            {
                //create new image directory
                Debug.Log("Created new Image Directory");
                Directory.CreateDirectory($"Assets/Images/{imageName}");
            }

            //handle image settings
            string imageSettingsPath = $"Assets/Images/{imageName}/ImageSettings.asset";
            imageSettings = AssetDatabase.LoadAssetAtPath<MainSettings>(imageSettingsPath);

            if (imageSettings != null)
            {
                AssetDatabase.DeleteAsset(imageSettingsPath);
            }
            imageSettings = Instantiate(settings);
            AssetDatabase.CreateAsset(imageSettings, imageSettingsPath);

            settings.accumulateFrames = true;
            settings.numSamplesPerFrame = 1;

            oldResolution = renderManager.resolution;
            renderManager.resolution = resolution;

            //start rendering image
            Debug.Log("Started Rendering Image");
            imagingStatus = ImagingStatus.ReneringImage;

            //delete old frames
            AssetDatabase.DeleteAsset($"Assets/Images/{imageName}/Image.png");
            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();

            currentSample = 0;
            renderManager.currentSample = 0;

            StopAllCoroutines();
            StartCoroutine(RenderImageCoroutine());
        }
    }
    private IEnumerator RenderImageCoroutine()
    {
        while (true)
        {
            yield return new WaitForEndOfFrame();

            currentSample++;

            if (currentSample >= numSamplesPerPixel)
            {
                //save frame
                RenderTexture frameRT = imageEffectManager.finalRender;
                RenderTexture SDFrameRT = RenderTexture.GetTemporary(frameRT.width, frameRT.height, 0, RenderTextureFormat.ARGB32, RenderTextureReadWrite.sRGB);
                Graphics.Blit(frameRT, SDFrameRT);

                if (frameRT == null)
                {
                    Debug.LogError("Frame Render Texture is null");
                    imagingStatus = ImagingStatus.Idle;
                    yield break;
                }

                RenderTexture previousActive = RenderTexture.active;
                RenderTexture.active = SDFrameRT;

                Texture2D frame = new Texture2D(frameRT.width, frameRT.height, TextureFormat.RGBA32, false, false);
                frame.ReadPixels(new Rect(0, 0, frameRT.width, frameRT.height), 0, 0);
                frame.Apply();

                frame.name = imageName;

                Color[] pixels = frame.GetPixels();
                int width = frame.width;
                int height = frame.height;

                for (int y = 0; y < height / 2; y++)
                {
                    int oppositeY = height - 1 - y;

                    for (int x = 0; x < width; x++)
                    {
                        int indexA = y * width + x;
                        int indexB = oppositeY * width + x;

                        (pixels[indexA], pixels[indexB]) = (pixels[indexB], pixels[indexA]);
                    }
                }

                frame.SetPixels(pixels);
                frame.Apply();

                byte[] pngData = frame.EncodeToPNG();

                File.WriteAllBytes($"Assets/Images/{imageName}/Image.png", pngData);

                RenderTexture.active = previousActive;
                RenderTexture.ReleaseTemporary(SDFrameRT);

                Debug.Log($"Finished Rendering Image");
                StopAllCoroutines();
                currentSample = 0;

                imagingStatus = ImagingStatus.Idle;

                renderManager.resolution = oldResolution;

                //save image
                EditorUtility.SetDirty(frame);
                AssetDatabase.SaveAssets();
                AssetDatabase.Refresh();

                yield break;
            }
        }
    }
    private void Start()
    {
        imagingStatus = ImagingStatus.Idle;
    }
    private void OnDisable()
    {
        imagingStatus = ImagingStatus.Idle;
    }
}
