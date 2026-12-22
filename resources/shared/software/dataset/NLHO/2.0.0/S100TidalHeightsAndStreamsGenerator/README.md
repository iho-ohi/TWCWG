# Brief Introduction to Using the S100TidalHeightsAndStreamsGenerator 
The library can be incorporated into other Visual Studio solutions as a NuGet package, provided that the target solution supports .NET 7.0.
The S100TidalHeightsAndStreamsGenerator library comprises several components, as listed below:
1.	Analysis
2.	Evaluation
3.	Importers
4.	ProductWriters
These are the principal components governing the operation of the library. Each is described in the following sections.

# Analysis
The Analysis component contains the various Builders. Each Builder implements the logic required to analyse an input dataset and transform it into an internal dataset. The naming conventions reflect a hierarchical structure, as illustrated in the following diagram:

![](S100TidalHeightsAndStreamsGenerator.png)

All Builders derive from BuilderBase. Three principal categories of Builders are provided: those handling station-oriented data, stream-oriented data and water-level-oriented data.

# Station-Oriented Data
This category of Builders is intended for the DCF1 and DCF8 variants of S-104 (and potentially S-105) and S-111. These files contain time series rather than generated grids. The Builders in this category provide the corresponding functionality.

# Stream-Oriented Data
This category of Builders is specifically intended for the S-111 standard. It comprises two sub-implementations: StreamGridDataBuilderBase and LinearStreamBuilderBase. The former supports the generation of S-111 files using DCF2 and DCF3, while the latter supports DCF4.

# Water-Level-Oriented Data
Builders in this category generate S-104 files. As S-104 currently defines only one DCF, only a grid-oriented implementation, named WaterlevelGridDataBuilderBase, has been developed.
Each concrete Builder implementation derives from one of the BuilderBase classes described above. Its name generally indicates the corresponding base class. For example, NonRegularToRegularGrid2DStreamDataBuilder derives from StreamGridDataBuilderBase, whereas RegularToRegularGrid2DWaterLevelDataBuilder derives from WaterLevelGridDataBuilderBase.
The naming convention is designed to convey the purpose of each Builder as clearly as possible. The general pattern is [input]To[output][dimensionality][Streams/WaterLevel]DataBuilder. NonRegular indicates that the input consists of a point cloud, whereas Regular denotes an expected regular grid. The same distinction applies to the output: NonRegular refers to DCF3 grid variants, while Regular refers to DCF2 grid variants.

# Internal Structure of a Builder
The internal structure of a Builder encompasses two principal operations, implemented by the following methods:
•	Analyze()
•	ParseData()
As its name suggests, Analyze() performs analysis after the data have been loaded. For grid operations, this may involve creating or transforming a grid. For Relative Builders, it may also include preparatory operations for generating time series. ParseData() reads the input data into a data source represented in a standardised internal format. To achieve this, it uses Importer objects from the third component category, Importers.
In addition, each Builder provides an orchestration method named Process(). This is the primary entry point for the Builder and ensures that its workflow is executed in the correct sequence.

# Evaluation
In principle, the S100TidalHeightsAndStreamsGenerator library can be used independently of the Evaluation component. Nevertheless, this component has been included for convenience. DataBuilderFactory enables a suitable Builder implementation to be instantiated efficiently on the basis of a set of parameters. To do so, it uses logic provided by the Evaluation component, which evaluates the configuration of each Builder together with data from the input source.

# Importers
Because input data can vary considerably, the S100TidalHeightsAndStreamsGenerator library includes a dedicated set of import mechanisms. These are organised by application and file format. In terms of application, Stream refers to S-111 and WaterLevel to S-104. The file format identifies the type of source file. The library currently recognises three formats: CDF, XML and CSV. It should be noted, however, that support is not equally comprehensive for every format. Some Importers provide a CDF implementation but have no corresponding XML or CSV implementation, for example.

