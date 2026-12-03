namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public class Hdf5Extensions
    {
        /// <summary>
        /// 
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="groupId"></param>
        /// <param name="name"></param>
        /// <param name="data"></param>
        /// <param name="attributes"></param>
        /// <returns></returns>
        //public static (int success, long createdGroupId) Write2DCompounds<T>(long groupId, string name, T[,] data, Dictionary<string, List<string>> attributes)
        //{
        //    var spaceId = H5S.create_simple(2, new ulong[] { (ulong)data.GetLength(0), (ulong)data.GetLength(1) }, null);
        //    var dataTypeId = HDF5CSharp.Hdf5.CreateType(typeof(T));
        //    var handleStorage = GCHandle.Alloc(data, GCHandleType.Pinned);
        //    var datasetId = H5D.create(groupId, name, dataTypeId, spaceId);
        //    var statusId = H5D.write(datasetId, dataTypeId, spaceId, H5S.ALL, H5P.DEFAULT, handleStorage.AddrOfPinnedObject());

        //    handleStorage.Free();
        //    H5D.close(datasetId);
        //    H5T.close(dataTypeId);
        //    H5S.close(spaceId);

        //    return (statusId, dataTypeId);
        //}
    }
}
