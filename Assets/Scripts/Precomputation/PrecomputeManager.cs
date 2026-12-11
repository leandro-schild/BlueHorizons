using System.IO;
using NaughtyAttributes;
using UnityEditor;
using UnityEngine;
using UnityEngine.AdaptivePerformance.Provider;
using UnityEngine.UIElements;

public class PrecomputeManager : MonoBehaviour
{
    //objects
    public MainSettings settings;
    public ComputeShader textureprecompute;
    public PrecomputedData precomputedData;
    public Shader heightMapCompressor;
    public Shader surfaceDataMapCompressor;
    private Material heightMapCompressorMaterial;
    private Material surfaceDataMapCompressorMaterial;

    //methods
    Matrix4x4 RotateX(float angle)
    {
        return new Matrix4x4(
                new Vector4(1, 0, 0, 0),
                new Vector4(0, Mathf.Cos(Mathf.Deg2Rad * angle), -Mathf.Sin(Mathf.Deg2Rad * angle), 0),
                new Vector4(0, Mathf.Sin(Mathf.Deg2Rad * angle), Mathf.Cos(Mathf.Deg2Rad * angle), 0),
                new Vector4(0, 0, 0, 1)
        );
    }
    Matrix4x4 RotateY(float angle)
    {
        return new Matrix4x4(
                new Vector4(Mathf.Cos(Mathf.Deg2Rad * angle), 0, -Mathf.Sin(Mathf.Deg2Rad * angle), 0),
                new Vector4(0, 1, 0, 0),
                new Vector4(Mathf.Sin(Mathf.Deg2Rad * angle), 0, Mathf.Cos(Mathf.Deg2Rad * angle), 0),
                new Vector4(0, 0, 0, 1)
        );
    }
    public Matrix4x4 ComputeEarthLocalToWorldMatrix()
    {
        Matrix4x4 earthLocalToWorldMatrix = RotateY(-settings.axialTiltDirection);
        earthLocalToWorldMatrix *= RotateX(-settings.axialTilt);
        earthLocalToWorldMatrix *= RotateY(settings.axialTiltDirection);
        earthLocalToWorldMatrix *= RotateY(-settings.yaw);

        return earthLocalToWorldMatrix;
    }
    private Texture2DArray GetBaseColorTextureArray(string hemisphere)
    {
        int y = 0;
        if (hemisphere == "South")
            y = 1;

        string[] gridColumns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L" };

        Texture2DArray baseColorTextureArray = new Texture2DArray(7200, 7200, 36, TextureFormat.BC7, false, false);
        baseColorTextureArray.wrapMode = TextureWrapMode.Clamp;
        baseColorTextureArray.filterMode = FilterMode.Bilinear;
        baseColorTextureArray.anisoLevel = 0;

        for (int j = 0; j < 3; j++)
        {
            int gridY = 3 * y + j;

            for (int gridX = 0; gridX < 12; gridX++)
            {
                string baseColorTextureName = $"{gridColumns[gridX]}{gridY + 1} Albedo Texture";
                string baseColorTexturePath = $"Assets/Textures/Albedo Textures/{baseColorTextureName}.png";

                Texture2D baseColorTexture = AssetDatabase.LoadAssetAtPath<Texture2D>(baseColorTexturePath);
                if (baseColorTexture == null)
                {
                    Debug.LogError($"Texture at {baseColorTexturePath} is null");
                    continue;
                }

                int numHeightMapsInArray = 12 * j + gridX;
                Graphics.CopyTexture(baseColorTexture, 0, baseColorTextureArray, numHeightMapsInArray);
            }
        }
        baseColorTextureArray.Apply();

        return baseColorTextureArray;
    }
    [Button]
    public void PrecomputeBaseColorTextureArrays()
    {
        try
        {
            EditorUtility.DisplayProgressBar("Base Color Texture Precomputation", "Computing North", 0.4f);
            Texture2DArray baseColorTexturesNorth = GetBaseColorTextureArray("North");
            EditorUtility.DisplayProgressBar("Base Color Texture Precomputation", "Computing South", 0.8f);
            Texture2DArray baseColorTexturesSouth = GetBaseColorTextureArray("South");

            string textureArraysPath = $"Assets/Precomputed Data/Texture Arrays";
            string baseColorTexturesNorthPath = $"{textureArraysPath}/baseColorTexturesNorth.asset";
            string baseColorTexturesSouthPath = $"{textureArraysPath}/baseColorTexturesSouth.asset";

            EditorUtility.DisplayProgressBar("Base Color Texutre Precomputation", "Deleting Old Assets", 0.85f);
            AssetDatabase.DeleteAsset(baseColorTexturesNorthPath);
            AssetDatabase.DeleteAsset(baseColorTexturesSouthPath);

            EditorUtility.DisplayProgressBar("Base Color Texture Precomputation", "Creating New Assets", 0.95f);
            AssetDatabase.CreateAsset(baseColorTexturesNorth, baseColorTexturesNorthPath);
            AssetDatabase.CreateAsset(baseColorTexturesSouth, baseColorTexturesSouthPath);

            EditorUtility.SetDirty(baseColorTexturesNorth);
            EditorUtility.SetDirty(baseColorTexturesSouth);

            precomputedData.baseColorTexturesNorth = baseColorTexturesNorth;
            precomputedData.baseColorTexturesSouth = baseColorTexturesSouth;

            EditorUtility.SetDirty(precomputedData);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        } 
    }
    private Texture2DArray GetLightMapArray(string hemisphere)
    {
        int y = 0;
        if (hemisphere == "South")
            y = 1;

        string[] gridColumns = { "A", "B", "C", "D", "E", "F", "G", "H", "I", "J", "K", "L" };

        Texture2DArray lightMapArray = new Texture2DArray(7200, 7200, 36, TextureFormat.R8, false, true);
        lightMapArray.wrapMode = TextureWrapMode.Clamp;
        lightMapArray.filterMode = FilterMode.Bilinear;
        lightMapArray.anisoLevel = 0;

        for (int j = 0; j < 3; j++)
        {
            int gridY = 3 * y + j;

            for (int gridX = 0; gridX < 12; gridX++)
            {
                string lightMapName = $"{gridColumns[gridX]}{gridY + 1} Light Map";
                string lightMapPath = $"Assets/Textures/Light Maps/{lightMapName}.png";

                Texture2D lightMap = AssetDatabase.LoadAssetAtPath<Texture2D>(lightMapPath);
                if (lightMap == null)
                {
                    Debug.LogError($"Texture at {lightMapPath} is null");
                    continue;
                }

                int numHeightMapsInArray = 12 * j + gridX;
                Graphics.CopyTexture(lightMap, 0, lightMapArray, numHeightMapsInArray);
            }
        }
        lightMapArray.Apply();

        return lightMapArray;
    }
    [Button]
    public void PrecomputeLightMapArrays()
    {
        try
        {
            EditorUtility.DisplayProgressBar("Light Map Precomputation", "Computing North", 0.4f);
            Texture2DArray lightMapsNorth = GetLightMapArray("North");
            EditorUtility.DisplayProgressBar("Light Map Precomputation", "Computing South", 0.8f);
            Texture2DArray lightMapsSouth = GetLightMapArray("South");

            string textureArraysPath = $"Assets/Precomputed Data/Texture Arrays";
            string lightMapsNorthPath = $"{textureArraysPath}/lightMapsNorth.asset";
            string lightMapsSouthPath = $"{textureArraysPath}/lightMapsSouth.asset";

            EditorUtility.DisplayProgressBar("Light Map Precomputation", "Deleting Old Assets", 0.85f);
            AssetDatabase.DeleteAsset(lightMapsNorthPath);
            AssetDatabase.DeleteAsset(lightMapsSouthPath);

            EditorUtility.DisplayProgressBar("Light Map Precomputation", "Creating New Assets", 0.95f);
            AssetDatabase.CreateAsset(lightMapsNorth, lightMapsNorthPath);
            AssetDatabase.CreateAsset(lightMapsSouth, lightMapsSouthPath);

            EditorUtility.SetDirty(lightMapsNorth);
            EditorUtility.SetDirty(lightMapsSouth);

            precomputedData.lightMapsNorth = lightMapsNorth;
            precomputedData.lightMapsSouth = lightMapsSouth;

            EditorUtility.SetDirty(precomputedData);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }
    private Texture2DArray GetHeightMapArray(string latitudeArea)
    {
        int y = 0;
        switch (latitudeArea)
        {
            case "NorthPolar":
                y = 0;
                break;
            case "NorthEquatorial":
                y = 1;
                break;
            case "SouthEquatorial":
                y = 2;
                break;
            case "SouthPolar":
                y = 3;
                break;
        };

        Texture2DArray heightMapArray = new Texture2DArray(3600, 3600, 72, TextureFormat.RHalf, false, true);
        heightMapArray.wrapMode = TextureWrapMode.Clamp;
        heightMapArray.filterMode = FilterMode.Bilinear;
        heightMapArray.anisoLevel = 0;

        RenderTexture compressedHeightMapRT = RenderTexture.GetTemporary(3600, 3600, 0, RenderTextureFormat.RHalf, RenderTextureReadWrite.Linear);
        compressedHeightMapRT.wrapMode = TextureWrapMode.Clamp;
        compressedHeightMapRT.filterMode = FilterMode.Bilinear;
        compressedHeightMapRT.anisoLevel = 0;

        Texture2D compressedHeightMap = new Texture2D(3600, 3600, TextureFormat.RHalf, false, true);
        compressedHeightMap.wrapMode = TextureWrapMode.Clamp;
        compressedHeightMap.filterMode = FilterMode.Bilinear;
        compressedHeightMap.anisoLevel = 0;

        for (int j = 0; j < 3; j++)
        {
            int gridY = 3 * y + j;
            int latitude = Mathf.Abs(gridY - 6) * 15;
            bool isNorth = gridY - 6 <= 0;
            string latitudeString = $"{(isNorth ? "N" : "S")}{latitude:D2}";

            for (int gridX = 0; gridX < 24; gridX++)
            {
                int longitude = Mathf.Abs(gridX - 12) * 15;
                bool isWest = gridX - 12 < 0;
                string longitudeString = $"{(isWest ? "W" : "E")}{longitude:D3}";

                string heightMapName = $"ETOPO_2022_v1_15s_{latitudeString}{longitudeString}_surface";
                string heightMapPath = $"Assets/Textures/Height Maps/{heightMapName}.tif";

                //load texture
                Texture2D sourceHeightMap = AssetDatabase.LoadAssetAtPath<Texture2D>(heightMapPath);
                if (sourceHeightMap == null)
                {
                    Debug.LogError($"Texture at {heightMapPath} is null");
                    continue;
                }

                Graphics.Blit(sourceHeightMap, compressedHeightMapRT, heightMapCompressorMaterial);

                RenderTexture previousActive = RenderTexture.active;
                RenderTexture.active = compressedHeightMapRT;
                compressedHeightMap.ReadPixels(new Rect(0, 0, 3600, 3600), 0, 0);
                compressedHeightMap.Apply();
                RenderTexture.active = previousActive;

                int numHeightMapsInArray = 24 * j + gridX;
                heightMapArray.SetPixels(compressedHeightMap.GetPixels(), numHeightMapsInArray);
            }
        }
        heightMapArray.Apply();

        RenderTexture.ReleaseTemporary(compressedHeightMapRT);
        DestroyImmediate(compressedHeightMap);

        return heightMapArray;
    }
    [Button]
    public void PrecomputeHeightMapArrays()
    {
        heightMapCompressorMaterial = new Material(heightMapCompressor);
         
        try
        {
            EditorUtility.DisplayProgressBar("Height Map Precomputation", "Computing North Polar", 0f);
            Texture2DArray heightMapsNorthPolar = GetHeightMapArray("NorthPolar");
            EditorUtility.DisplayProgressBar("Height Map Precomputation", "Computing North Equatorial", 0.2f);
            Texture2DArray heightMapsNorthEquatorial = GetHeightMapArray("NorthEquatorial");
            EditorUtility.DisplayProgressBar("Height Map Precomputation", "Computing South Equatorial", 0.4f);
            Texture2DArray heightMapsSouthEquatorial = GetHeightMapArray("SouthEquatorial");
            EditorUtility.DisplayProgressBar("Height Map Precomputation", "Computing South Polar", 0.6f);
            Texture2DArray heightMapsSouthPolar = GetHeightMapArray("SouthPolar");

            string textureArraysPath = $"Assets/Precomputed Data/Texture Arrays";
            string heightMapsNorthPolarPath = $"{textureArraysPath}/heightMapsNorthPolar.asset";
            string heightMapsNorthEquatorialPath = $"{textureArraysPath}/heightMapsNorthEquatorial.asset";
            string heightMapsSouthEquatorialPath = $"{textureArraysPath}/heightMapsSouthEquatorial.asset";
            string heightMapsSouthPolarPath = $"{textureArraysPath}/heightMapsSouthPolar.asset";

            EditorUtility.DisplayProgressBar("Height Map Precomputation", "Deleting Old Assets", 0.8f);
            AssetDatabase.DeleteAsset(heightMapsNorthPolarPath);
            AssetDatabase.DeleteAsset(heightMapsNorthEquatorialPath);
            AssetDatabase.DeleteAsset(heightMapsSouthEquatorialPath);
            AssetDatabase.DeleteAsset(heightMapsSouthPolarPath);

            EditorUtility.DisplayProgressBar("Height Map Precomputation", "Creating New Assets", 0.9f);
            AssetDatabase.CreateAsset(heightMapsNorthPolar, heightMapsNorthPolarPath);
            AssetDatabase.CreateAsset(heightMapsNorthEquatorial, heightMapsNorthEquatorialPath);
            AssetDatabase.CreateAsset(heightMapsSouthEquatorial, heightMapsSouthEquatorialPath);
            AssetDatabase.CreateAsset(heightMapsSouthPolar, heightMapsSouthPolarPath);

            EditorUtility.SetDirty(heightMapsNorthPolar);
            EditorUtility.SetDirty(heightMapsNorthEquatorial);
            EditorUtility.SetDirty(heightMapsSouthEquatorial);
            EditorUtility.SetDirty(heightMapsSouthPolar);

            precomputedData.heightMapsNorthPolar = heightMapsNorthPolar;
            precomputedData.heightMapsNorthEquatorial = heightMapsNorthEquatorial;
            precomputedData.heightMapsSouthEquatorial = heightMapsSouthEquatorial;
            precomputedData.heightMapsSouthPolar = heightMapsSouthPolar;

            EditorUtility.SetDirty(precomputedData);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }
    private Texture2DArray GetSurfaceDataMapArray(string hemisphere)
    {
        int y = 0;
        if (hemisphere == "South")
            y = 1;

        Texture2DArray surfaceDataMapArray = new Texture2DArray(3600, 3600, 144, TextureFormat.R8, false, true);
        surfaceDataMapArray.wrapMode = TextureWrapMode.Clamp;
        surfaceDataMapArray.filterMode = FilterMode.Bilinear;
        surfaceDataMapArray.anisoLevel = 0;

        RenderTexture surfaceDataMapRT = RenderTexture.GetTemporary(3600, 3600, 0, RenderTextureFormat.R8, RenderTextureReadWrite.Linear);
        surfaceDataMapRT.wrapMode = TextureWrapMode.Clamp;
        surfaceDataMapRT.filterMode = FilterMode.Bilinear;
        surfaceDataMapRT.anisoLevel = 0;

        Texture2D surfaceDataMap = new Texture2D(3600, 3600, TextureFormat.R8, false, true);
        surfaceDataMap.wrapMode = TextureWrapMode.Clamp;
        surfaceDataMap.filterMode = FilterMode.Bilinear;
        surfaceDataMap.anisoLevel = 0;

        for (int j = 0; j < 6; j++)
        {
            int gridY = 6 * y + j;
            int latitude = Mathf.Abs(gridY - 6) * 15;
            bool isNorth = gridY - 6 <= 0;

            string latitudeString = $"{(isNorth ? "N" : "S")}{latitude:D2}";

            for (int gridX = 0; gridX < 24; gridX++)
            {
                int longitude = Mathf.Abs(gridX - 12) * 15;
                bool isWest = gridX - 12 < 0;
                string longitudeString = $"{(isWest ? "W" : "E")}{longitude:D3}";

                string waterMaskName = $"Water Mask {latitudeString}{longitudeString}";
                string waterMaskPath = $"Assets/Textures/Water Masks/{waterMaskName}.png";

                //load texture
                Texture2D waterMask = AssetDatabase.LoadAssetAtPath<Texture2D>(waterMaskPath);
                if (waterMask == null)
                {
                    Debug.LogError($"Texture at {waterMaskPath} is null");
                    continue;
                }

                Graphics.Blit(waterMask, surfaceDataMapRT, surfaceDataMapCompressorMaterial);

                RenderTexture previousActive = RenderTexture.active;
                RenderTexture.active = surfaceDataMapRT;
                surfaceDataMap.ReadPixels(new Rect(0, 0, 3600, 3600), 0, 0);
                surfaceDataMap.Apply();
                RenderTexture.active = previousActive;

                int numSurfaceDataMapsInArray = 24 * j + gridX;
                surfaceDataMapArray.SetPixels(surfaceDataMap.GetPixels(), numSurfaceDataMapsInArray);
            }
        }
        surfaceDataMapArray.Apply();

        RenderTexture.ReleaseTemporary(surfaceDataMapRT);
        DestroyImmediate(surfaceDataMap);

        return surfaceDataMapArray;
    }
    [Button]
    public void PrecomputeSurfaceDataMapArrays()
    {
        surfaceDataMapCompressorMaterial = new Material(surfaceDataMapCompressor);

        try
        {
            EditorUtility.DisplayProgressBar("Surface Data Map Precomputation", "Computing North", 0f);
            Texture2DArray surfaceDataMapsNorth = GetSurfaceDataMapArray("North");
            EditorUtility.DisplayProgressBar("Surface Data Map Precomputation", "Computing South", 0.6f);
            Texture2DArray surfaceDataMapsSouth = GetSurfaceDataMapArray("South");

            string textureArraysPath = $"Assets/Precomputed Data/Texture Arrays";
            string surfaceDataMapsNorthPath = $"{textureArraysPath}/surfaceDataMapsNorth.asset";
            string surfaceDataMapsSouthPath = $"{textureArraysPath}/surfaceDataMapsSouth.asset";

            EditorUtility.DisplayProgressBar("Surface Data Map Precomputation", "Deleting Old Assets", 0.8f);
            AssetDatabase.DeleteAsset(surfaceDataMapsNorthPath);
            AssetDatabase.DeleteAsset(surfaceDataMapsSouthPath);

            EditorUtility.DisplayProgressBar("Surface Data Map Precomputation", "Creating New Assets", 0.9f);
            AssetDatabase.CreateAsset(surfaceDataMapsNorth, surfaceDataMapsNorthPath);
            AssetDatabase.CreateAsset(surfaceDataMapsSouth, surfaceDataMapsSouthPath);

            EditorUtility.SetDirty(surfaceDataMapsNorth);
            EditorUtility.SetDirty(surfaceDataMapsSouth);

            precomputedData.surfaceDataMapsNorth = surfaceDataMapsNorth;
            precomputedData.surfaceDataMapsSouth = surfaceDataMapsSouth;

            EditorUtility.SetDirty(precomputedData);

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
        }
        finally
        {
            EditorUtility.ClearProgressBar();
        }
    }

    //main loops
    public void OnValidate()
    {
        precomputedData.earthLocalToWorldMatrix = ComputeEarthLocalToWorldMatrix();
    }
    private void Awake()
    {
        precomputedData.earthLocalToWorldMatrix = ComputeEarthLocalToWorldMatrix();

        heightMapCompressorMaterial = new Material(heightMapCompressor);
        surfaceDataMapCompressorMaterial = new Material(surfaceDataMapCompressor);
    }
    private void OnDisable()
    {
        DestroyImmediate(heightMapCompressorMaterial);
        DestroyImmediate(surfaceDataMapCompressorMaterial);
    }
}
