-- SurfaceCurrent portrayal rules file
-- Lua version contributed by OSI (June 2026)
-- Modified Dec. 2026 (RMM) to partially correct computation of arrow scaling
-- scale floor and ceiling added, but in the intermediate bands scales are fixed to the midpoint of the band
-- TODO add statement to compute scale factor from the surface current speed attribute


function SurfaceCurrent(feature, featurePortrayal, contextParameters)

    local scaleFloor = 0.4
    local scaleCeiling = 2.6
    local midpoint4 = 0.5
    local midpoint5 = 0.8
    local midpoint6 = 1.2
    local midpoint7 = 1.7
    local midpoint8 = 2.3
    
    featurePortrayal:AddInstructions ("ViewingGroup:33060;DisplayPlane:UnderRADAR;DrawingPriority:10")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW01,surfaceCurrentDirection,,GeographicCRS,0.0,1.0," .. scaleFloor)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand1,0.0,0.5,geLtInterval")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW02,surfaceCurrentDirection,,GeographicCRS,0.0,1.0," .. scaleFloor)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand2,0.5,1.0,geLtInterval")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW03,surfaceCurrentDirection,,GeographicCRS,0.0,1.0," .. scaleFloor)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand3,1.0,2.0,geLtInterval")


    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW04,surfaceCurrentDirection,surfaceCurrentSpeed,GeographicCRS,0.0,1.0," .. midpoint4)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand4,2.0,3.0,geLtInterval")


    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW05,surfaceCurrentDirection,surfaceCurrentSpeed,GeographicCRS,0.0,1.0," .. midpoint5)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand5,3.0,5.0,geLtInterval")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW06,surfaceCurrentDirection,surfaceCurrentSpeed,GeographicCRS,0.0,1.0," .. midpoint6)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand6,5.0,7.0,geLtInterval")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW07,surfaceCurrentDirection,surfaceCurrentSpeed,GeographicCRS,0.0,1.0," .. midpoint7)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand7,7.0,10.0,geLtInterval")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW08,surfaceCurrentDirection,surfaceCurrentSpeed,GeographicCRS,0.0,1.0," .. midpoint8)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand8,10,13.0,geLtInterval")

    featurePortrayal:AddInstructions ("SymbolAnnotation:SCAROW09,surfaceCurrentDirection,,GeographicCRS,0.0,1.0," .. scaleCeiling)
    featurePortrayal:AddInstructions ("LookupEntry:SurfaceCurrentSpeedBand9,13.0,,geSemiInterval")

    featurePortrayal:AddInstructions ("CoverageFill:surfaceCurrentSpeed")
end