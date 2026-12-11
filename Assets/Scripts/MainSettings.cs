using UnityEngine;
using NaughtyAttributes;
using Unity.Hierarchy;

public enum MovementMode
{
    Free,
    Orbit
}
public enum ViewMode
{
    Perspective,
    Isotropic
}
public enum DebugViewMode
{
    Render,
    Normal,
    Depth,
    Height,
    Biome,
    BaseColor,
    LightSource,
    Roughness,
    Specular
}
public enum NormalMode
{
    GlobalNormal,
    LocalNormal,
    LocalTerrainNormal,
    LocalEllipsoidNormal
}
[CreateAssetMenu(fileName = "MainSettings", menuName = "Simulation/MainSettings")]
public class MainSettings : ScriptableObject
{
    //intersecting
    [Foldout("Intersecting")]
    public bool accumulateFrames;
    [Foldout("Intersecting")]
    [HideIf("accumulateFrames")]
    public int numSamplesPerFrame;
    [Foldout("Intersecting")]
    public int numMaxRayCollisions;
    [Foldout("Intersecting")]
    public int numRayBisections;
    [Foldout("Intersecting")]
    public int numMaxDirectAtmosphereSteps;
    [Foldout("Intersecting")]
    [ShowIf("renderAtmosphere")]
    public int numIndirectAtmosphereSteps;
    [Foldout("Intersecting")]
    [ShowIf("renderClouds")]
    public int numDirectCloudSteps;
    [Foldout("Intersecting")]
    [ShowIf("renderClouds")]
    public int numIndirectCloudSteps;

    //light sources
    [Foldout("Light Sources")]
    public float relativeNightLightRadiance;
    [Foldout("Light Sources")]
    public float minNightLightValue;
    [Foldout("Light Sources")]
    public float relativeSpaceRadiance;
    [Foldout("Light Sources")]
    public float spaceRotation;
    [Foldout("Light Sources")]
    public bool sunRays;
    [Foldout("Light Sources")]
    public float sunAngularDiameter;
    [Foldout("Light Sources")]
    public Vector2 sunRotation;
    [Foldout("Light Sources")]
    public Vector3 sunRadiance;
    [Foldout("Light Sources")]
    public Vector2 sunAngularSpeed;

    //earth geometry
    [Foldout("Earth Geometry")]
    public Vector2 equatorialRadii;
    [Foldout("Earth Geometry")]
    public float polarRadius;
    [Foldout("Earth Geometry")]
    public float relativeDepth;
    [Foldout("Earth Geometry")]
    public float relativeElevation;
    [Foldout("Earth Geometry")]
    public float normalPixelStepSize;
    [Foldout("Earth Geometry")]
    public float smallRayOffset;
    [Foldout("Earth Geometry")]
    public float yaw;
    [Foldout("Earth Geometry")]
    public float axialTilt;
    [Foldout("Earth Geometry")]
    public float axialTiltDirection;

    //erosion
    [Foldout("Erosion")]
    public float worleyWeight1;
    [Foldout("Erosion")]
    public float worleyFrequency1;
    [Foldout("Erosion")]
    public int numWorleyGridCells;
    [Foldout("Erosion")]
    public float stripeCosFalloff;
    [Foldout("Erosion")]
    public float perlinWeight;
    [Foldout("Erosion")]
    public int numPerlinGridCells;
    [Foldout("Erosion")]
    public float perlinGradientStepSize;

    //materials
    [Foldout("Materials")]
    public float terrainRoughness;
    [Foldout("Materials")]
    public float terrainRefractiveIndex;
    [Foldout("Materials")]
    public float waterRoughness;
    [Foldout("Materials")]
    public float waterRefractiveIndex;

    //atmosphere
    [Foldout("Atmosphere")]
    public bool renderAtmosphere;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public bool renderPrimaryAtmsphere;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public float atmosphereHeight;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public float rayleighDensityFalloff;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public float mieDensityFalloff;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public Vector3 rayleighSeaLevelScatteringCoefficient;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public float mieSeaLevelScatteringCoefficient;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public float mieSeaLevelAbsorptionCoefficient;
    [Foldout("Atmosphere")]
    [ShowIf("renderAtmosphere")]
    public Vector3 ozoneSeaLevelAbsorptionCoefficient;

    //clouds
    [Foldout("Clouds")]
    public bool renderClouds;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public float cloudStepAccuracyMultiplier;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public float maxCloudDensity;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public float cloudSeaLevelScatteringCoefficient;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public float cloudSeaLevelAbsorptionCoefficient;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public Vector2 cloudAngularSpeed;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public Vector2 cloudRotation;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public float cloudMinHeight;
    [Foldout("Clouds")]
    [ShowIf("renderClouds")]
    public float cloudMaxHeight;

