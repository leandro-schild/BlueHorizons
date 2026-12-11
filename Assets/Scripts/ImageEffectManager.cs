using Unity.ProjectAuditor.Editor;
using UnityEngine;

public class ImageEffectManager : MonoBehaviour
{
    //objects
    public Shader bloom;
    public Shader toneMapping;
    public Shader chromaticAberration;
    public Shader vignette;
    public Shader simpleOperations;
    public MainSettings settings;
    public ShaderManager shaderManager;

    private Material bloomMaterial;
    private Material toneMappingMaterial;
    private Material chromaticAberrationMaterial;
    private Material vignetteMaterial;
    private Material simpleOperationsMaterial;

    [HideInInspector]
    public RenderTexture finalRender;

    private void Start()
    {
        //init materials
        bloomMaterial = new Material(bloom);
        toneMappingMaterial = new Material(toneMapping);
        chromaticAberrationMaterial = new Material(chromaticAberration);
        vignetteMaterial = new Material(vignette);
        simpleOperationsMaterial = new Material(simpleOperations);
    }
    //main loops
    private void OnRenderImage(RenderTexture source, RenderTexture destination)
    {
        //update final render
        if (finalRender == null || finalRender.width != shaderManager.resolution.x || finalRender.height != shaderManager.resolution.y)
        {
            if (finalRender != null) finalRender.Release();

            finalRender = new RenderTexture(shaderManager.resolution.x, shaderManager.resolution.y, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
        }

        bool isRenderDebugViewMode = settings.debugViewMode == DebugViewMode.Render;

        RenderTexture currentSource = source;

        //exposure
        if (settings.exposure != 1 && (isRenderDebugViewMode || settings.debugViewMode == DebugViewMode.LightSource))
        {
            simpleOperationsMaterial.SetFloat("scaleFactor", settings.exposure);

            Graphics.Blit(currentSource, destination, simpleOperationsMaterial, 2);

            RenderTexture currentTarget = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);
            Graphics.Blit(currentSource, currentTarget, simpleOperationsMaterial, 2);

            if (currentSource != source)
            {
                RenderTexture.ReleaseTemporary(currentSource);
            }
            currentSource = currentTarget;
        }

        //no image effects in render view mode
        if (!isRenderDebugViewMode)
        {
            Graphics.Blit(currentSource, destination);

            if (currentSource != source)
            {
                RenderTexture.ReleaseTemporary(currentSource);
            }
            return;
        }

        //bloom1
        if (settings.bloom1)
        {
            //bright pass
            RenderTexture filteredTexture = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);

            bloomMaterial.SetFloat("bloomThreshold", settings.bloomThreshold1);
            bloomMaterial.SetFloat("bloomThresholdSoftness", settings.bloomThresholdSoftness1);

            Graphics.Blit(currentSource, filteredTexture, bloomMaterial, 0);

            //bloom y
            RenderTexture bloomYTexture = RenderTexture.GetTemporary(filteredTexture.width, filteredTexture.height, 0, filteredTexture.format, RenderTextureReadWrite.Linear);

            RenderTexture readRT = filteredTexture;
            RenderTexture writeRT = bloomYTexture;

            for (int i = 0; i < (settings.numBloomIterations1); i++)
            {
                int bloomSize = 1 << i;
                bloomMaterial.SetFloat("bloomSize", bloomSize);

                Graphics.Blit(readRT, writeRT, bloomMaterial, 1);

                RenderTexture temp = readRT;
                readRT = writeRT;
                writeRT = temp;
            }

            RenderTexture.ReleaseTemporary(writeRT); //filtered texture

            //bloom x
            bloomMaterial.SetTexture("_BloomYTex", readRT);

            RenderTexture bloomXTexture = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);

            writeRT = bloomXTexture;

            for (int i = 0; i < (settings.numBloomIterations1); i++)
            {
                int bloomSize = 1 << i;
                bloomMaterial.SetFloat("bloomSize", bloomSize);

                Graphics.Blit(readRT, writeRT, bloomMaterial, 2);

                RenderTexture temp = readRT;
                readRT = writeRT;
                writeRT = temp;
            }

            RenderTexture.ReleaseTemporary(writeRT); //bloom y texture

            //add blured color to normal color
            bloomMaterial.SetFloat("bloomIntensity", settings.bloomIntensity1);
            bloomMaterial.SetTexture("_BloomXTex", readRT);

