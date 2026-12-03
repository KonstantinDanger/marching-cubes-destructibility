public struct MapSize3DStruct : IMapSize3D
{
    public MapSize3DStruct(int width, int height, int depth, int chunkWidth, int chunkHeight, int chunkDepth, float isoLevel)
    {
        Width = width;
        Height = height;
        Depth = depth;
        ChunkWidth = chunkWidth;
        ChunkHeight = chunkHeight;
        ChunkDepth = chunkDepth;
        IsoLevel = isoLevel;
    }

    public int Width {get; private set;}
    public int Height {get; private set;}
    public int Depth {get; private set;}

    public int ChunkWidth {get; private set;}
    public int ChunkHeight { get; private set; }
    public int ChunkDepth {get; private set;}
    
    public float IsoLevel {get; private set;}
}
