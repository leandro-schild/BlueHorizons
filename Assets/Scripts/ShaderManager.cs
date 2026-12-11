using System.IO;
using NaughtyAttributes;
using UnityEngine;
using UnityEditor;
using static TreeEditor.TextureAtlas;
using Unity.Collections;
using UnityEngine.Rendering;
public class ShaderManager : MonoBehaviour
{
    //objects
    public ComputeShader shader;
    public MainSettings settings;
    public PrecomputeManager precompute;
    public PrecomputedData precomputedData;
    private Camera cam;

    //textures
    private RenderTexture result;
    public Texture2D spaceTexture;
    public Texture2D cloudMap;

    //variables
    [HideInInspector]
    public Vector2Int resolution;
    private int renderKernel;
    [HideInInspector]
    public int currentSample;
    private Matrix4x4 prevCameraLocalToWorldMatrix;
    private Vector3 sunDirection;
    //functions
    void SendConstantData()
    {
        //space texture
        shader.SetTexture(renderKernel, "spaceTexture", spaceTexture);
        //cloud map
        shader.SetTexture(renderKernel, "cloudMap", cloudMap);
        //albedo textures
        shader.SetTexture(renderKernel, "baseColorTexturesNorth", precomputedData.baseColorTexturesNorth);
        shader.SetTexture(renderKernel, "baseColorTexturesSouth", precomputedData.baseColorTexturesSouth);
        //light maps
        shader.SetTexture(renderKernel, "lightMapsNorth", precomputedData.lightMapsNorth);
        shader.SetTexture(renderKernel, "lightMapsSouth", precomputedData.lightMapsSouth);
        //height maps
        shader.SetTexture(renderKernel, "heightMapsNorthPolar", precomputedData.heightMapsNorthPolar);
        shader.SetTexture(renderKernel, "heightMapsNorthEquatorial", precomputedData.heightMapsNorthEquatorial);
        shader.SetTexture(renderKernel, "heightMapsSouthEquatorial", precomputedData.heightMapsSouthEquatorial);
        shader.SetTexture(renderKernel, "heightMapsSouthPolar", precomputedData.heightMapsSouthPolar);
        //surface data maps
        shader.SetTexture(renderKernel, "surfaceDataMapsNorth", precomputedData.surfaceDataMapsNorth);
        shader.SetTexture(renderKernel, "surfaceDataMapsSouth", precomputedData.surfaceDataMapsSouth);
    }

