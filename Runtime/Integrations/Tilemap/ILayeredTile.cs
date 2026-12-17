namespace HHG.Common.Runtime
{
    public interface ILayeredTile
    {
        public int TileLayer { get; }
    }

    public static class ITileLayerExtensions
    {
        public static bool HasTileLayer(this ILayeredTile tile, int tileLayer)
        {
            return tile.TileLayer == tileLayer;
        }

        public static bool HasTileLayer(this ILayeredTile tile, TileLayerAsset tileLayer)
        {
            return tile.TileLayer == tileLayer;
        }
    }
}