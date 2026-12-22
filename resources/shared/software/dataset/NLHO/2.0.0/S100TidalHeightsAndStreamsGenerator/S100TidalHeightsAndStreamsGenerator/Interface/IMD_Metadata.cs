using S100TidalHeightsAndStreamsGenerator.Types;

namespace S100TidalHeightsAndStreamsGenerator.Interface
{
    public interface IMD_Metadata : IXmlAssist
    {
        MD_Identifier? MetadataIdentifier { get; set; }
        PT_Locale? DefaultLocale { get; set; }
        CI_Citation? ParentMetadata { get; set; }
        CI_Responsibility[] Contact { get; set; }
        CI_Date[] DateInfo { get; set; }
        CI_Citation[] MetadataStandard { get; set; }
        CI_Citation[] MetadataProfile { get; set; }
        CI_Citation[] AlternativeMetadataReference { get; set; }
        PT_Locale[] OtherLocale { get; set; }
        CI_OnlineResource[] MetadataLinkage { get; set; }

        MD_MaintenanceInformation? MaintenanceInformation { get; set; }
        MD_DataIdentification[] IdentificationInformation { get; set; }
        MD_Constraints[] MetadataConstraints { get; set; }
        MD_Distribution[] DistributionInformation { get; set; }
        MD_ContentInformation[] ContentInformation { get; set; }
        MD_MetadataExtensionInformation[] MetadataExtensionInformation { get; set; }
        MD_PortrayalCatalogueReference[] PortrayalCatalogueReference { get; set; }

        LI_Lineage[] Lineage { get; set; }
        MD_MetadataScope[] MetadataScope { get; set; }
        MD_SpatialRepresentation[] SpatialRepresentation { get; set; }
        MD_ReferenceSystem[] ReferenceSystem { get; set; }
        MD_ApplicationSchemaInformation[] ApplicationSchemaInformation { get; set; }
        DQ_DataQuality[] DataQuality { get; set; }
    }
}