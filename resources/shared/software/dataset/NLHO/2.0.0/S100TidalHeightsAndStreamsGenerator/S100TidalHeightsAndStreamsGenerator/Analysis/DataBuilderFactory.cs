using NetTopologySuite.Geometries;
using S100TidalHeightsAndStreamsGenerator.Evaluation;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public class DataBuilderFactory
    {
        /// <summary>
        ///     Create the specified Builder and inject the template and/or the boundary
        /// </summary>
        /// <param name="typeOfBuilder"></param>
        /// <param name="minLat"></param>
        /// <param name="minLon"></param>
        /// <param name="maxLat"></param>
        /// <param name="maxLon"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentException"></exception>
        public virtual BuilderBase? Create(Type typeOfBuilder, double minLat = -1.0, double minLon = -1.0, double maxLat = -1.0, double maxLon = -1.0)
        {
            Geometry? boundaryGeometry = null;
            if (!minLon.AboutEquals(-1.0) && !minLat.AboutEquals(-1.0) && !maxLon.AboutEquals(-1.0) && !maxLat.AboutEquals(-1.0))
            {
                if (minLon > maxLon || minLat > maxLat)
                {
                    throw new ArgumentException("Invalid bounding box coordinates.");
                }

                if (minLon.AboutEquals(maxLon) || minLat.AboutEquals(maxLat))
                {
                    throw new ArgumentException("Invalid bounding box coordinates.");
                }

                var envelope = new Envelope(minLon, maxLon, minLat, maxLat);
                var geometryFactory = new GeometryFactory();
                boundaryGeometry = geometryFactory.ToGeometry(envelope);
            }

            var builder = Activator.CreateInstance(typeOfBuilder) as BuilderBase;
            if (builder != null)
            {
                builder.FilterBoundary = boundaryGeometry;
                return builder;
            }

            return null;
        }

        /// <summary>
        ///     Create a DataBuilder to process the data.
        /// </summary>
        /// <param name="productType">Type of Product (S104, S111)</param>
        /// <param name="dataCodingFormat">Data Coding Format (DCF1, DCF2, DCF3, DCF4, DCF8)</param>
        /// <param name="inputFileName">name of the file to parse</param>
        /// <param name="xmlTemplateName">Name of the template that has instructions on how to transform the input data</param>
        /// <param name="minLat">boundary expressed in min and max lat/lon-s</param>
        /// <param name="minLon">boundary expressed in min and max lat/lon-s</param>
        /// <param name="maxLat">boundary expressed in min and max lat/lon-s</param>
        /// <param name="maxLon">boundary expressed in min and max lat/lon-s</param>
        /// <param name="hp33Path">hp33Path</param>
        /// <param name="xmlTransformerFileName">xmlTransformer</param>
        /// <returns></returns>
        public virtual BuilderBase? Create(ProductType productType, DataCodingFormat dataCodingFormat, string inputFileName, string xmlTemplateName = "", double minLat = -1.0, double minLon = -1.0, double maxLat = -1.0, double maxLon = -1.0, string hp33Path = "", string xmlTransformerFileName = "")
        {
            Geometry? boundaryGeometry = null;
            if (!minLon.AboutEquals(-1.0) && !minLat.AboutEquals(-1.0) && !maxLon.AboutEquals(-1.0) && !maxLat.AboutEquals(-1.0))
            {
                if (minLon > maxLon || minLat > maxLat)
                {
                    throw new ArgumentException("Invalid bounding box coordinates.");
                }

                if (minLon.AboutEquals(maxLon) || minLat.AboutEquals(maxLat))
                {
                    throw new ArgumentException("Invalid bounding box coordinates.");
                }

                var envelope = new Envelope(minLon, maxLon, minLat, maxLat);
                var geometryFactory = new GeometryFactory();
                boundaryGeometry = geometryFactory.ToGeometry(envelope);
            }

            switch (dataCodingFormat)
            {
                case DataCodingFormat.DCF1:
                case DataCodingFormat.DCF8:
                    if (inputFileName.ToUpper().EndsWith(".XML"))
                    {
                        var builder = new HP33TidalStreamsStationDataBuilder
                        {
                            Hp33DataPath = hp33Path,
                            XmlTransformFileName = xmlTransformerFileName
                        };
                        builder.Initialize(inputFileName, "");
                        if (builder.IsValidXml)
                        {
                            return builder;
                        }
                    }
                    else if (inputFileName.ToUpper().EndsWith(".NC") || inputFileName.ToUpper().EndsWith(".CDF"))
                    {
                    }
                    else if (inputFileName.ToUpper().EndsWith(".TXT") || inputFileName.ToUpper().EndsWith(".CSV"))
                    {
                    }
                    break;

                case DataCodingFormat.DCF2:
                case DataCodingFormat.DCF3:
                    if (productType.Equals(ProductType.S104))
                    {
                        if (inputFileName.ToUpper().EndsWith(".XML"))
                        {

                        }
                        else if (inputFileName.ToUpper().EndsWith(".NC") || inputFileName.ToUpper().EndsWith(".CDF"))
                        {
                            var evaluator = new WaterLevelCdfDataEvaluator();
                            evaluator.Initialize(inputFileName, xmlTemplateName);
                            return evaluator.RetrieveBuilder(inputFileName, productType, dataCodingFormat, true, true, boundaryGeometry, xmlTemplateName);
                        }
                        else if (inputFileName.ToUpper().EndsWith(".TXT") || inputFileName.ToUpper().EndsWith(".CSV"))
                        {
                        }
                    }
                    else if (productType.Equals(ProductType.S111))
                    {
                        if (inputFileName.ToUpper().EndsWith(".XML"))
                        {
                            var evaluator = new StreamXmlDataEvaluator();
                            var builder = evaluator.RetrieveBuilder(inputFileName, null);
                            if (builder != null)
                            {
                                builder.DataCodingFormat = dataCodingFormat;
                                return builder;
                            }
                        }
                        else if (inputFileName.ToUpper().EndsWith(".TXT") || inputFileName.ToUpper().EndsWith(".CSV"))
                        {
                            var streamCsvGridDataEvaluator = new StreamCsvGridDataEvaluator();
                            streamCsvGridDataEvaluator.Initialize(inputFileName, xmlTemplateName);
                            var builder = streamCsvGridDataEvaluator.RetrieveBuilder(inputFileName, xmlTemplateName, true, boundaryGeometry);
                            return builder;
                        }
                        else if (inputFileName.ToUpper().EndsWith(".NC") || inputFileName.ToUpper().EndsWith(".CDF"))
                        {
                            var evaluator = new StreamCdfGridDataEvaluator();
                            evaluator.Initialize(inputFileName, xmlTemplateName);

                            switch (dataCodingFormat)
                            {
                                case DataCodingFormat.DCF2:
                                    return evaluator.RetrieveBuilder(inputFileName, productType, dataCodingFormat, true, true, boundaryGeometry, xmlTemplateName);

                                case DataCodingFormat.DCF3:
                                    return evaluator.RetrieveBuilder(inputFileName, productType, dataCodingFormat, false, true, boundaryGeometry, xmlTemplateName);

                                case DataCodingFormat.DCF4:
                                    return new NiozLinearStreamDataBuilder();
                            }
                        }
                    }
                    break;

                case DataCodingFormat.DCF4:
                    if (inputFileName.ToUpper().EndsWith(".XML"))
                    {

                    }
                    else if (inputFileName.ToUpper().EndsWith(".NC") || inputFileName.ToUpper().EndsWith(".CDF"))
                    {
                    }
                    else if (inputFileName.ToUpper().EndsWith(".TXT") || inputFileName.ToUpper().EndsWith(".CSV"))
                    {
                    }
                    break;

            }

            return default;
        }

        /// <summary>
        ///     Create a DataBuilder to process the data. Only to be used for creating DCF2 or DCF3 based grid output products!
        /// </summary>
        /// <param name="inputFileName">name of the file to parse</param>
        /// <param name="xmlTemplateName">Name of the template that has instructions on how to transform the input data</param>
        /// <param name="createRegularGrid">What grid type will you create? Regular or Non Regular?</param>
        /// <param name="minLat">boundary expressed in min and max lat/lon-s</param>
        /// <param name="minLon">boundary expressed in min and max lat/lon-s</param>
        /// <param name="maxLat">boundary expressed in min and max lat/lon-s</param>
        /// <param name="maxLon">boundary expressed in min and max lat/lon-s</param>
        /// <param name="relativeTimeSeries">if set to true timeseries in the builder should be relative. It also requires an extra datasource for absolute timeseries reference!</param>
        /// <returns></returns>
        public virtual BuilderBase? Create(string inputFileName, string xmlTemplateName = "", bool? createRegularGrid = true, double minLat = -1.0, double minLon = -1.0, double maxLat = -1.0, double maxLon = -1.0, bool relativeTimeSeries = false)
        {
            if (inputFileName.ToUpper().EndsWith(".XML"))
            {
                var streamXmlDataEvaluator = new StreamXmlDataEvaluator();
                streamXmlDataEvaluator.Initialize(inputFileName, xmlTemplateName);

                var builder = streamXmlDataEvaluator.RetrieveBuilder(inputFileName, createRegularGrid);
                if (builder != null)
                {
                    return builder;
                }
            }
            else if (inputFileName.ToUpper().EndsWith(".TXT") || inputFileName.ToUpper().EndsWith(".CSV"))
            {
                var streamCsvGridDataEvaluator = new StreamCsvGridDataEvaluator();
                streamCsvGridDataEvaluator.Initialize(inputFileName, xmlTemplateName);

                Geometry? boundaryGeometry = null;

                if (!minLon.AboutEquals(-1.0) && !minLat.AboutEquals(-1.0) && !maxLon.AboutEquals(-1.0) && !maxLat.AboutEquals(-1.0))
                {
                    if (minLon > maxLon || minLat > maxLat)
                    {
                        throw new ArgumentException("Invalid bounding box coordinates.");
                    }

                    if (minLon.AboutEquals(maxLon) || minLat.AboutEquals(maxLat))
                    {
                        throw new ArgumentException("Invalid bounding box coordinates.");
                    }

                    var envelope = new Envelope(minLon, maxLon, minLat, maxLat);
                    var geometryFactory = new GeometryFactory();
                    boundaryGeometry = geometryFactory.ToGeometry(envelope);
                }

                var builder = streamCsvGridDataEvaluator.RetrieveBuilder(inputFileName, xmlTemplateName, true, boundaryGeometry);
                return builder;
            }
            else if (inputFileName.ToUpper().EndsWith(".NC") || inputFileName.ToUpper().EndsWith(".CDF"))
            {
                Geometry? boundaryGeometry = null;

                if (!minLon.AboutEquals(-1.0) && !minLat.AboutEquals(-1.0) && !maxLon.AboutEquals(-1.0) && !maxLat.AboutEquals(-1.0))
                {
                    if (minLon > maxLon || minLat > maxLat)
                    {
                        throw new ArgumentException("Invalid bounding box coordinates.");
                    }

                    if (minLon.AboutEquals(maxLon) || minLat.AboutEquals(maxLat))
                    {
                        throw new ArgumentException("Invalid bounding box coordinates.");
                    }

                    var envelope = new Envelope(minLon, maxLon, minLat, maxLat);
                    var geometryFactory = new GeometryFactory();
                    boundaryGeometry = geometryFactory.ToGeometry(envelope);
                }

                var linearStreamEvaluator = new LinearStreamCdfDataEvaluator();
                linearStreamEvaluator.Initialize(inputFileName, xmlTemplateName);

                var builder = linearStreamEvaluator.RetrieveBuilder(inputFileName, xmlTemplateName);
                if (builder != null)
                {
                    return builder;
                }

                var streamEvaluator = new StreamCdfGridDataEvaluator();
                streamEvaluator.Initialize(inputFileName, xmlTemplateName);

                builder = streamEvaluator.RetrieveBuilder(inputFileName, xmlTemplateName, createRegularGrid == true, boundaryGeometry);
                if (builder != null)
                {
                    return builder;
                }

                var waterLevelEvaluator = new WaterLevelCdfDataEvaluator();
                waterLevelEvaluator.Initialize(inputFileName, xmlTemplateName);

                builder = waterLevelEvaluator.RetrieveBuilder(inputFileName, xmlTemplateName, createRegularGrid == true, boundaryGeometry);
                if (builder != null)
                {
                    return builder;
                }
            }

            return null;
        }
    }
}
