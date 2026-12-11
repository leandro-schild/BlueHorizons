using UnityEngine;

[CreateAssetMenu(fileName = "PrecomputedData", menuName = "Simulation/PrecomputedData")]
public class PrecomputedData : ScriptableObject
{
    //texture arrays
    [Header("Texture Arrays")]
    public Texture2DArray baseColorTexturesNorth;
    public Texture2DArray baseColorTexturesSouth;
    public Texture2DArray lightMapsNorth;
    public Texture2DArray lightMapsSouth;
    public Texture2DArray heightMapsNorthPolar;
    public Texture2DArray heightMapsNorthEquatorial;
    public Texture2DArray heightMapsSouthEquatorial;
    public Texture2DArray heightMapsSouthPolar;
    public Texture2DArray surfaceDataMapsNorth;
    public Texture2DArray surfaceDataMapsSouth;

    //values
    [Header("Values")]
    public Matrix4x4 earthLocalToWorldMatrix;
}
