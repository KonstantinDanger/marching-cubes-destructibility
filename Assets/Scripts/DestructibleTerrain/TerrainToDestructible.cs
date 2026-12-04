using Assets.Scripts.Infrastructure;
using Scripts.MarchingCubes;
using UnityEngine;

public class TerrainToDestructible : MonoBehaviour
{
    [SerializeField] private Terrain _terrain;

    [SerializeField] private int _chunkWidth = 20;
    [SerializeField] private int _chunkHeight = 20;
    [SerializeField] private int _chunkDepth = 20;

    private float[,,] _densityMap;

    private void OnValidate()
    {
        TryGetComponent(out _terrain);
    }

    [ContextMenu("Convert to destructible")]
    public void Convert()
    {
        TerrainData data = _terrain.terrainData;

        int width = Mathf.RoundToInt(data.size.x) + 1;
        int depth = Mathf.RoundToInt(data.size.z) + 1;
        int height = Mathf.RoundToInt(data.size.y) + 1;

        IMapSize3D mapSize = new MapSize3DStruct(width, height, depth, _chunkWidth, _chunkHeight, _chunkDepth, 0f);

        MarchingCubesMeshGenerator meshGenerator = new(mapSize, _terrain.materialTemplate);

        _densityMap = new float[width, height, depth];

        for (int z = 0; z < depth; z++)
        {
            for (int x = 0; x < width; x++)
            {
                int heightPosition = Mathf.FloorToInt(_terrain.SampleHeight(new(x, 0, z)));

                for (int y = 0; y <= heightPosition; y++)
                {
                    _densityMap[x, y, z] = 1;
                }

                //Helpers.CreateDummyPointAt(new Vector3(x, heightPosition, z), 0.3f, Color.black, transform);
            }
        }

        meshGenerator.Generate(_densityMap);
    }
}
