using S100TidalHeightsAndStreamsGenerator.Interface;
using S100TidalHeightsAndStreamsGenerator.Types;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace S100TidalHeightsAndStreamsGenerator.Analysis
{
    public class DummyBuilder : BuilderBase
    {
        public override bool IsGrid => throw new NotImplementedException();

        public override bool IsRegular => throw new NotImplementedException();

        public override Enumerations.ProductType ProductType => throw new NotImplementedException();

        public override Enumerations.DataCodingFormat DataCodingFormat { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }
        public override IConverterBase? CoordinateConverter { get => throw new NotImplementedException(); set => throw new NotImplementedException(); }

        public override Dictionary<string, string> GetDefaultMetaDataAttributes()
        {
            throw new NotImplementedException();
        }

        public override void Initialize(string xmlTemplateName)
        {
            throw new NotImplementedException();
        }

        public override void Initialize(string inputFileName, string xmlTemplateName)
        {
            throw new NotImplementedException();
        }

        public override object ParseData()
        {
            throw new NotImplementedException();
        }

        public override bool Process(string basePath, string userDecidedObjectName, string region, string producerCode, string agency, string comment, Dictionary<string, string> metadataAttributes)
        {
            throw new NotImplementedException();
        }

        public override string[] Requirements()
        {
            throw new NotImplementedException();
        }
    }
}
