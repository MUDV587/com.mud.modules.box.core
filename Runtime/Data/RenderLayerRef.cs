namespace MUD.Modules.Box
{
    public struct RenderLayerRef
    {
        public int SortingLayerId;
        public int SortingOrder;
        public float ZOffset;

        public RenderLayerRef(int sortingLayerId, int sortingOrder, float zOffset = 0f)
        {
            SortingLayerId = sortingLayerId;
            SortingOrder = sortingOrder;
            ZOffset = zOffset;
        }

        public static RenderLayerRef Default => new RenderLayerRef(0, 0, 0f);
    }

    public struct BoxLayering
    {
        public RenderLayerRef Fill;
        public RenderLayerRef Outline;

        public static BoxLayering Default => new BoxLayering
        {
            Fill = RenderLayerRef.Default,
            Outline = RenderLayerRef.Default,
        };

        public static BoxLayering SplitByOrder(int sortingLayerId, int fillOrder, int outlineOrder, float fillZ = 0f, float outlineZ = 0f)
        {
            return new BoxLayering
            {
                Fill = new RenderLayerRef(sortingLayerId, fillOrder, fillZ),
                Outline = new RenderLayerRef(sortingLayerId, outlineOrder, outlineZ),
            };
        }
    }
}
