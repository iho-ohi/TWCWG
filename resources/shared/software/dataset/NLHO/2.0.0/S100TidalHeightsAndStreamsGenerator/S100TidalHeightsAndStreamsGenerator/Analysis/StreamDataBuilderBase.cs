using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Interface;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public abstract class StreamDataBuilderBase : BuilderBase
    {
        /// <summary>
        /// 
        /// </summary>
        public virtual IStreamImporterBase? DataImporter { get; set; } = null;

        public abstract StreamDataContainer[] Analyze(StreamDataContainer[] instances);
        public abstract StreamDataContainer[] RoundValues(StreamDataContainer[] instances);
        public abstract Geometry? GetBoundingBox();
        public abstract Geometry? GetBoundingBox(StreamDataContainer[] instances);
        public abstract Geometry? GetBoundingBox(Dictionary<long, StreamDataItem[,]> instances);

        /// <summary>
        ///     Method regrids the input datagrids based on a target-x and -y size and interpolation type
        /// </summary>
        /// <param name="instances"></param>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <param name="interpolationType"></param>
        /// <returns></returns>
        public abstract StreamDataContainer[] ReGrid(StreamDataContainer[] instances, int sizeX, int sizeY, double lowerX, double lowerY, double upperX, double upperY, InterpolationType interpolationType);

        /// <summary>
        /// 
        /// </summary>
        /// <param name="timeInstances"></param>
        /// <param name="boundary"></param>
        /// <returns></returns>
        protected StreamDataContainer[] CropToBoundary(StreamDataContainer[] timeInstances, Geometry boundary)
        {
            if (timeInstances.Length > 0)
            {
                var newTimeInstances = new List<StreamDataContainer>();
                foreach (StreamDataContainer timeInstance in timeInstances)
                {
                    var minX = timeInstance.Grid2DData.GetLength(1);
                    var minY = timeInstance.Grid2DData.GetLength(0);
                    var maxX = -1;
                    var maxY = -1;

                    for (int y = 0; y < timeInstance.Grid2DData.GetLength(0); y++)
                    {
                        for (int x = 0; x < timeInstance.Grid2DData.GetLength(1); x++)
                        {
                            if (timeInstance.Grid2DData[y, x] != null)
                            {
                                var point = new NetTopologySuite.Geometries.Point(new Coordinate(timeInstance.Grid2DData[y, x].Longitude, timeInstance.Grid2DData[y, x].Latitude));
                                if (boundary.Contains(point))
                                {
                                    if (x < minX)
                                    {
                                        minX = x;
                                    }

                                    if (x > maxX)
                                    {
                                        maxX = x;
                                    }

                                    if (y < minY)
                                    {
                                        minY = y;
                                    }

                                    if (y > maxY)
                                    {
                                        maxY = y;
                                    }
                                }
                            }
                        }
                    }

                    // if no crop could be determined (i.e. the product falls outside of the specified crop boundary is one reason) the original series is returned
                    if (minX == timeInstance.Grid2DData.GetLength(1) &&
                        minY == timeInstance.Grid2DData.GetLength(0) &&
                        maxX == -1 &&
                        maxY == -1)
                    {
                        return timeInstances;
                    }

                    var croppedGrid = new StreamDataItem[maxY - minY, maxX - minX];
                    for (int y = minY; y < maxY; y++)
                    {
                        for (int x = minX; x < maxX; x++)
                        {
                            croppedGrid[y - minY, x - minX] = timeInstance.Grid2DData[y, x];
                        }
                    }

                    newTimeInstances.Add(new StreamDataContainer
                    {
                        Id = timeInstance.Id,
                        Grid2DData = croppedGrid,
                        LinearData = new List<StreamDataItem>(),
                        ReferenceTimePoints = timeInstance.ReferenceTimePoints,
                        TimeSeriesIsRelative = timeInstance.TimeSeriesIsRelative
                    });
                }

                return newTimeInstances.ToArray();
            }

            return timeInstances;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override string[] Requirements()
        {
            var requiredVariables = new List<string>();

            if (_templateXmlDocument != null)
            {
                XmlNode? xDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='xData']");
                if (xDataNode != null)
                {
                    var xDataString = xDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(xDataString))
                    {
                        requiredVariables.Add($"var:{xDataString}");
                    }
                }

                XmlNode? yDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='yData']");
                if (yDataNode != null)
                {
                    var yDataString = yDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(yDataString))
                    {
                        requiredVariables.Add($"var:{yDataString}");
                    }
                }

                XmlNode? timeDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='timeData']");
                if (timeDataNode != null)
                {
                    var timeDataString = timeDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(timeDataString))
                    {
                        requiredVariables.Add($"var:{timeDataString}");
                    }
                }

                XmlNode? velvDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='velvData']");
                if (velvDataNode != null)
                {
                    var velvDataString = velvDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(velvDataString))
                    {
                        requiredVariables.Add($"var:{velvDataString}");
                    }
                }

                XmlNode? veluDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='veluData']");
                if (veluDataNode != null)
                {
                    var veluDataString = veluDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(veluDataString))
                    {
                        requiredVariables.Add($"var:{veluDataString}");
                    }
                }

                XmlNode? sepDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='sepData']");
                if (sepDataNode != null)
                {
                    var sepDataString = sepDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(sepDataString))
                    {
                        requiredVariables.Add($"var:{sepDataString}");
                    }
                }

                XmlNode? veluAbsDataNode = _templateXmlDocument.DocumentElement?.SelectSingleNode($@"/Variables/Variable[@name='veluAbsData']");
                if (veluAbsDataNode != null)
                {
                    var veluAbsDataString = veluAbsDataNode.InnerText ?? "";
                    if (!String.IsNullOrEmpty(veluAbsDataString))
                    {
                        requiredVariables.Add($"var:{veluAbsDataString}");
                    }
                }
            }

            return requiredVariables.ToArray();
        }
    }
}
