<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform"
    xmlns:msxsl="urn:schemas-microsoft-com:xslt" exclude-result-prefixes="msxsl">
    <xsl:output method="xml" version="1.0" encoding="UTF-8" indent="yes"/>

    <!-- 
	
    This is a sample XML stylesheet which doesn't really do anything since the input XML is already in the correct format. It does
    however show the minimum XML (values and attributes) necessary for the RegularGrid2DStreamDataBuilder class in the
    S100TidalHeightsAndStreamsGenerator to function.
	
    -->
    
    <xsl:template match="//Current">
        <root>
            <Current>
                <xsl:attribute name="Format">
                    <xsl:value-of select="@Format" />
                </xsl:attribute>
                
                <xsl:for-each select="Value">
                    <Value>
                        <xsl:copy-of select="text()" />
                    </Value>
                </xsl:for-each>
            </Current>
        </root>        
    </xsl:template> 
</xsl:stylesheet>
