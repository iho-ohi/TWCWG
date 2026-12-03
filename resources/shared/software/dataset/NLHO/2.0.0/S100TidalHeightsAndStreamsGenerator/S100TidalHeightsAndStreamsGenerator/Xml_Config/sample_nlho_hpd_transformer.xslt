<?xml version="1.0" encoding="utf-8"?>
<xsl:stylesheet version="1.0" xmlns:xsl="http://www.w3.org/1999/XSL/Transform" xmlns:nlho="http://www.hydro.nl/gml" xmlns:gml="http://www.opengis.net/gml">
	<xsl:output method="xml" version="1.0" encoding="UTF-8" indent="yes"/>
	
	<!-- 
	
	This is a sample XML stylesheet which doesn't really do anything since the input XML is already in the correct format. It does
	however show the minimum XML (values and attributes) necessary for the HP33TidalStreamsStationDataBuilder class in the
  S100TidalHeightsAndStreamsGenerator to function.
	
	-->
	
	<xsl:template match="/nlho:featureCollection">
		<nlho:featureCollection>
			<gml:boundedBy>
				<xsl:copy-of select="gml:boundedBy/*"/>
			</gml:boundedBy>
			
			<nlho:Min6Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Min6Layer/gml:FeatureCollection/gml:featureMember/nlho:Min6[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Min6>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Min6>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Min6Layer>
			
			<nlho:Min5Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Min5Layer/gml:FeatureCollection/gml:featureMember/nlho:Min5[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Min5>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Min5>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Min5Layer>
			
			<nlho:Min4Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Min4Layer/gml:FeatureCollection/gml:featureMember/nlho:Min4[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Min4>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Min4>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Min4Layer>
			
			<nlho:Min3Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Min3Layer/gml:FeatureCollection/gml:featureMember/nlho:Min3[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Min3>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Min3>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Min3Layer>
			
			<nlho:Min2Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Min2Layer/gml:FeatureCollection/gml:featureMember/nlho:Min2[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Min2>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Min2>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Min2Layer>
			
			<nlho:Min1Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Min1Layer/gml:FeatureCollection/gml:featureMember/nlho:Min1[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Min1>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Min1>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Min1Layer>
			
			<nlho:ZeroLayer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:ZeroLayer/gml:FeatureCollection/gml:featureMember/nlho:Zero[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Zero>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Zero>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:ZeroLayer>
			
			<nlho:Plus1Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Plus1Layer/gml:FeatureCollection/gml:featureMember/nlho:Plus1[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Plus1>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Plus1>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Plus1Layer>
			
			<nlho:Plus2Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Plus2Layer/gml:FeatureCollection/gml:featureMember/nlho:Plus2[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Plus2>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Plus2>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Plus2Layer>
			
			<nlho:Plus3Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Plus3Layer/gml:FeatureCollection/gml:featureMember/nlho:Plus3[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Plus3>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Plus3>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Plus3Layer>
			
			<nlho:Plus4Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Plus4Layer/gml:FeatureCollection/gml:featureMember/nlho:Plus4[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Plus4>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Plus4>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Plus4Layer>
			
			<nlho:Plus5Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Plus5Layer/gml:FeatureCollection/gml:featureMember/nlho:Plus5[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Plus5>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Plus5>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Plus5Layer>
			
			<nlho:Plus6Layer>
				<gml:FeatureCollection>
					<xsl:for-each select="nlho:Plus6Layer/gml:FeatureCollection/gml:featureMember/nlho:Plus6[CODE='Ts_Feb']">
						<gml:featureMember>
							<nlho:Plus6>
								<xsl:attribute name="fid">
								  <xsl:value-of select="@fid"/>
								</xsl:attribute>
								<xsl:attribute name="foid">
								  <xsl:value-of select="@foid"/>
								</xsl:attribute>
								<GEOM>
									<gml:Point>
										<xsl:attribute name="srsDimension">
											<xsl:value-of select="GEOM/gml:Point/@srsDimension" />
										</xsl:attribute>
										<xsl:attribute name="srsName">
											<xsl:value-of select="GEOM/gml:Point/@srsName" />
										</xsl:attribute>
										<gml:pos>
											<xsl:value-of select="GEOM/gml:Point/gml:pos" />
										</gml:pos>
									</gml:Point>
								</GEOM>
								<CODE>Ts_Feb</CODE>
								<OBJNAM>
									<xsl:value-of select="OBJNAM"/>
								</OBJNAM>	
								<NOTTXT>
									<xsl:value-of select="NOTTXT"/>
								</NOTTXT>
								<CURVEL>
									<xsl:value-of select="CURVEL"/>
								</CURVEL>
								<ORIENT>
									<xsl:value-of select="ORIENT"/>
								</ORIENT>
								<INFORM>
									<xsl:value-of select="INFORM"/>
								</INFORM>
							</nlho:Plus6>
						</gml:featureMember>
					</xsl:for-each>
				</gml:FeatureCollection>
			</nlho:Plus6Layer>
			
		</nlho:featureCollection>
	</xsl:template>
</xsl:stylesheet>