    void SendDynamicData(Matrix4x4 cameraLocalToWorldMatrix)
    {
        //textures
        shader.SetTexture(renderKernel, "result", result);
        //general
        shader.SetVector("screenResolution", new Vector2(resolution.x, resolution.y));
        shader.SetFloat("aspectRatio", (float)resolution.x / resolution.y);
        shader.SetMatrix("inverseCameraProjectionMatrix", cam.projectionMatrix.inverse);
        shader.SetMatrix("cameraLocalToWorldMatrix", cameraLocalToWorldMatrix);
        shader.SetInt("currentSample", currentSample);
        bool randomPixelOffset = settings.accumulateFrames && settings.debugViewMode == DebugViewMode.Render;
        shader.SetVector("pixelOffset", randomPixelOffset ? new Vector2(Random.value, Random.value) : new Vector3(0.5f, 0.5f));
        //intersecting
        shader.SetInt("numSamplesPerFrame", (settings.debugViewMode == DebugViewMode.Render ? settings.numSamplesPerFrame : 1));
        shader.SetInt("numMaxRayCollisions", (settings.debugViewMode == DebugViewMode.Render ? settings.numMaxRayCollisions : 1));
        shader.SetInt("numRayBisections", settings.numRayBisections);
        shader.SetInt("numMaxDirectAtmosphereSteps", settings.numMaxDirectAtmosphereSteps);
        shader.SetInt("numIndirectAtmosphereSteps", settings.numIndirectAtmosphereSteps);
        shader.SetInt("numDirectCloudSteps", settings.numDirectCloudSteps);
        shader.SetInt("numIndirectCloudSteps", settings.numIndirectCloudSteps);
        //light source
        shader.SetFloat("relativeNightLightRadiance", settings.relativeNightLightRadiance);
        shader.SetFloat("minNightLightValue", settings.minNightLightValue);
        shader.SetFloat("relativeSpaceRadiance", settings.relativeSpaceRadiance);
        shader.SetFloat("spaceRotation", settings.spaceRotation * Mathf.Deg2Rad);
        shader.SetBool("sunRays", settings.sunRays);
        shader.SetVector("globalSunDirection", sunDirection);
        shader.SetFloat("sunAngularRadiusCos", Mathf.Cos(0.5f * Mathf.Deg2Rad * settings.sunAngularDiameter));
        shader.SetVector("sunRadiance", settings.sunRadiance);
        //earth geometry
        shader.SetFloat("relativeDepth", settings.relativeDepth);
        shader.SetFloat("relativeElevation", settings.relativeElevation);
        shader.SetFloat("normalPixelStepSize", settings.normalPixelStepSize);
        shader.SetFloat("smallRayOffset", settings.smallRayOffset);
        shader.SetMatrix("earthLocalToWorldMatrix", precomputedData.earthLocalToWorldMatrix);
        shader.SetVector("semiMajorAxii", new Vector3(settings.equatorialRadii.x, settings.polarRadius, settings.equatorialRadii.y));
        //erosion
        shader.SetFloat("worleyWeight1", settings.worleyWeight1);
        shader.SetFloat("worleyFrequency1", settings.worleyFrequency1);
        shader.SetInt("numWorleyGridCells", settings.numWorleyGridCells);
        shader.SetFloat("stripeCosFalloff", settings.stripeCosFalloff);
        shader.SetFloat("perlinWeight", settings.perlinWeight);
        shader.SetInt("numPerlinGridCells", settings.numPerlinGridCells);
        shader.SetFloat("perlinGradientStepSize", settings.perlinGradientStepSize);
        //materials
        shader.SetFloat("terrainRoughness", settings.terrainRoughness);
        shader.SetFloat("terrainRefractiveIndex", settings.terrainRefractiveIndex);
        shader.SetFloat("waterRoughness", settings.waterRoughness);
        shader.SetFloat("waterRefractiveIndex", settings.waterRefractiveIndex);
        //earth atmosphere
        shader.SetBool("renderAtmosphere", settings.debugViewMode != DebugViewMode.LightSource ? settings.renderAtmosphere : false);
        shader.SetBool("renderPrimaryAtmosphere", settings.renderPrimaryAtmsphere);
        shader.SetFloat("atmosphereHeight", settings.atmosphereHeight);
        shader.SetFloat("rayleighDensityFalloff", settings.rayleighDensityFalloff);
        shader.SetFloat("mieDensityFalloff", settings.mieDensityFalloff);
        shader.SetVector("rayleighSeaLevelScatteringCoefficient", settings.rayleighSeaLevelScatteringCoefficient);
        shader.SetFloat("mieSeaLevelScatteringCoefficient", settings.mieSeaLevelScatteringCoefficient);
        shader.SetFloat("mieSeaLevelAbsorptionCoefficient", settings.mieSeaLevelAbsorptionCoefficient);
        shader.SetVector("ozoneSeaLevelAbsorptionCoefficient", settings.ozoneSeaLevelAbsorptionCoefficient);
        //clouds
        shader.SetBool("renderClouds", settings.debugViewMode != DebugViewMode.LightSource ? settings.renderClouds : false);
        shader.SetFloat("cloudStepAccuracyMultiplier", settings.cloudStepAccuracyMultiplier);
        shader.SetFloat("maxCloudDensity", settings.maxCloudDensity);
        shader.SetFloat("cloudSeaLevelScatteringCoefficient", settings.cloudSeaLevelScatteringCoefficient);
        shader.SetFloat("cloudSeaLevelAbsorptionCoefficient", settings.cloudSeaLevelAbsorptionCoefficient);
        shader.SetVector("cloudRotation", settings.cloudRotation * Mathf.Deg2Rad);
        shader.SetFloat("cloudMinHeight", settings.cloudMinHeight);
        shader.SetFloat("cloudMaxHeight", settings.cloudMaxHeight);
        //movement
        shader.SetInt("viewMode", (int)settings.viewMode * (int)settings.movementMode);
        shader.SetFloat("angularFOV", settings.angularFOV * Mathf.Deg2Rad);
        //debug
        shader.SetInt("debugViewMode", (int) settings.debugViewMode);
        shader.SetInt("normalMode", (int)settings.normalMode);
        shader.SetFloat("depthScale", settings.depthScale);
        shader.SetVector("channelWeights", settings.channelWeights);
        shader.SetFloat("debugFloat1", settings.debugFloat1);
        shader.SetFloat("debugFloat2", settings.debugFloat2);
        shader.SetFloat("debugFloat3", settings.debugFloat3);
        shader.SetFloat("debugFloat4", settings.debugFloat4);
        shader.SetFloat("debugFloat5", settings.debugFloat5);
        shader.SetInt("debugInt1", settings.debugInt1);
        shader.SetInt("debugInt2", settings.debugInt2);
        shader.SetInt("debugInt3", settings.debugInt3);
        shader.SetBool("debugBool1", settings.debugBool1);
        shader.SetBool("debugBool2", settings.debugBool2);
        shader.SetBool("debugBool3", settings.debugBool3);
        shader.SetVector("debugVector1", settings.debugVector1);
        shader.SetVector("debugVector2", settings.debugVector2);
        shader.SetVector("debugVector3", settings.debugVector3);
    }

    private void InitRenderTextures()
    {
        if (result == null || result.width != resolution.x || result.height != resolution.y)
        {
            if (result != null) result.Release();
            result = new RenderTexture(resolution.x, resolution.y, 0, RenderTextureFormat.ARGBFloat, RenderTextureReadWrite.Linear);
            result.enableRandomWrite = true;
            result.Create();
        }
    }

    //main loops
    public void OnValidate()
    {
        currentSample = 0;
        sunDirection = settings.SunDir();
    }
    private void Start()
    {
        resolution = new Vector2Int(Screen.width, Screen.height);

        cam = GetComponent<Camera>();
        renderKernel = shader.FindKernel("Render");

        InitRenderTextures();
        currentSample = 0;

        SendConstantData();
    }

    private void OnRenderImage(RenderTexture src, RenderTexture dest)
    {
        InitRenderTextures();
        Matrix4x4 cameraLocalToWorldMatrix = cam.cameraToWorldMatrix;

        //check if camera moved
        if (!settings.accumulateFrames || cameraLocalToWorldMatrix != prevCameraLocalToWorldMatrix || settings.debugViewMode != DebugViewMode.Render)
        {
            currentSample = 0;
        }
        SendDynamicData(cameraLocalToWorldMatrix);

        shader.Dispatch(renderKernel, Mathf.CeilToInt(resolution.x / 8.0f), Mathf.CeilToInt(resolution.y / 8.0f), 1);
        Graphics.Blit(result, dest);

        prevCameraLocalToWorldMatrix = cameraLocalToWorldMatrix;
        currentSample++;
    }
    private void FixedUpdate()
    {
        //settings.UpdateVariables();
    }
    private void OnDisable()
    {
        if (result != null)
        {
            result.Release();
        }
    }
}