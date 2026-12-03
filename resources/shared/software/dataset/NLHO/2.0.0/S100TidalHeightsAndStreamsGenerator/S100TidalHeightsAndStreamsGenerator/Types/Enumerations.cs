namespace S100TidalHeightsAndStreamsGenerator.Types
{
    public class Enumerations
    {
        public enum Hdf5CommonPointRule : byte
        {
            average = 1,
            low = 2,
            high = 3,
            all = 4
        }

        public enum Hdf5DataCodingFormat : byte
        {
            fixedStations = 1,
            regularGrid = 2,
            ungeorectifiedGrid = 3,
            movingPlatform = 4,
            irregularGrid = 5,
            variableCellSize = 6,
            TIN = 7,
            stationwiseFixed = 8
        }

        public enum Hdf5DataDynamicity : byte
        {
            observation = 1,
            astronomicalPrediction = 2,
            analysisOrHybrid = 3,
            hydrodynamicHindcast = 4,
            hydrodynamicForecast = 5,
            observedMinusPredicted = 6,
            observedMinusAnalysis = 7,
            observedMinusHindcast = 8,
            observedMinusForecast = 9,
            forecastMinusPredicted = 10
        }

        public enum Hdf5DepthTypeIndex : byte
        {
            heightOrDepth = 1,
            layerAverage = 2
        }

        public enum Hdf5InterpolationType : byte
        {
            nearestneighbor = 1,
            bilinear = 5,
            biquadratic = 6,
            bicubic = 7,
            lostarea = 8,
            barycentric = 9,
            discrete = 10
        }

        public enum Hdf5SequenceType : byte
        {
            linear = 1,
            boustrophedonic = 2,
            cantorDiagonal = 3,
            spiral = 4,
            morton = 5,
            hilbert = 6
        }

        public enum Hdf5TypeOfHorizontalCRS : byte
        {
            geodeticCRS2D = 1,
            projectedCRS = 2
        }

        public enum Hdf5VerticalDatumReference : byte
        {
            s100VerticalDatum = 1,
            EPSG = 2
        }

        public enum Hdf5StationType : byte
        {
            referenceStation = 1,
            secondaryStation = 2,
            tertiaryStation = 3
        }

        public enum Hdf5TypeOfTide : byte
        {
            diurnalTide = 1,
            semiDiurnalTide = 2,
            mixedTide = 3,
            meteorologicalTide = 4
        }

        public enum Hdf5VerticalCoordinateBase : byte
        {
            seaSurface = 1,
            verticalDatum = 2,
            seaBottom = 3
        }

        public enum Hdf5DataOffsetCode : byte
        {
            lowerLeft = 1,
            upperRight = 2,
            lowerRight = 3,
            upperLeft = 4,
            barycenter = 5
        }

        public enum Hdf5TypeOfCurrentData : byte 
        {
            historicalObservation = 1,
            realtimeObservation = 2,
            astronomicalPrediction = 3,
            analysisOrHybridMethod = 4,
            hydrodynamicHindcast = 5,
            hydrodynamicForecast = 6
        }

        public enum WaterLevelTrend : byte
        {
            unknown = 0,
            decreasing = 1,
            increasing = 2,
            steady = 3
        }



        public enum InterpolationType
        {
            NearestNeighbor = 1,
            BiLinear = 5,
            BiQuadratic = 6,
            BiCubic = 7,
            LostArea = 8,
            Barycentric = 9,
            Discrete = 10
        }

        public enum ProductType
        {
            None,
            S104,
            S111
        }

        [Flags]
        public enum DataCodingFormat
        {
            None = 0,
            DCF1 = 1, 
            DCF2 = 2,
            DCF3 = 4,
            DCF4 = 8,
            DCF8 = 16
        }

        public enum TidalExtremeNameEnum
        {
            None,
            Low,
            High
        }

        public enum MoonPhaseEnum
        {
            Empty,
            NM,
            FQ,
            FM,
            LQ
        }

        public enum TypeOfCurrentDataEnum
        {
            historicalObservation = 1,
            realtimeObservation = 2,
            astronomicalObservation = 3,
            analysisOrHybridMethod = 4,
            hydrodynamicModelHindcast = 5,
            hydrodynamicModelForecast = 6
        }

        public enum TypeOfWaterLevelDataEnum
        {
            observation = 1,
            astronomicalPrediction = 2,
            analysisOrHybrid = 3,
            hydrodynamicHindcast = 4,
            hydrodynamicForecast = 5,
            observedMinusPredicated = 6,
            observedMinusAnalysis = 7,
            observedMinusHindcast = 8,
            observedMinusForecast = 9,
            forecastMinusPredicted = 10
        }

        public enum DataCodingFormatEnum
        {
            fixedStations = 1,
            regularGrid = 2,
            ungeorectifiedGrid = 3,
            movingPlatform = 4,
            irregularGrid = 5,
            variableCellSize = 6,
            TIN = 7,
            stationwiseTimeSeries = 8
        }

        public enum CI_OnlineFunctionCodeEnum
        {
            browseGraphic = 1,
            browsing = 2,
            completeMetadata = 3,
            download = 4,
            emailService = 5,
            fileAccess = 6,
            information = 7,
            offlineAccess = 8,
            order = 9,
            search = 10,
            upload = 11
        }

        public enum CI_PresentationFormCodeEnum
        {
            audioDigital = 1,
            audioHardcopy = 2,
            diagramDigital = 3,
            diagramHardcopy = 4,
            documentDigital = 5,
            documentHardcopy = 6,
            imageDigital = 7,
            imageHardcopy = 8,
            mapDigital = 9,
            mapHardcopy = 10,
            modelDigital = 11,
            modelHardcopy = 12,
            multimediaDigital = 13,
            multimediaHardcopy = 14,
            physicalSample = 15,
            profileDigital = 16,
            profileHardcopy = 17,
            tableDigital = 18,
            tableHardcopy = 19,
            videoDigital = 20,
            videoHardcopy = 21
        }

        public enum CI_RoleCodeEnum
        {
            author = 1,
            coAuthor = 2,
            collaborator = 3,
            contributor = 4,
            custodian = 5,
            distributor = 6,
            editor = 7,
            funder = 8,
            mediator = 9,
            originator = 10,
            owner = 11,
            pointOfContact = 12,
            principalInvestigator = 13,
            processor = 14,
            publisher = 15,
            resourceProvider = 16,
            rightsHolder = 17,
            sponsor = 18,
            stakeHolder = 19,
            user = 20
        }

        public enum CI_TelephoneTypeEnum
        {
            fax = 1,
            sms = 2,
            voice = 3
        }

        public enum MD_CellGeometryCodeEnum
        {
            area = 1,
            point = 2,
            stratum = 3,
            voxel = 4
        }

        public enum MD_ClassificationCodeEnum
        {
            confidential = 1,
            forOfficialUseOnly = 2,
            limitedDistribution = 3,
            Protected = 4,
            restricted = 5,
            SBU = 6,
            secret = 7,
            topSecret = 8,
            unclassified = 9
        }

        public enum MD_DimensionNameTypeCodeEnum
        {
            column = 1,
            crossTrack = 2,
            line = 3,
            row = 4,
            sample = 5,
            time = 6,
            track = 7,
            vertical = 8,
        }

        public enum MD_GeometricObjectTypeCodeEnum
        {
            complex = 1,
            composite = 2,
            curve = 3,
            point = 4,
            solid = 5,
            surface = 6
        }

        public enum MD_ReferenceSystemTypeCodeEnum
        {
            compoundEngineeringParametric = 1,
            compoundEngineeringParametricTemporal = 2,
            compoundEngineeringTemporal = 3,
            compoundEngineeringVertical = 4,
            compoundEngineeringVerticalTemporal = 5,
            compoundGeodeticParametric = 6,
            compoundGeodeticParametricTemporal = 7,
            compoundGeographic2DTemporal = 8,
            compoundGeographic2DVertical = 9,
            compoundGeographic3DTemporal = 10,
            compoundGeographicVerticalTemporal = 11,
            compoundProjected2DParametric = 12,
            compoundProjected2DParametricTemporal = 13,
            compoundProjectedTemporal = 14,
            compoundProjectedVertical = 15,
            compoundProjectedVerticalTemporal = 16,
            engineering = 17,
            engineeringDesign = 18,
            engineeringImage = 19,
            geodeticGeocentric = 20,
            geodeticGeographic2D = 21,
            geodeticGeographic3D = 22,
            geographicIdentifier = 23,
            linear = 24,
            parametric = 25,
            projected = 26,
            temporal = 27,
            vertical = 28
        }

        public enum MD_RestrictionCodeEnum
        {
            confidential = 1,
            copyright = 2,
            inConfidence = 3,
            intellectualPropertyRights = 3,
            licenseDistributor = 4,
            licenseEndUser = 5,
            licenseUnrestricted = 6,
            license = 7,
            otherRestrictions = 8,
            patent = 9,
            patentPending = 10,
            Private = 11,
            restricted = 12,
            SBU = 13,
            statutory = 14,
            trademark = 15,
            unrestricted = 16
        }

        public enum MD_MaintenanceFrequencyCodeEnum
        {
            asNeeded = 1,
            irregular = 2
        }

        public enum MD_ScopeCodeEnum
        {
            attribute = 1,
            attributeType = 2,
            collectionHardware = 3,
            collectionSession = 4,
            dataset = 5,
            series = 6,
            nonGeographicDataset = 7,
            dimensionGroup = 8,
            feature = 9,
            featureType = 10,
            propertyType = 11,
            fieldSession = 12,
            software= 13,
            service = 14,
            model = 15,
            tile = 16,
            initiative = 17,
            stereomate = 18,
            sensor = 19,
            sensorSeries = 20,
            platformSeries = 21,
            productionSeries = 22,
            transferAggregate = 23,
            otherAggregate = 24,
            metadata = 25,
            sample = 27,
            document = 28,
            repository = 29,
            aggregate = 30,
            product = 31,
            collection = 32,
            coverage = 33,
            application = 34
        }

        public enum MD_TopologyLevelCodeEnum
        {
            Abstract = 1,
            fullPlanarGraph = 2,
            fullSurfaceGraph =3,
            fullTopology3D = 4,
            geometryOnly = 5,
            planarGraph = 6,
            surfaceGraph = 7,
            topology1D = 8,
            topology3D = 9
        }

        public enum S100_CatalogueScopeEnum
        {
            featureCatalogue = 1,
            portrayalCatalogue = 2,
            interoperabilityCatalogue = 3
        }

        public enum S100_CompliancyCategoryEnum
        {
            category1,
            category2,
            category3,
            category4
        }

        public enum S100_NavigationPurposeEnum
        {
            port = 1,
            transit = 2,
            overview = 3
        }

        public enum S100_PurposeEnum
        {
            newDataset = 1,
            newEdition = 2,
            update = 3,
            reissue = 4,
            cancellation = 5,
            delta = 6
        }

        public enum S100_ProtectionSchemeEnum
        {
            S100p15
        }

        public enum S100_ResourcePurposeEnum
        {
            dataset = 1,
            featureCatalogue = 2,
            portrayalCatalogue = 3,
            interoperabilityCatalogue = 4,
            supportFile = 5,
            productVersion = 6,
            productFamily= 7,
            software = 8,
            system = 9,
            exchangeCatalogue = 10,
            isoMetadata = 11,
            languagePack = 12,
            gmlSchema = 13,
            other = 100
        }

        public enum S100_SupportFileFormatEnum
        {
            ascii = 1,
            jpeg2000 = 2,
            html = 3,
            xml = 4,
            xslt = 5,
            video = 6,
            tiff = 7,
            pdf = 8,
            lua = 9
        }

        public enum S100_SupportFileRevisionStatusEnum
        {
            New = 1,
            Replacement = 2,
            Deletion = 3
        }

        public enum S100_VerticalAndSoundingDatumEnum
        {
            meanLowWaterSprings = 1,
            meanLowerLowWaterSprings = 2,
            meanSeaLevel = 3,
            lowestLowWater = 4,
            meanLowWater = 5,
            lowestLowWaterSprings = 6,
            approximateMeanLowWaterSprings = 7,
            indianSpringLowWater = 8,
            lowWaterSprings = 9,
            approximateLowestAstronomicalTide = 10,
            nearlyLowestLowWater = 11,
            meanLowerLowWater = 12,
            lowWater = 13,
            approximateMeanLowWater = 14,
            approximateMeanLowerLowWater = 15,
            meanHighWater = 16,
            meanHighWaterSprings = 17,
            highWater = 18,
            approximateMeanSealevel = 19,
            highWaterSprings = 20,
            meanHigherHighWater = 21,
            equinoctialSpringLowWater = 22,
            lowestAstronomicalTide = 23,
            localDatum = 24,
            internationalGreatLakesDatum1985 = 25,
            meanWaterLevel = 26,
            lowerLowWaterLargeTide = 27,
            higherHighWaterLargeTide = 28,
            nearlyHighestHighWater = 29,
            highestAstronomicalTide = 30
        }

        public enum S100_SE_DigitalSignatureReferenceEnum
        {
            RSA = 1,
            DSA = 2,
            ECDSA = 3,
            ECDSA_224_SHA2_224 = 4,
            ECDSA_224_SHA3_224 = 5,
            ECDSA_256_SHA2_256 = 6,
            ECDSA_256_SHA3_256 = 7,
            ECDSA_384_SHA2 = 8,
            ECDSA_384_SHA3 = 9,
            AES_128 = 10,
            AES_192 = 11,
            AES_256 = 12
        }
    }
}