    //light perception
    [Foldout("Light Perception")]
    public float exposure;
    [Foldout("Light Perception")]
    public bool toneMapping;
    [Foldout("Light Perception")]
    public bool bloom1;
    [Foldout("Light Perception")]
    [ShowIf("bloom1")]
    public float bloomIntensity1;
    [Foldout("Light Perception")]
    [ShowIf("bloom1")]
    public float bloomThreshold1;
    [Foldout("Light Perception")]
    [ShowIf("bloom1")]
    public float bloomThresholdSoftness1;
    [Foldout("Light Perception")]
    [ShowIf("bloom1")]
    public float numBloomIterations1;
    [Foldout("Light Perception")]
    public bool bloom2;
    [Foldout("Light Perception")]
    [ShowIf("bloom2")]
    public float bloomIntensity2;
    [Foldout("Light Perception")]
    [ShowIf("bloom2")]
    public float bloomThreshold2;
    [Foldout("Light Perception")]
    [ShowIf("bloom2")]
    public float bloomThresholdSoftness2;
    [Foldout("Light Perception")]
    [ShowIf("bloom2")]
    public float numBloomIterations2;

    //camera effects
    [Foldout("Camera Effects")]
    public bool chromaticAberration;
    [Foldout("Camera Effects")]
    [ShowIf("chromaticAberration")]
    public float chromaticAberrationStrength;
    [Foldout("Camera Effects")]
    [ShowIf("chromaticAberration")]
    public int numChromaticAberrationSamples;
    [Foldout("Camera Effects")]
    public bool vignette;
    [Foldout("Camera Effects")]
    [ShowIf("vignette")]
    public float vignetteIntensity;
    [Foldout("Camera Effects")]
    [ShowIf("vignette")]
    public float vignetteRadius;
    [Foldout("Camera Effects")]
    [ShowIf("vignette")]
    public float vignetteSoftness;

    //movement methods
    private bool OrbitMovementMode => movementMode == MovementMode.Orbit;
    private bool IsotropicViewMode => viewMode == ViewMode.Isotropic;

    //movement
    [Foldout("Movement")]
    public MovementMode movementMode;
    [ShowIf("OrbitMovementMode")]
    [Foldout("Movement")]
    public ViewMode viewMode;
    [Foldout("Movement")]
    [ShowIf("IsotropicViewMode")]
    public float angularFOV;
    [Foldout("Movement")]
    [ShowIf("IsotropicViewMode")]
    public float relativeAngularFOVSpeed;
    [Foldout("Movement")]
    public float relativeMovementSpeed;
    [Foldout("Movement")]
    [ShowIf("OrbitMovementMode")]
    public float relativeVerticalMovementSpeed;
    [Foldout("Movement")]
    public float sprintMultiplier;
    [Foldout("Movement")]
    public float mouseSensitivity;
    [Foldout("Movement")]
    public float maxPitch;
    [Foldout("Movement")]
    public Vector3 initialPosition;
    [Foldout("Movement")]
    public Vector3 initialRotation;

    //debug methods
    private bool NormalDebugViewMode => debugViewMode == DebugViewMode.Normal;
    private bool DepthDebugViewMode => debugViewMode == DebugViewMode.Depth;
    private bool BaseColorDebugViewMode => debugViewMode == DebugViewMode.BaseColor;
    //debug
    [Foldout("Debug")]
    public DebugViewMode debugViewMode;
    [Foldout("Debug")]
    [ShowIf("NormalDebugViewMode")]
    public NormalMode normalMode;
    [Foldout("Debug")]
    [ShowIf("DepthDebugViewMode")]
    public float depthScale;
    [Foldout("Debug")]
    [ShowIf("BaseColorDebugViewMode")]
    public Vector4 channelWeights;
    [Foldout("Debug")]
    public float debugFloat1;
    [Foldout("Debug")]
    public float debugFloat2;
    [Foldout("Debug")]
    public float debugFloat3;
    [Foldout("Debug")]
    public float debugFloat4;
    [Foldout("Debug")]
    public float debugFloat5;
    [Foldout("Debug")]
    public int debugInt1;
    [Foldout("Debug")]
    public int debugInt2;
    [Foldout("Debug")]
    public int debugInt3;
    [Foldout("Debug")]
    public bool debugBool1;
    [Foldout("Debug")]
    public bool debugBool2;
    [Foldout("Debug")]
    public bool debugBool3;
    [Foldout("Debug")]
    public Vector3 debugVector1;
    [Foldout("Debug")]
    public Vector3 debugVector2;
    [Foldout("Debug")]
    public Vector3 debugVector3;

    //objects
    private ShaderManager shaderManager;
    private PrecomputeManager precompute;
    private void OnValidate()
    {
        shaderManager = Object.FindAnyObjectByType<ShaderManager>();
        precompute = Object.FindAnyObjectByType<PrecomputeManager>();

        shaderManager.OnValidate();
        precompute.OnValidate();
    }
    public Vector3 SunDir()
    {
        return new Vector3(Mathf.Cos(Mathf.Deg2Rad * sunRotation.y) * Mathf.Cos(Mathf.Deg2Rad * sunRotation.x), Mathf.Sin(Mathf.Deg2Rad * sunRotation.x), Mathf.Sin(Mathf.Deg2Rad * sunRotation.y) * Mathf.Cos(Mathf.Deg2Rad * sunRotation.x));
    }
    public void UpdateVariables()
    {
        float dt = Time.fixedDeltaTime;
        sunRotation += dt * sunAngularSpeed;
        cloudRotation += dt * cloudAngularSpeed;
        OnValidate();
    }
}