# ProductWriters
ProductWriters comprise highly specialised code, with each ProductWriter designed to generate a particular type of file. The naming convention indicates its intended function. Each ProductWriter name begins with the standard for which it generates output. Provision has also been made for the future S-105 standard; however, this originates from legacy code associated with the S-104 v1.x implementation. The data coding format is subsequently identified in the name. In many cases, the name also indicates the temporal scope of the data. Given the potentially large size of generated files, it is often preferable to produce output on a monthly or daily basis. Accordingly, designations such as Monthly and Daily may appear. The designation Relative indicates that the ProductWriter can convert relative time series (for example, values from −6 to +6 hours) into absolute time series.
Each ProductWriter depends on an XML-defined template. This template specifies the precise structure of the S-104 or S-111 file to be generated, including its Groups, Datasets and associated attributes. This approach is intended to preserve flexibility in accommodating changes to either standard. The templates also contain internal consistency rules, which each ProductWriter enforces through the ValidateAttributeValues() method. Importantly, this validation concerns internal consistency only; it does not verify consistency with the exchange set. Such validation has not yet been implemented but is intended to form part of the S100ExchangeSetGenerator NuGet package.
Each ProductWriter is initiated through the CreateProductFromTemplate() method, which assumes that certain properties of the ProductWriter have already been populated and configured correctly. The Builder’s Process() method performs this configuration. If a ProductWriter is instantiated independently—which is possible in principle—the calling application must configure these properties itself. A command-line converter developed previously for testing purposes provides an example of this approach. That application was designed for a limited set of highly specific scenarios.
The SATIS codebase – SATIS is NLHO’s main production tool for S104 and S111 - provides an example of how the Evaluation component is used. The Model folders contain generators specific to each standard. For instance, S104DCF2Generator provides two methods: Open() and Start(). Open() identifies the appropriate Builder and supplies the required information. Start() then passes the relevant information to the Builder and invokes Process(). The Process() method orchestrates the workflow, ultimately resulting in the selection and execution of the appropriate ProductWriter.

