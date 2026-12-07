using UnityEngine;

/**
 * Detects the surface type at a given position in the world.
 */
public static class SurfaceSampler 
{
    // Get the terrain mix at a given position.
    private static float[] GetTextureMix(Vector3 samplePosition, Terrain terrain)
    {
        Vector3 terrainPosition = terrain.transform.position;
        TerrainData terrainData = terrain.terrainData;
        
        // Sample position in relation to terrain alphamap
        int mapPosX = Mathf.RoundToInt((samplePosition.x - terrainPosition.x) / terrainData.size.x * terrainData.alphamapWidth);
        int mapPosZ = Mathf.RoundToInt((samplePosition.z - terrainPosition.z) / terrainData.size.z * terrainData.alphamapHeight);
        
        float[,,] splatMapData = terrainData.GetAlphamaps(mapPosX, mapPosZ, 1, 1);
        
        // Extract values into that cellmix
        float[] cellMix = new float[splatMapData.GetUpperBound(2) + 1];

        // Convert 3D array to 1D array
        for (int i = 0; i < cellMix.Length; i++)
        {
            cellMix[i] = splatMapData[0, 0, i];
        }

        return cellMix;
    }
    
    private static float[] GetTextureMix(Vector3 samplePosition, TerrainCollider terrainCollider)
    {
        Vector3 terrainPosition = terrainCollider.transform.position;
        TerrainData terrainData = terrainCollider.terrainData;
        
        // Sample position in relation to terrain alphamap
        int mapPosX = Mathf.RoundToInt((samplePosition.x - terrainPosition.x) / terrainData.size.x * terrainData.alphamapWidth);
        int mapPosZ = Mathf.RoundToInt((samplePosition.z - terrainPosition.z) / terrainData.size.z * terrainData.alphamapHeight);
        
        float[,,] splatMapData = terrainData.GetAlphamaps(mapPosX, mapPosZ, 1, 1);
        
        // Extract values into that cellmix
        float[] cellMix = new float[splatMapData.GetUpperBound(2) + 1];

        // Convert 3D array to 1D array
        for (int i = 0; i < cellMix.Length; i++)
        {
            cellMix[i] = splatMapData[0, 0, i];
        }

        return cellMix;
    }

    public static SurfaceAudioLibrary.SurfaceType GetSurfaceTypeFromTerrain(Vector3 samplePosition, Terrain terrain)
    {
        float[] cellMix = GetTextureMix(samplePosition, terrain);
        float strongestTexture = 0;
        int maxIndex = 0;
        for (int i = 0; i < cellMix.Length; i++)
        {
            if (cellMix[i] > strongestTexture)
            {
                strongestTexture = cellMix[i];
                maxIndex = i;
            }
        
        }

        string terrainName = terrain.terrainData.terrainLayers[maxIndex].name;
        return SurfaceAudioLibrary.TerrainNameToSurfaceType(terrainName);
    }

    public static SurfaceAudioLibrary.SurfaceType GetSurfaceTypeFromTerrain(Vector3 samplePosition, TerrainCollider terrainCollider)
    {
        float[] cellMix = GetTextureMix(samplePosition, terrainCollider);
        float strongestTexture = 0;
        int maxIndex = 0;
        for (int i = 0; i < cellMix.Length; i++)
        {
            if (cellMix[i] > strongestTexture)
            {
                strongestTexture = cellMix[i];
                maxIndex = i;
            }
        
        }

        string terrainName = terrainCollider.terrainData.terrainLayers[maxIndex].name;
        return SurfaceAudioLibrary.TerrainNameToSurfaceType(terrainName);
    }
    
}