using S100TidalHeightsAndStreamsGenerator.Exceptions;
using System.Reflection;
using System.Runtime.Remoting;

namespace S100TidalHeightsAndStreamsGenerator.Groups
{
    public class GroupFactory
    {
        private readonly string _dataCodingFormat;

        /// <summary>
        /// 
        /// </summary>
        /// <param name="dataCodingFormat"></param>
        public GroupFactory(string dataCodingFormat)
        {
            _dataCodingFormat = dataCodingFormat;
        }

        /// <summary>
        ///     Create specified type of feature
        /// </summary>
        /// <param name="objectType">string value, type of feature</param>
        /// <returns>FeatureBase</returns>
        /// <exception cref="Exception"></exception>
        public GroupBase Create(string objectType)
        {
            var asm = Assembly.GetExecutingAssembly();
            ObjectHandle? handle = Activator.CreateInstance(asm.GetName().ToString(), $"S100TidalHeightsAndStreamsGenerator.Groups.{objectType}{_dataCodingFormat}Group");
            if (handle != null)
            {
                var datasetInstance = handle.Unwrap() as GroupBase;
                if (datasetInstance != null)
                {
                    return datasetInstance;
                }
            }

            throw new GroupCreationException($"Couldn't create type '{objectType}'!");
        }
    }
}