```
using NetTopologySuite.Geometries;
using NetTopologySuite.Operation.Distance;
using S100TidalHeightsAndStreamsGenerator.Analysis;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using Satet.Base;
using System;
using System.Linq;
using System.Text;
using System.Windows;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace Satet.Model
{
    public class S104DCF2Generator : GeneratorBase
    {
        private WaterLevelGridDataBuilderBase? _dataBuilder = null;

        /// <summary>
        /// 
        /// </summary>
        public override Geometry? BoundingBox
        {
            get
            {
                if (_dataBuilder != null)
                {
                    return _dataBuilder.GetBoundingBox();
                }

                return default;
            }
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Close()
        {
            _dataBuilder = null;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <returns></returns>
        public override VariableDefinition[] GetVariables()
        {
            var dataBuilder = new DummyBuilder(); 
            var variables = dataBuilder?.GetVariables(InputFilePath);
            return variables ?? [];
        }

        /// <summary>
        /// 
        /// </summary>
        public override void Open()
        {
            try
            {
                var dataBuilderFactory = new DataBuilderFactory();

                if (CustomProductDefinition != null)
                {
                    var minLat = CustomProductDefinition.Coordinates.Min(c => c.Y);
                    var minLon = CustomProductDefinition.Coordinates.Min(c => c.X);
                    var maxLat = CustomProductDefinition.Coordinates.Max(c => c.Y);
                    var maxLon = CustomProductDefinition.Coordinates.Max(c => c.X);

                    _dataBuilder = dataBuilderFactory.Create(ProductType.S104, DataCodingFormat.DCF2, InputFilePath, CdfTemplateName, minLat, minLon, maxLat, maxLon) as WaterLevelGridDataBuilderBase;
                }
                else
                {
                    _dataBuilder = dataBuilderFactory.Create(ProductType.S104, DataCodingFormat.DCF2, InputFilePath, CdfTemplateName) as WaterLevelGridDataBuilderBase;
                }

                if (_dataBuilder != default)
                {
                    _dataBuilder.DataCodingFormat = DataCodingFormat.DCF2;
                    _dataBuilder.XmlTransformFileName = string.Empty;
                    _dataBuilder.UseCenterPoint = false;
                    _dataBuilder.UseNearestTidalStation = false;
                    _dataBuilder.CustomReferenceTidalStation = string.Empty;
                    _dataBuilder.Hp33DataPath = Hp33DataPath;
                    _dataBuilder.X_MULT_FACTOR = CondenseFactorLon;
                    _dataBuilder.Y_MULT_FACTOR = CondenseFactorLat;
                    _dataBuilder.IsMSL = Data.ConfigurationManager.Get("IsMSL") == "True";
                    _dataBuilder.InterpolationRetries = 3;
                    var interPolationMethodString = Data.ConfigurationManager.Get("InterPolationMethod") ?? "";
                    if (String.IsNullOrEmpty(interPolationMethodString))
                    {
                        interPolationMethodString = "NearestNeighbor";
                    }
                    var parsedConfigInterPolationType = Enum.Parse<InterpolationType>(interPolationMethodString);
                    _dataBuilder.InterpolationMethod = parsedConfigInterPolationType;


                    var interpolationDistanceString = Data.ConfigurationManager.Get("InterpolationDist") ?? "";
                    if (String.IsNullOrEmpty(interpolationDistanceString))
                    {
                        interpolationDistanceString = "1";
                    }
                    var interpolationDistance = short.Parse(interpolationDistanceString);
                    _dataBuilder.InterpolationDistance = interpolationDistance;

                    _dataBuilder.Initialize(InputFilePath, InputFilePath.ToUpper().Contains(".XML") ? String.Empty : CdfTemplateName);
                    _ = _dataBuilder.ParseData();
                }

            }
            catch (Exception)
            {
                // do nothing on error
            }
        }

        /// <summary>
        ///     Runs the generator with the supplied data
        /// </summary>
        /// <returns>true if successful</returns>
        public override bool Start()
        {
            if (_dataBuilder == default)
            {
                Open();
            }

            if (_dataBuilder != default)
            {
                var metaDataInfo = String.Empty;
                if (_dataBuilder.MetaDataValues.Count > 0)
                {
                    metaDataInfo = _dataBuilder.MetaDataValues.Aggregate("", (current, item) => current + ("[" + item.Key + ", " + item.Value + "] "));

                    if (!MetadataAttributes.ContainsKey("/WaterLevel/WaterLevel_x/dataDynamicity"))
                    {
                        if (metaDataInfo.ToLower().Contains("hindcast"))
                        {
                            MetadataAttributes.Add("/WaterLevel/WaterLevel_x/dataDynamicity", "4");
                        }
                        else if (metaDataInfo.ToLower().Contains("forecast"))
                        {
                            MetadataAttributes.Add("/WaterLevel/WaterLevel_x/dataDynamicity", "5");
                        }
                        else
                        {
                            MetadataAttributes.Add("/WaterLevel/WaterLevel_x/dataDynamicity", "2");
                        }
                    }
                }

                if (MetadataAttributes.ContainsValue("#CDFMETADATAINFO"))
                {
                    var keywordReplacer = new KeywordReplacer();
                    keywordReplacer.DefinableKeyValueCollection = MetadataAttributes;
                    keywordReplacer.Run("#CDFMETADATAINFO", metaDataInfo);
                }

                var configVerticalCS = Data.ConfigurationManager.Get("VerticalCS");
                if (MetadataAttributes.ContainsKey("/verticalCS") && !String.IsNullOrEmpty(configVerticalCS))
                {
                    MetadataAttributes.Remove("/verticalCS");
                    MetadataAttributes.Add("/verticalCS", configVerticalCS);
                }

                var configInterPolationType = Data.ConfigurationManager.Get("InterPolationMethod");
                if (String.IsNullOrEmpty(configInterPolationType))
                {
                    configInterPolationType = "NearestNeighbor";
                }
                var parsedConfigInterPolationType = Enum.Parse<InterpolationType>(configInterPolationType);
                if (parsedConfigInterPolationType == InterpolationType.Discrete)
                {
                    parsedConfigInterPolationType = InterpolationType.NearestNeighbor; // only NearestNeighbor or BiLinear are allowed in v2!
                }

                if (MetadataAttributes.ContainsKey("/WaterLevel/interpolationType") &&
                    ((int)parsedConfigInterPolationType).ToString() != MetadataAttributes["/WaterLevel/interpolationType"])
                {
                    MetadataAttributes.Remove("/WaterLevel/interpolationType");
                    MetadataAttributes.Add("/WaterLevel/interpolationType", ((int)parsedConfigInterPolationType).ToString());
                }

                try
                {
                    _dataBuilder.Rounding = true;
                    _dataBuilder.ExportFeatureCatalog = ExportFeatureCatalog;
                    _dataBuilder.ExportMDMetadata = false;
                    _dataBuilder.Process(BasePath, UserDecidedObjectName.ToUpper(), AreaOfInterest, ProducerCode, "NL", metaDataInfo, MetadataAttributes);
                }
                catch(AttributeValidationFailedException ex)
                {
                    var errors = new StringBuilder();
                    errors.AppendLine("The following validation errors have occurred:");
                    foreach (var error in ex.Errors) 
                    {
                        errors.AppendLine($"{error.Key}: {error.Value}");
                    }

                    MessageBox.Show(errors.ToString(), "Validation errors occurred", MessageBoxButton.OK, MessageBoxImage.Error);
                }

                return true;
            }

            return false;
        }
    }
}
```
There’s an accompanying command line tool that uses the S100TidalHeightsAndStreamGenerator Nuget package with the name S104S111Console and which contains several example data files that give an idea on how the Nuget package can be used to write a production tool for S104 and S111 creation. 
