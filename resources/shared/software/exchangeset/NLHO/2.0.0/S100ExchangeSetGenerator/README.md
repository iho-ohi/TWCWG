# Introduction 
The Exchangeset Generator is still a work in progress. It currently has implementations for S-101, S-102, S-122, S-123 and S-131. S-127 will be added shortly. There's also a placeholder for
S-104 and S-111. They will be implemented in the near future with moved code from the S100TidalHeightsAndStreamsGenerator. Currently the S100TidalHeightsAndStreamsGenerator has its own
exchange generation but in the next version of that Nuget this will be moved to the S100ExchangesetGenerator. 

The general purpose of the S100ExchangesetGenerator is to have a Nuget library that can be used in production software to generate S100 exchangesets where it expects the data files and 
the associated metadata as inputs. This is needed to be able to generate the exchangesets. In a number of cases metadata will be retrieved from the data files themselves and in some
cases this is used to override the provided metadata. 

# Getting Started
The main thing is use the Nuget package in your solution. To access the functionality one has to instantiate the relevant ExchangesetGenerator. For S-101 this is for example the 
S101ExchangeSetGenerator. There are two methods that are relevant when the ExchangeSetGenerator has been instantiated. Those are:

bool Generate(string[] dataFiles, Dictionary<string, string> attributes)
IS100_ExchangeCatalogue? LoadFromExchangeSet(string fileName)

* The method Generate() creates an exchangeset from the given data files and its associated attributes
* The method LoadFromExchangeSet() loads an external exchangeset into its internal storage which then can be used for manipulation. After manipulation the method Generate() can then 
be used to save the exchangeset at the location specified by its property BasePath. It generates a fully compliant exchangeset optionally accompanied by a feature catalog.

Other relevant methods in every ExchangeSetGenerator are:

* void Reset. This resets the underlying metadata storage for reinitialization purposes
* bool IsValidDataFile(). This tests if the specified datafile is a valid data file (for the specific ExchangesetGenerator)

An example of use of the S101ExchangeSetGenerator is the following piece of code:

[code]
using NetTopologySuite.Geometries;
using S100ExchangeSetGenerator.Base;
using S100ExchangeSetGenerator.Generators;
using S100ExchangeSetGenerator.Types;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using Satet.Exceptions;
using System;
using System.Collections.Generic;

namespace Satet.Model
{
    public class S101Generator : GeneratorBase
    {
        private S100ExchangeSetGenerator.Generators.GeneratorBase? _exchangeSetGenerator = null;

        /// <summary>
        ///     First mode, a collection of files that need to be wrapped in an exchangeset
        /// </summary>
        public string[] FileNames { get; set; } = [];

        /// <summary>
        ///     Get the bounding box extending over all files
        /// </summary>
        public override Geometry? BoundingBox
        {
            get
            {
                if (FileNames.Length != 0)
                {
                    var polygons = new List<Polygon>();
                    foreach (var fileName in FileNames)
                    {
                        var boundary = S101Parser.GetBoundingBoxFromFile(fileName);
                        var polygon = new Polygon(new LinearRing([new Coordinate(boundary.minLon, boundary.minLat), new Coordinate(boundary.maxLon, boundary.maxLat)]));
                        polygons.Add(polygon);
                    }

                    var polygonCollection = new GeometryCollection([.. polygons]);
                    return polygonCollection.Envelope.Boundary;
                }

                return default;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Close()
        {
            FileNames = [];
            _exchangeSetGenerator = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        /// <exception cref="NotImplementedException"></exception>
        public override VariableDefinition[] GetVariables()
        {
            throw new NotImplementedException();
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Open()
        {
            _exchangeSetGenerator = new S101ExchangeSetGenerator();

            if (InputFilePath.Contains(','))
            {
                FileNames = InputFilePath.Split(',');
            }
            else
            {
                FileNames = [InputFilePath];
            }

            if (FileNames.Length == 1 && FileNames[0].ToUpper().EndsWith("CATALOG.XML"))
            {
                Exchangeset = _exchangeSetGenerator.LoadFromExchangeSet(FileNames[0]) as S101_ExchangeCatalogue;
                if (Exchangeset != null)
                {
                    if (Exchangeset.ProductSpecification != null && !Exchangeset.ProductSpecification.ProductIdentifier.Replace(" ", "").Replace("-", "").Equals("S101"))
                    {
                        throw new WrongProductTypeException($"Exchangeset belongs to an '{Exchangeset.ProductSpecification.ProductIdentifier}' type of product. Can't process!");
                    }

                    ExchangeSetName = Exchangeset.Identifier.Identifier;
                    NamespaceManager = _exchangeSetGenerator.NamespaceManager;
                }
            }
            else
            {
                foreach (var fileName in FileNames)
                {
                    if (!_exchangeSetGenerator.IsValidDataFile(fileName))
                    {
                        throw new WrongProductTypeException($"File with name '{fileName}' is of the wrong type!");
                    }
                }
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override bool Start()
        {
            if (_exchangeSetGenerator == null)
            {
                try
                {
                    Open();
                }
                catch (WrongProductTypeException)
                {
                    return false;
                }
            }

            if (_exchangeSetGenerator != null)
            {
                _exchangeSetGenerator.BasePath = BasePath;
                _exchangeSetGenerator.ProducerCode = ProducerCode;
                _exchangeSetGenerator.UserDecidedName = UserDecidedObjectName;
                _exchangeSetGenerator.Region = AreaOfInterest;
                _exchangeSetGenerator.ExportFeatureCatalog = ExportFeatureCatalog;

                return _exchangeSetGenerator.Generate(FileNames, MetadataAttributes);
            }

            return false;
        }
    }
}
[/code]