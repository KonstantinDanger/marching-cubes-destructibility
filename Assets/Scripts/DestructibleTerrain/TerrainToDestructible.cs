using Assets.Scripts.Infrastructure;
using Scripts.MarchingCubes;
using UnityEngine;
using static UnityEngine.UI.GridLayoutGroup;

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
                Helpers.CreateDummyPointAt(new Vector3(x, heightPosition, z), 0.3f, Color.black, transform);
                _densityMap[x, heightPosition, z] = 1;
            }
        }

        meshGenerator.Generate(_densityMap);

        //TerrainData data = _terrain.terrainData;

        //int width = Mathf.RoundToInt(data.size.x) + 1;
        //int depth = Mathf.RoundToInt(data.size.z) + 1;
        //int height = Mathf.RoundToInt(data.size.y) + 1;

        //IMapSize3D mapSize = new MapSize3DStruct(width, height, depth, _chunkWidth, _chunkHeight, _chunkDepth, 0);

        //float[,] heightmap = data.GetHeights(0, 0, data.heightmapResolution, data.heightmapResolution);

        //MarchingCubesMeshGenerator meshGenerator = new(mapSize, _terrain.materialTemplate);

        //_densityMap = new float[width, depth, height];

        //for (int z = 0; z < depth; z++)
        //{
        //    for (int x = 0; x < width; x++)
        //    {
        //        int heightPosition = Mathf.RoundToInt(heightmap[x, z] * height);
        //        _densityMap[x, heightPosition, z] = 1;
        //    }
        //}

        //meshGenerator.Generate(_densityMap);
    }
}
