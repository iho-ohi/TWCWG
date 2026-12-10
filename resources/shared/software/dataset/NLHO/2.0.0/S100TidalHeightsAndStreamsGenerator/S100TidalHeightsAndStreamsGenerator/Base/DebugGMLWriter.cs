using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public class DebugGMLWriter
    {
        private List<(double x, double y)> _positions = new List<(double x, double y)> ();

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContainers"></param>
        /// <param name="whichContainter"></param>
        /// <returns></returns>
        public bool AddDataSet(StreamDataContainer[] dataContainers, int whichContainter = -1)
        {
            if (whichContainter == -1)
            {
                foreach (StreamDataContainer container in dataContainers)
                {
                    AddContainer (container);
                }
            }
            else
            {
                AddContainer(dataContainers[whichContainter]);
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataContainers"></param>
        /// <param name="whichContainter"></param>
        /// <returns></returns>
        public bool AddDataSet(WaterLevelDataContainer[] dataContainers, int whichContainter = -1)
        {
            if (whichContainter == -1)
            {
                foreach (WaterLevelDataContainer container in dataContainers)
                {
                    AddContainer(container);
                }
            }
            else
            {
                AddContainer(dataContainers[whichContainter]);
            }

            return true;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        private void AddContainer(StreamDataContainer container)
        {
            if (container.LinearData.Any())
            {
                foreach (StreamDataItem dataItem in container.LinearData)
                {
                    _positions.Add((dataItem.Longitude, dataItem.Latitude));
                }
            }
            else if (container.Grid2DData.GetLength(0) > 0 && container.Grid2DData.GetLength(1) > 0)
            {
                for (int y = 0; y < container.Grid2DData.GetLength(0); y++) // latitudes
                {
                    for (int x = 0; x < container.Grid2DData.GetLength(1); x++) // longitudes
                    {
                        _positions.Add((container.Grid2DData[y, x].Longitude, container.Grid2DData[y, x].Latitude));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="container"></param>
        private void AddContainer(WaterLevelDataContainer container)
        {
            if (container.LinearData.Any())
            {
                foreach (WaterLevelDataItem dataItem in container.LinearData)
                {
                    _positions.Add((dataItem.Longitude, dataItem.Latitude));
                }
            }
            else if (container.Grid2DData.GetLength(0) > 0 && container.Grid2DData.GetLength(1) > 0)
            {
                for (int y = 0; y < container.Grid2DData.GetLength(0); y++) // latitudes
                {
                    for (int x = 0; x < container.Grid2DData.GetLength(1); x++) // longitudes
                    {
                        _positions.Add((container.Grid2DData[y, x].Longitude, container.Grid2DData[y, x].Latitude));
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public bool CreateGMLFile()
        {
            NetTopologySuite.Geometries.Geometry? boundaryGeometry = null;
            foreach ((double x, double y) position in _positions)
            {
                var location = new Point(new Coordinate(position.x, position.y));
                if (boundaryGeometry == null)
                {
                    boundaryGeometry = location;
                }
                else
                {
                    boundaryGeometry = boundaryGeometry.Union(location).Envelope;
                }
            }


            var productStringWriter = new StringWriterWithEncoding(Encoding.UTF8);
            var writer = XmlWriter.Create(productStringWriter, new XmlWriterSettings { Encoding = Encoding.UTF8 });

            writer.WriteStartElement("nlho", "featureCollection", @"http://www.hydro.nl/gml");
            writer.WriteAttributeString("nlho", "creationDate", @"http://www.hydro.nl/gml", DateTime.Now.ToString());

            if (boundaryGeometry != null)
            {
                writer.WriteStartElement("gml", "boundedBy", @"http://www.opengis.net/gml");

                writer.WriteStartElement("gml", "Box", @"http://www.opengis.net/gml");
                writer.WriteAttributeString("srsName", "urn:ogc:def:crs:EPSG::4326");

                writer.WriteStartElement("gml", "coordinates", @"http://www.opengis.net/gml");
                writer.WriteAttributeString("decimal", ".");
                writer.WriteAttributeString("cs", ",");
                writer.WriteAttributeString("ts", " ");

                writer.WriteString(String.Format("{0},{1} {2},{3}",
                            boundaryGeometry.Envelope.Coordinates[0].Y.ToString(new CultureInfo("en-US")),
                            boundaryGeometry.Envelope.Coordinates[0].X.ToString(new CultureInfo("en-US")),
                            boundaryGeometry.Envelope.Coordinates[2].Y.ToString(new CultureInfo("en-US")),
                            boundaryGeometry.Envelope.Coordinates[2].X.ToString(new CultureInfo("en-US"))));

                writer.WriteEndElement(); // gml:coordinates
                writer.WriteEndElement(); // gml:Box
                writer.WriteEndElement(); // gml:boundedBy
            }

            foreach(var position in _positions)
            {
                writer.WriteStartElement("gml", "featureMember", @"http://www.opengis.net/gml");
                writer.WriteStartElement("nlho", "StreamPoint", @"http://www.hydro.nl/gml");
                writer.WriteStartElement("OBJNAM");
                writer.WriteString($"{position.x.ToString(new CultureInfo("en-US"))}, {position.y.ToString(new CultureInfo("en-US"))}");
                writer.WriteEndElement();

                writer.WriteStartElement("GEOM"); 
                writer.WriteStartElement("gml", "Point", @"http://www.opengis.net/gml");

                writer.WriteAttributeString("srsDimension", "2");
                writer.WriteAttributeString("srsName", "urn:ogc:def:crs:EPSG::4326");
                writer.WriteStartElement("gml", "pos", @"http://www.opengis.net/gml");

                writer.WriteString($"{position.y.ToString(new CultureInfo("en-US"))}, {position.x.ToString(new CultureInfo("en-US"))}");

                writer.WriteEndElement(); // of gml:pos
                writer.WriteEndElement(); // of gml:Point
                writer.WriteEndElement(); // of GEOM
                writer.WriteEndElement(); // of nlho:StreamPoint
                writer.WriteEndElement(); // featureMember
            }

            writer.WriteEndElement(); // nlho:featureCollection
            writer.Flush();

            var mainPath = Path.Combine(Path.GetTempPath(), "Satis-Debug");
            if (!Directory.Exists(mainPath))
            {
                Directory.CreateDirectory(mainPath);
            }

            var dateFolderPath = DateTime.Now.ToString().Replace(" ", "-").Replace(":", "-");
            if (!Directory.Exists(Path.Combine(mainPath, dateFolderPath)))
            {
                Directory.CreateDirectory(Path.Combine(mainPath, dateFolderPath));
            }

            var path = Path.Combine(mainPath, dateFolderPath, "Satis-Debug-output.gml");
            File.WriteAllText(path, productStringWriter.ToString());

            return true;
        }
    }
}
