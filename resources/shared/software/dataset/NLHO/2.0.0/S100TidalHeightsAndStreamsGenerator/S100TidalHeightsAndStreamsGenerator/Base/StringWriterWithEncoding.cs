using System.Text;

namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public class StringWriterWithEncoding : StringWriter
    {
        private readonly Encoding? _encoding = null;

        #region Constructors 

        public StringWriterWithEncoding() { }
        public StringWriterWithEncoding(IFormatProvider formatProvider) : base(formatProvider) { }
        public StringWriterWithEncoding(StringBuilder sb, IFormatProvider formatProvider) : base(sb, formatProvider) { }
        public StringWriterWithEncoding(Encoding encoding)
        {
            _encoding = encoding;
        }
        public StringWriterWithEncoding(StringBuilder sb, Encoding encoding) : base(sb)
        {
            _encoding = encoding;
        }
        public StringWriterWithEncoding(StringBuilder sb, IFormatProvider formatProvider, Encoding encoding) : base(sb, formatProvider)
        {
            _encoding = encoding;
        }

        #endregion

        public override Encoding Encoding
        {
            get { return (null == _encoding ? base.Encoding : _encoding); }
        }
    }
}
