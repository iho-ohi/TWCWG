using S100TidalHeightsAndStreamsGenerator.Exceptions;
using System.Reflection;
using System.Runtime.Remoting;

namespace S100TidalHeightsAndStreamsGenerator.DataSets
{
    public class DataSetFactory
    {
        /// <summary>
        /// 
        /// </summary>
        public DataSetFactory() { }

        /// <summary>
        ///     Create specified type of feature
        /// </summary>
        /// <param name="objectType">string value, type of feature</param>
        /// <returns>FeatureBase</returns>
        /// <exception cref="Exception"></exception>
        public DataSetBase Create(string objectType)
        {
            var asm = Assembly.GetExecutingAssembly();
            ObjectHandle? handle = Activator.CreateInstance(asm.GetName().ToString(), $"S100TidalHeightsAndStreamsGenerator.DataSets.{objectType}DataSet");
            if (handle != null)
            {
                var datasetInstance = handle.Unwrap() as DataSetBase;

                if (datasetInstance != null)
                {
                    return datasetInstance;
                }
            }

            throw new DatasetCreationException($"Couldn't create type '{objectType}'!");
        }
    }
}
