using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Importers;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class LinearStreamBuilderBase : StreamDataBuilderBase
    {
        public virtual float NO_DATA { get; set; } = -9999f;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override StreamDataContainer[] Analyze(StreamDataContainer[] instances)
        {
            return instances; // no analysis is currently done!
        }

        /// <summary>
        ///     Method regrids the input datagrids based on a target-x and -y size and interpolation type
        /// </summary>
        /// <param name="instances"></param>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <param name="interpolationType"></param>
        /// <returns></returns>
        public override StreamDataContainer[] ReGrid(StreamDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType)
        {
            var stepY = (upperY - lowerY) / (sizeY - 1);
            var stepX = (upperX - lowerX) / (sizeX - 1);

            foreach (StreamDataContainer instance in instances)
            {
                StreamDataItem[,] newGrid =
                    GridExtensions.CreateAndFillGrid<StreamDataItem>(sizeX, sizeY, lowerX, lowerY, stepX, stepY, instance.Grid2DData[0, 0].TimeStamp, NO_DATA, NO_DATA, NO_DATA);

                int xDim = instance.Grid2DData.GetLength(1);
                int yDim = instance.Grid2DData.GetLength(0);

                for (int y = 0; y < yDim; y++) // latitudes
                {
                    for (int x = 0; x < xDim; x++) // longitudes
                    {
                        var indexes =
                            GridExtensions.GetGridCell(instance.Grid2DData[y, x].Latitude, instance.Grid2DData[y, x].Longitude, lowerY, lowerX, upperY, upperX, stepY, stepX);

                        if (newGrid[indexes.y, indexes.x].Assigned)
                        {
                            if (newGrid[indexes.y, indexes.x].Direction != NO_DATA && instance.Grid2DData[y, x].Direction != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Direction = newGrid[indexes.y, indexes.x].Direction + instance.Grid2DData[y, x].Direction / 2f;
                            }

                            if (newGrid[indexes.y, indexes.x].DirectionNeap != NO_DATA && instance.Grid2DData[y, x].DirectionNeap != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].DirectionNeap = newGrid[indexes.y, indexes.x].DirectionNeap + instance.Grid2DData[y, x].DirectionNeap / 2f;
                            }

                            if (newGrid[indexes.y, indexes.x].DirectionSpring != NO_DATA && instance.Grid2DData[y, x].DirectionSpring != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].DirectionSpring = newGrid[indexes.y, indexes.x].DirectionSpring + instance.Grid2DData[y, x].DirectionSpring / 2f;
                            }

                            if (newGrid[indexes.y, indexes.x].Speed != NO_DATA && instance.Grid2DData[y, x].Speed != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].Speed = newGrid[indexes.y, indexes.x].Speed + instance.Grid2DData[y, x].Speed / 2f;
                            }

                            if (newGrid[indexes.y, indexes.x].SpeedNeap != NO_DATA && instance.Grid2DData[y, x].SpeedNeap != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].SpeedNeap = newGrid[indexes.y, indexes.x].SpeedNeap + instance.Grid2DData[y, x].SpeedNeap / 2f;
                            }

                            if (newGrid[indexes.y, indexes.x].SpeedSpring != NO_DATA && instance.Grid2DData[y, x].DirectionSpring != NO_DATA)
                            {
                                newGrid[indexes.y, indexes.x].SpeedSpring = newGrid[indexes.y, indexes.x].SpeedSpring + instance.Grid2DData[y, x].SpeedSpring / 2f;
                            }
                        }
                        else
                        {
                            newGrid[indexes.y, indexes.x] = instance.Grid2DData[y, x];
                            newGrid[indexes.y, indexes.x].Assigned = true;
                        }
                    }
                }

                instance.Grid2DData = newGrid;
            }

            return instances;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override StreamDataContainer[] RoundValues(StreamDataContainer[] instances)
        {
            foreach (StreamDataContainer station in instances)
            {
                if (station.Grid2DData?.Length > 0)
                {
                    foreach (var gridItem in station.Grid2DData)
                    {
                        gridItem.Direction = (float)Math.Round(gridItem.Direction, 1);
                        gridItem.Speed = (float)Math.Round(gridItem.Speed, 2);
                    }
                }

                if (station.LinearData?.Count > 0)
                {
                    foreach (var dataItem in station.LinearData)
                    {
                        dataItem.Direction = (float)Math.Round(dataItem.Direction, 1);
                        dataItem.Speed = (float)Math.Round(dataItem.Speed, 2);
                    }
                }
            }

            return instances;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="instances"></param>
        /// <returns></returns>
        public override Geometry? GetBoundingBox(StreamDataContainer[] instances)
        {
            List<NetTopologySuite.Geometries.Point> points = new();

            foreach (StreamDataContainer timeInstance in instances)
            {
                foreach (StreamDataItem item in timeInstance.LinearData)
                {
                    var point = new NetTopologySuite.Geometries.Point(new Coordinate(item.Longitude, item.Latitude));
                    points.Add(point);
                }
            }

            var pointCollection = new GeometryCollection(points.ToArray());
            if (points.Count > 1)
            {
                return pointCollection.Envelope.Buffer(0.01).Boundary;
            }
            else if (points.Count == 1)
            {
                return points[0].Buffer(0.01).Envelope.Boundary;
            }

            return null;
        }

        /// <summary>
        ///     Initializes the builder
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string xmlTemplateName)
        {
            if (!String.IsNullOrEmpty(xmlTemplateName))
            {
                _templateXmlDocument = new XmlDocument();
                if (xmlTemplateName.Contains(':'))
                {
                    _templateXmlDocument.Load(xmlTemplateName);
                }
                else
                {
                    _templateXmlDocument.Load($@"NetCDF_Config\{xmlTemplateName}");
                }
            }
        }

        /// <summary>
        ///     Initializes the builder
        /// </summary>
        /// <param name="inputFileName"></param>
        /// <param name="xmlTemplateName"></param>
        public override void Initialize(string inputFileName, string xmlTemplateName)
        {
            Initialize(xmlTemplateName);

            DataImporter ??= new NiozCdfDataImporter();
            ((NiozCdfDataImporter)DataImporter).CdfTemplateXmlDocument = _templateXmlDocument;
            DataImporter.AddFile(inputFileName);
        }

    }
}
