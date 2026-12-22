using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Conversion
{
    public abstract class VerticalReferenceSystemConverterBase
    {
        

        public WaterLevelDataContainer[] Data { get; set; } = new WaterLevelDataContainer[0];
        public VerticalReferenceCorrectionGridItem[] CorrectionGrid { get; set; } = new VerticalReferenceCorrectionGridItem[0];
        
        public abstract bool ConvertToLAT();
        public abstract float[,] GetConversionMatrix(int xTransformedDim, int yTransformedDim, double lowerX, double lowerY, double upperX, double upperY, double stepX, double stepY, int radius = 5);
    }
}
