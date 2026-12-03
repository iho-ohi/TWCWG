# Introduction 
This is a supplemental Nuget package for the S100TidalHeightsAndStreamsGenerator and needs to be consumed by the application that wants to use the S100TidalHeightsAndStreamsGenerator 
Nuget package. It contains a number of configuration files and templates with which the S100TidalHeightsAndStreamsGenerator can generate its output. The following folders (with 
files) can be found:

* H5_Templates
This folder contains all the files that describe the internal HDF5 structure. They are version agnostic meaning they represent only the latest version. When the S-104 and/or S-111
version changes, these XML files need to be adjusted accordingly. Each XML file not only describes the structure it also contains (some) internal validation. When an attribute
is specified there can be a child attribute called Conditions that specify the conditions that need to be specified. For example the attribute horizontalCS can contain the value 
6422 if typeOfHorizontalCRS is set to 1. If it is set to 2 the valid values can be 4400 and 4500. 

[code]
<Attribute name="horizontalCS" type="int" maxOccurs="1" minOccurs="1">
	<Conditions>
		<Condition field="minOccurs" onFailValue="0" refersTo="/horizontalCRS" value="-1" operator="equals"/>
		<Condition field="" refersTo="/typeOfHorizontalCRS" value="1" operator="equals">
			<AllowedValues>
				<AllowedValue>6422</AllowedValue>
			</AllowedValues>
		</Condition>
		<Condition field="" refersTo="/typeOfHorizontalCRS" value="2" operator="equals">
			<AllowedValues>
				<AllowedValue>4400</AllowedValue>
				<AllowedValue>4500</AllowedValue>
			</AllowedValues>
		</Condition>
	</Conditions>
</Attribute>
[/code]

* NetCDF_Config
This is a folder with example XML configuration files which are used by the S100TidalHeightsAndStreamsGenerator to import the CDF based data. Each file has the structure similar
to the one posted below. Its content can vary and follow the needs of the Builder (in the S100TidalHeightsAndStreamsGenerator) it is used by. The first is an example for a CDF 
file format:

StroomatlasZeebrugge2024_S111_DCF2:
[code]
<?xml version="1.0" encoding="utf-8"?>
<Variables>
  <Variable name="xData" dimensions="1" dataType="double">Mesh1_nodes_x</Variable>
  <Variable name="yData" dimensions="1" dataType="double">Mesh1_nodes_y</Variable>
  <Variable name="timeData" dimensions="1" dataType="double">time</Variable>
  <Variable name="velvData" dimensions="2" dataType="single">v</Variable>
  <Variable name="veluData" dimensions="2" dataType="single">u</Variable>
  <TypeOfData>CDF</TypeOfData>
  <CoordinateSystem>ETRS89 / UTM zone 31N</CoordinateSystem>
  <TimeStamps>Relative</TimeStamps>
  <ReferenceTidalStation>Zeebrugge_2026_INT.xml</ReferenceTidalStation>
  <StartTime>2026-01-01</StartTime>
  <EndTime>2026-02-01</EndTime>
  <FlowSpeedUnit>Knots</FlowSpeedUnit>
</Variables>
[/code]

Every variable maps an internal variable to an external variable and lists it requirements. In the first row 'xData' maps to 'Mesh1_nodes_x' and needs to be of type double
and is a one dimensional array. It is used to retrieve stream values from a CDF file.
Other elements in the XML describe the type of data, which coordinate system, whether the input contains time relative data (with -6 to +6 hourly values), if a subset
of data (specified by start- and endtime) need to be retrieved from the file and if the flowspeed is in knots or m/s. If the timestamps are relative a reference
tidal station need to be specified which can be retrieved from the HP33 folder. The S104S111Console contains sample data that lists a number of those files for 
2026 for The Netherlands and Belgium tidal stations. 

Kustwacht_S104_DCF2:
[code]
<?xml version="1.0" encoding="utf-8" ?>
<Variables>
    <Variable name="xData" dimensions="1" dataType="double">lon</Variable>
    <Variable name="yData" dimensions="1" dataType="double">lat</Variable>
    <Variable name="timeData" dimensions="1" dataType="double">time</Variable>
    <Variable name="sepData" dimensions="3" dataType="float">se</Variable>
</Variables>
[/code]

This is a simplified version of a mapping file for a CDF based Builder. This file is used to retrieve waterlevels from a CDF file. It follows the same layout as the 
earlier specified XML. 

The S100TidalHeightsAndStreamsGenerator currently primarily is focused on CDF based files. However there are sometimes other file formats. Recently there was a
CSV based file that needed to be read. The following XML is used to map the CSV based file to the internal data structure of the Builder. 

BCP_gridvelocitytable_sigmaLayer_Zeebrugge-0101-0102-CSV_S111_DCF2:
[code]
<?xml version="1.0" encoding="utf-8"?>
<Variables>
  <Variable name="x" dimensions="0" dataType="double">2</Variable>
  <Variable name="y" dimensions="0" dataType="double">3</Variable>
  <Variable name="time" dimensions="0" dataType="double">0</Variable>
  <Variable name="mag" dimensions="0" dataType="single">9</Variable>
  <Variable name="dir" dimensions="0" dataType="single">10</Variable>
  <Variable name="point" dimensions="0" dataType="int16">1</Variable>
  <TypeOfData>CSV</TypeOfData>
  <CoordinateSystem>ETRS89 / UTM zone 31N</CoordinateSystem>
  <TimeStamps>Relative</TimeStamps>
  <ReferenceTidalStation>Zeebrugge_2026_INT.xml</ReferenceTidalStation>
  <StartTime>2026-01-01</StartTime>
  <EndTime>2026-02-01</EndTime>
  <FlowSpeedUnit>Knots</FlowSpeedUnit>
</Variables>
[/code]

In this case an internal variable maps to a position in the CSV file. For example the internal variable 'x' maps to the 2nd position in the comma separated file. 
Important to remember is that this pointing is 0-based. The first element is represented by position 0. In this case that is the internal variable 'time'. 

* Support
This folder contains the relevant feature catalogs specified by a fixed syntax: [standard]FC_[versionnumber].[date].xml. For example 'S-101FC_2.0.0.20241016'. 

* Xml_Config
This folder contains the XSLT transformation. Right now there are two listed starting by 'sample' but they are not used anymore. The folder is included for
future implementations and is the counter-part of NetCDF_Config. It contains mapping files for XML based Builders. Each XSLT file is a file to transform the
external XML file to an internal representation that can be used and read by the specific Builder. 