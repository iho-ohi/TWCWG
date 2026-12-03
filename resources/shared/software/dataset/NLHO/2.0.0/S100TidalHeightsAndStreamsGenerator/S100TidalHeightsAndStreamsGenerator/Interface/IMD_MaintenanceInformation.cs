using S100TidalHeightsAndStreamsGenerator.Types;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_MaintenanceInformation : IXmlAssist
    {
        /// <summary>
        ///     Frequency with which changes and additions are made to the resource after the initial resource is completed
        /// </summary>
        MD_MaintenanceFrequencyCodeEnum? MaintenanceAndUpdateFrequency { get; set; }

        /// <summary>
        ///     Date information associated wtih maintenance of the resource
        /// </summary>
        DateTime MaintenanceDate { get; set; }

        /// <summary>
        ///     Maintenance period other than those defined
        /// </summary>
        TM_PeriodDuration? UserDefinedMaintenanceFrequency { get; set; }

        /// <summary>
        /// 
        /// </summary>
        MD_Scope[] MaintenanceScope { get; set; }

        /// <summary>
        ///     
        /// </summary>
        string[] MaintenanceNote { get; set; }

        /// <summary>
        /// 
        /// </summary>
        CI_Responsibility[] Contact { get; set; }
    }
}