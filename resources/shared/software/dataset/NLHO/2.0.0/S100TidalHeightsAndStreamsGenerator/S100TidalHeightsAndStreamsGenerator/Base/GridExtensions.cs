using PureHDF.Selections;
using S100TidalHeightsAndStreamsGenerator.Types;
using System.Globalization;
using System.Runtime.Serialization.Formatters;
using System.Runtime.Serialization.Formatters.Binary;
using System.Text.Json;
using System.Xml.Serialization;

namespace S100TidalHeightsAndStreamsGenerator.Base
{
    public static class GridExtensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <param name="latitude"></param>
        /// <param name="longitude"></param>
        /// <param name="minLat"></param>
        /// <param name="minLon"></param>
        /// <param name="maxLat"></param>
        /// <param name="maxLon"></param>
        /// <param name="cellSizeLat"></param>
        /// <param name="cellSizeLon"></param>
        /// <returns></returns>
        public static (int x, int y) GetGridCell(double latitude, double longitude, double minLat, double minLon, double maxLat, double maxLon, double cellSizeLat, double cellSizeLon)
        {
            int x = (int)Math.Floor((longitude - minLon) / cellSizeLon);
            int y = (int)Math.Floor((latitude - minLat) / cellSizeLat);

            return (x, y);
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="sizeX"></param>
        /// <param name="sizeY"></param>
        /// <param name="minX"></param>
        /// <param name="minY"></param>
        /// <param name="stepX"></param>
        /// <param name="stepY"></param>
        /// <param name="fillTimeStamp"></param>
        /// <param name="fillDirection"></param>
        /// <param name="fillSpeed"></param>
        /// <param name="fillHeight"></param>
        /// <returns></returns>
        public static T[,] CreateAndFillGrid<T>(int sizeX, int sizeY, double minX, double minY, double stepX, double stepY, DateTime fillTimeStamp, float fillDirection, float fillSpeed, float fillHeight = -9999.0f) where T : DataItem, new()
        {
            var grid = new T[sizeY, sizeX];
            for (int y = 0; y < sizeY; y++) // latitudes
            {
                for (int x = 0; x < sizeX; x++) // longitudes
                {
                    if (typeof(T) == typeof(WaterLevelDataItem))
                    {
                        grid[y, x] = (T)(object)new WaterLevelDataItem()
                        {
                            Assigned = false,
                            TimeStamp = fillTimeStamp,
                            Longitude = minX + (x * stepX),
                            Latitude = minY + (y * stepY),
                            LonSpacing = stepX,
                            LatSpacing = stepY,
                            Height = fillHeight
                        };
                    }
                    else
                    {
                        grid[y, x] = (T)(object)new StreamDataItem()
                        {
                            Assigned = false,
                            TimeStamp = fillTimeStamp,
                            Direction = fillDirection,
                            DirectionNeap = fillDirection,
                            DirectionSpring = fillDirection,
                            Speed = fillSpeed,
                            SpeedNeap= fillSpeed,
                            SpeedSpring = fillSpeed,
                            Longitude = minX + (x * stepX),
                            Latitude = minY + (y * stepY),
                            LonSpacing = stepX,
                            LatSpacing = stepY
                        };
                    }
                }
            }

            return grid;
        }

        /// <summary>
        ///     Saves the grid with double values to a temporary file
        /// </summary>
        /// <param name="inputGrid"></param>
        /// <returns></returns>
        public static string SaveGrid(double[,] inputGrid)
        {
            string fileName = System.IO.Path.GetTempPath() + Guid.NewGuid().ToString() + ".dat";
            var options = new JsonSerializerOptions();
            options.Converters.Add(new TwoDimensionalDoubleArrayJsonConverter());

            var json = JsonSerializer.Serialize(inputGrid, options);
            File.WriteAllText(fileName, json);
            
            return fileName;
        }

        /// <summary>
        ///     Saves a grid to a temporary file and which allows you to specify the type of grid
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="inputGrid"></param>
        /// <returns></returns>
        public static string SaveGrid<T>(T[,] inputGrid)
        {
            string fileName = System.IO.Path.GetTempPath() + Guid.NewGuid().ToString() + ".dat";
            using (var fs = new FileStream(fileName, FileMode.Create))
            {
                var bf = new BinaryFormatter
                {
                    AssemblyFormat = System.Runtime.Serialization.Formatters.FormatterAssemblyStyle.Full
                };
#pragma warning disable SYSLIB0011 // Type or member is obsolete
                bf.Serialize(fs, inputGrid);
#pragma warning restore SYSLIB0011 // Type or member is obsolete
            }

            return fileName;
        }

        /// <summary>
        ///     Loads the grid from the specified filename
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static double[,] LoadGrid(string fileName)
        {
            var json = File.ReadAllText(fileName);
            var options = new JsonSerializerOptions();
            options.Converters.Add(new TwoDimensionalDoubleArrayJsonConverter());

            var newGrid = JsonSerializer.Deserialize<double[,]>(json, options);
            return newGrid ?? new double[0, 0];
        }

        /// <summary>
        ///      Loads the grid from the specified filename and which allows you to specify the type of grid
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static T[,] LoadGrid<T>(string fileName)
        {
            using (var fs = new FileStream(fileName, FileMode.Open, FileAccess.Read, FileShare.ReadWrite))
            {
                var bf = new BinaryFormatter
                {
                    AssemblyFormat = System.Runtime.Serialization.Formatters.FormatterAssemblyStyle.Full
                };
#pragma warning disable SYSLIB0011 // Type or member is obsolete
                return (T[,])bf.Deserialize(fs);
#pragma warning restore SYSLIB0011 // Type or member is obsolete
            }
        }
    }
}