            RenderTexture currentTarget = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);
            Graphics.Blit(currentSource, currentTarget, bloomMaterial, 3);

            RenderTexture.ReleaseTemporary(readRT); //bloom x texture

            if (currentSource != source)
            {
                RenderTexture.ReleaseTemporary(currentSource);
            }
            currentSource = currentTarget;
        }

        //bloom2
        if (settings.bloom2)
        {
            //bright pass
            RenderTexture filteredTexture = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);

            bloomMaterial.SetFloat("bloomThreshold", settings.bloomThreshold2);
            bloomMaterial.SetFloat("bloomThresholdSoftness", settings.bloomThresholdSoftness2);

            Graphics.Blit(currentSource, filteredTexture, bloomMaterial, 0);

            //bloom y
            RenderTexture bloomYTexture = RenderTexture.GetTemporary(filteredTexture.width, filteredTexture.height, 0, filteredTexture.format, RenderTextureReadWrite.Linear);

            RenderTexture readRT = filteredTexture;
            RenderTexture writeRT = bloomYTexture;

            for (int i = 0; i < (settings.numBloomIterations2); i++)
            {
                int bloomSize = 1 << i;
                bloomMaterial.SetFloat("bloomSize", bloomSize);

                Graphics.Blit(readRT, writeRT, bloomMaterial, 1);

                RenderTexture temp = readRT;
                readRT = writeRT;
                writeRT = temp;
            }

            RenderTexture.ReleaseTemporary(writeRT); //filtered texture

            //bloom x
            bloomMaterial.SetTexture("_BloomYTex", readRT);

            RenderTexture bloomXTexture = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);

            writeRT = bloomXTexture;

            for (int i = 0; i < (settings.numBloomIterations2); i++)
            {
                int bloomSize = 1 << i;
                bloomMaterial.SetFloat("bloomSize", bloomSize);

                Graphics.Blit(readRT, writeRT, bloomMaterial, 2);

                RenderTexture temp = readRT;
                readRT = writeRT;
                writeRT = temp;
            }

            RenderTexture.ReleaseTemporary(writeRT); //bloom y texture

            //add blured color to normal color
            bloomMaterial.SetFloat("bloomIntensity", settings.bloomIntensity2);
            bloomMaterial.SetTexture("_BloomXTex", readRT);

            RenderTexture currentTarget = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);
            Graphics.Blit(currentSource, currentTarget, bloomMaterial, 3);

            RenderTexture.ReleaseTemporary(readRT); //bloom x texture
            if (currentSource != source)
            {
                RenderTexture.ReleaseTemporary(currentSource);
            }
            currentSource = currentTarget;
        }

        //tone mapping
        if (settings.toneMapping)
        {
            RenderTexture currentTarget = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);
            Graphics.Blit(currentSource, currentTarget, toneMappingMaterial);

            if (currentSource != source)
            {
                RenderTexture.ReleaseTemporary(currentSource);
            }
            currentSource = currentTarget;
        }

        //chromatic aberration
        if (settings.chromaticAberration)
        {
            chromaticAberrationMaterial.SetFloat("chromaticAberrationStrength", settings.chromaticAberrationStrength);
            chromaticAberrationMaterial.SetFloat("numChromaticAberrationSamples", settings.numChromaticAberrationSamples);

            RenderTexture currentTarget = RenderTexture.GetTemporary(currentSource.width, currentSource.height, 0, currentSource.format, RenderTextureReadWrite.Linear);
            Graphics.Blit(currentSource, currentTarget, chromaticAberrationMaterial);

            if (currentSource != source)
            {
                RenderTexture.ReleaseTemporary(currentSource);
            }
            currentSource = currentTarget;
        }

        //vignette
        if (settings.vignette)
        {
            vignetteMaterial.SetFloat("vignetteIntensity", settings.vignetteIntensity);
            vignetteMaterial.SetFloat("vignetteRadius", settings.vignetteRadius);
            vignetteMaterial.SetFloat("vignetteSoftness", settings.vignetteSoftness);

            Graphics.Blit(currentSource, destination, vignetteMaterial);
        }
        else
        {
            Graphics.Blit(currentSource, destination);
        }

        if (currentSource != source)
        {
            RenderTexture.ReleaseTemporary(currentSource);
        }

        Graphics.Blit(destination, finalRender);
    }

    private void OnDisable()
    {
        //materials
        if (bloomMaterial != null) DestroyImmediate(bloomMaterial);
        if (toneMappingMaterial != null) DestroyImmediate(toneMappingMaterial);
        if (chromaticAberrationMaterial != null) DestroyImmediate(chromaticAberrationMaterial);
        if (vignetteMaterial != null) DestroyImmediate(vignetteMaterial);
        if (simpleOperationsMaterial != null) DestroyImmediate(simpleOperationsMaterial);

        //render textures
        if (finalRender != null) finalRender.Release();
    }
}
