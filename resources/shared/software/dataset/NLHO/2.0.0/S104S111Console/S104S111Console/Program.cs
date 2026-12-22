using S100TidalHeightsAndStreamsGenerator.Analysis;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S104S111Console
{
    internal class Program
    {
        private enum RunModes
        {
            S104_DCF2,
            S111_DCF1,
            S111_DCF2,
            S111_DCF3,
            S111_DCF4,
            S111_DCF8
        }

        static void Main(string[] args)
        {
            DemoMode(ProductType.S111, DataCodingFormat.DCF1);
            //DemoMode(ProductType.S111, DataCodingFormat.DCF2);
            //DemoMode(ProductType.S111, DataCodingFormat.DCF3);
            //DemoMode(ProductType.S111, DataCodingFormat.DCF8);
            //DemoMode(ProductType.S104, DataCodingFormat.DCF2);
        }

        /// <summary>
        ///     Demo program that generates different product outputs for a number of sample input files
        /// </summary>
        /// <param name="productType"></param>
        /// <param name="dataCodingFormat"></param>
        private static void DemoMode(ProductType productType, DataCodingFormat dataCodingFormat)
        {
            /* 
             * There are different examples present with different data files from earlier runs. Right now S104 DCF2, S111 DCF1, DCF2, DCF3 and DCF8 are supported and tested.
             * Older code still is present in the library so it should also be possible to generate S104 DCF1, DCF3 and DCF8 and S111 DCF4 files. This requires some testing 
             * though since I haven't touched this code in a while!
             */

            // === S111, DCF1, Rotterdam XML based data
            //ProductType productType = ProductType.S111;
            //DataCodingFormat dataCodingFormat = DataCodingFormat.DCF1;
            //string fileName = @$"H:\TidalStreamsData\Flow_No_wind_Rotterdam-Hydro-Office.xml";
            //string templateName = "";
            //string userDecidedObjectName = $"Rotterdam_{Enum.GetName(typeof(DataCodingFormat), dataCodingFormat)}";
            //string basePath = $@"{Path.GetTempPath()}S111\{Enum.GetName(typeof(DataCodingFormat), dataCodingFormat)}\2025\Scheveningen\";
            //string comment = "The data product is a file containing surface water current data for a particular geographic region and set of times, along with the accompanying metadata describing the content, variables, applicable times and locations, and the structure of the data product. Surface current data includes speed and direction of the current, and may represent observed or mathematically-predicted values. The data may consist of currents at a small set of points where observations and/or predictions are available, or may consist of numerous points organized in a grid as from a hydrodynamic model forecast. Measures of the quality of postion, speed, direction, and time data are included.";
            //string region = "Rotterdam";
            //string producerCode = "NL";
            //string agency = "NLHO";
            //bool useCenterPoint = false;
            //bool useNearestTidalStation = false;
            //string customReferenceTidalStation = "";
            //string hp33DataPath = @$"H:\HP33\2025"; // path is optional but enables the library access to the positions file per tidal station. 
            //string xmlTransformFileName = "";

            // === S111, DCF2, Rotterdam XML based data
            //ProductType productType = ProductType.S111;
            //DataCodingFormat dataCodingFormat = DataCodingFormat.DCF2;
            //string fileName = @$"H:\TidalStreamsData\Flow_No_wind_Rotterdam-Hydro-Office.xml";
            //string templateName = "";
            //string userDecidedObjectName = "Rotterdam_DCF2";
            //string basePath = $@"{Path.GetTempPath()}S111\DCF2\Rotterdam\";
            //string comment = "";
            //string region = "Rotterdam";
            //string producerCode = "NL";
            //string agency = "NLHO";
            //bool? createRegularGrid = true;
            //bool useCenterPoint = false;
            //bool useNearestTidalStation = false;
            //string customReferenceTidalStation = "";
            //string hp33DataPath = @$"H:\HP33\2025"; // path is optional but enables the library access to the positions file per tidal station.
            //string xmlTransformFileName = "";


            // === S111, DCF4
            //ProductType productType = ProductType.S111;
            //DataCodingFormat dataCodingFormat = DataCodingFormat.DCF4;
            //string fileName = @$"H:\NIOZ\binned_20220717.nc";
            //string templateName = "Nioz_S111_DCF4.xml";
            //string userDecidedObjectName = "TESOFERRY_dcf4";
            //string basePath = $@"{Path.GetTempPath()}S111\DCF4\Nioz\";
            //string comment = "Dataset is ADCP ferry based data collected on the ‘Texelstroom’ operated by TESO (Koninklijke N.V. Texels Eigen Stoomboot Onderneming). ADCP operation, analysis and corrections were done by NIOZ (Royal Netherlands Institute for Sea Research). For more information see https://www.nioz.nl/en/expertise/wadden-delta-research-centre/facilities-technology/instruments/dynamics-of-the-marsdiep and  https://os.copernicus.org/articles/18/1805/2022/";
            //string region = "North Sea";
            //string producerCode = "NL";
            //string agency = "NLHO";

            //// following attributes are irrelevant for S111, DCF4
            //bool useCenterPoint = false;
            //bool useNearestTidalStation = false;
            //string customReferenceTidalStation = "";
            //string hp33DataPath = "";
            //string xmlTransformFileName = "";


            /*
             * The following are three code fragments with working code with the included sample files
             */

            BuilderBase? dataBuilder = null;
            string fileName = "";
            string templateName = "";
            string userDecidedObjectName = "";
            string basePath = "";
            string comment = "";
            string region = "";
            string producerCode = "";
            string agency = "";
            bool useCenterPoint = false;
            bool useNearestTidalStation = false;
            string customReferenceTidalStation = "";
            string hp33DataPath = @$"Samples\HP33\2026"; // path is optional but enables the library access to the positions file per tidal station.
            string xmlTransformFileName = "";

            if (productType == ProductType.S111)
            {
                if (dataCodingFormat == DataCodingFormat.DCF1 || dataCodingFormat == DataCodingFormat.DCF8)
                {
                    fileName = @$"Samples\tidalstreams_1032.xml";
                    templateName = "";
                    userDecidedObjectName = $"NL004_516N030E{Enum.GetName(typeof(DataCodingFormat), dataCodingFormat)}";
                    basePath = $@"{Path.GetTempPath()}S111\{Enum.GetName(typeof(DataCodingFormat), dataCodingFormat)}\2026\NL004_516N030E\";
                    comment = "The data product is a file containing surface water current data for a particular geographic region and set of times, along with the accompanying metadata describing the content, variables, applicable times and locations, and the structure of the data product. Surface current data includes speed and direction of the current, and may represent observed or mathematically-predicted values. The data may consist of currents at a small set of points where observations and/or predictions are available, or may consist of numerous points organized in a grid as from a hydrodynamic model forecast. Measures of the quality of postion, speed, direction, and time data are included.";
                    region = "North Sea";
                    producerCode = "NL";
                    agency = "NLHO";
                    useCenterPoint = false;
                    useNearestTidalStation = false;
                    customReferenceTidalStation = "";
                    hp33DataPath = @$"Samples\HP33\2026";
                    xmlTransformFileName = "";

                    var dataBuilderFactory = new DataBuilderFactory();
                    dataBuilder = dataBuilderFactory.Create(productType, dataCodingFormat, fileName, templateName, hp33Path: hp33DataPath) as StationDataBuilderBase;
                }
                else if (dataCodingFormat == DataCodingFormat.DCF2 || dataCodingFormat == DataCodingFormat.DCF3)
                {
                    templateName = "S111_maps2d_fews_rmm_osr_202407240000_spring_S111_DCF2.xml";
                    fileName = @$"Samples\S111_maps2d_fews_rmm_osr_202407240000_spring_S5_S10_S15.nc";
                    userDecidedObjectName = $"Rotterdam_{dataCodingFormat}";
                    basePath = $@"{Path.GetTempPath()}S111\{dataCodingFormat}\Rotterdam\";
                    comment = "";
                    region = "Rotterdam";
                    producerCode = "NL";
                    agency = "NLHO";
                    useCenterPoint = false;
                    useNearestTidalStation = false;
                    customReferenceTidalStation = "";
                    hp33DataPath = @$"Samples\HP33\2026"; // path is optional but enables the library access to the positions file per tidal station.
                    xmlTransformFileName = "";

                    var dataBuilderFactory = new DataBuilderFactory();
                    dataBuilder = dataBuilderFactory.Create(productType, dataCodingFormat, fileName, templateName) as StreamDataBuilderBase;

                    //var dataBuilder = dataBuilderFactory.Create(productType, dataCodingFormat, fileName, templateName, 53.3, 4.6, 53.8, 5.0); // example with a custom boundary
                }
            }
            else if (productType == ProductType.S104)
            {
                fileName = @$"Samples\S104_maps2d_fews_rmm_osr_202407240000_spring_ALAT.nc";
                templateName = "Rotterdam_RWS-NSC-Fijn_S104_DCF2.xml";
                userDecidedObjectName = "Rotterdam_Spring_DCF2";
                basePath = $@"{Path.GetTempPath()}S104\DCF2\Rotterdam\";
                comment = "";
                region = "Rotterdam";
                producerCode = "NL";
                agency = "NLHO";
                useCenterPoint = false;
                useNearestTidalStation = false;
                customReferenceTidalStation = "";
                hp33DataPath = @$"Samples\HP33\2026"; // path is optional but enables the library access to the positions file per tidal station.
                xmlTransformFileName = "";

                var dataBuilderFactory = new DataBuilderFactory();
                dataBuilder = dataBuilderFactory.Create(productType, dataCodingFormat, fileName, templateName) as WaterLevelGridDataBuilderBase;

                //var dataBuilder = dataBuilderFactory.Create(productType, dataCodingFormat, fileName, templateName, 53.3, 4.6, 53.8, 5.0); // example with a custom boundary
            }

            if (dataBuilder != null)
            {
                if (dataCodingFormat != DataCodingFormat.None)
                {
                    dataBuilder.DataCodingFormat = dataCodingFormat;
                }

                dataBuilder.XmlTransformFileName = xmlTransformFileName;
                dataBuilder.UseCenterPoint = useCenterPoint;
                dataBuilder.UseNearestTidalStation = useNearestTidalStation;
                dataBuilder.CustomReferenceTidalStation = customReferenceTidalStation;
                dataBuilder.Hp33DataPath = hp33DataPath;

                if (productType == ProductType.S104)
                {
                    dataBuilder.IsMSL = false; // for S104 only. This does MSL to LAT conversions. Currently only for the Netherlands Area only because of the LAT2006cm.xyz file
                }

                if (dataBuilder is WaterLevelGridDataBuilderBase waterlevelDataBuilder)
                {
                    waterlevelDataBuilder.X_MULT_FACTOR = 8; // a stretch factor that determines the grid cell size on the x-asis
                    waterlevelDataBuilder.Y_MULT_FACTOR = 10; // a stretch factor that determines the grid cell size on the y-asis
                }
                else if (dataBuilder is StreamGridDataBuilderBase streamdataBuilder)
                {
                    streamdataBuilder.X_MULT_FACTOR = 8; // a stretch factor that determines the grid cell size on the x-asis
                    streamdataBuilder.Y_MULT_FACTOR = 10; // a stretch factor that determines the grid cell size on the y-asis
                }

                dataBuilder.Initialize(fileName, templateName); // do basic setup
                _ = dataBuilder.ParseData(); // parse the input data into the internal model

                var metaDataAttributes = dataBuilder.GetDefaultMetaDataAttributes(); // default meta data collection
                metaDataAttributes = dataBuilder.InjectDummySignatures(metaDataAttributes); // dummy signatures are rendered

                dataBuilder.Process(basePath, userDecidedObjectName, region, producerCode, agency, comment, metaDataAttributes);
            }
        }

    }
}