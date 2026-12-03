using PureHDF;
using S100TidalHeightsAndStreamsGenerator.Base;
using S100TidalHeightsAndStreamsGenerator.Exceptions;
using System.Globalization;
using System.Reflection;
using System.Runtime.Remoting;
using System.Text.RegularExpressions;
using System.Xml;
using static S100TidalHeightsAndStreamsGenerator.Types.Enumerations;

namespace S100TidalHeightsAndStreamsGenerator.Hdf5
{
    public abstract class H5_ItemBase
    {
        /// <summary>
        ///     Verifies value against specified valid values
        /// </summary>
        /// <param name="fieldName"></param>
        /// <param name="attributeNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="valueToValidateAgainst"></param>
        /// <returns>true if it's an allowed value</returns>
        private static bool VerifyAllowedValues(string fieldName, XmlNode attributeNode, Dictionary<string, string> attributesDictionary, string valueToValidateAgainst)
        {
            bool? conditionResult = null;

            // first check for general allowed values
            if (attributeNode.ChildNodes?.Count > 0 && attributeNode.SelectSingleNode("AllowedValues") != null)
            {
                XmlNodeList? allowedValueNodes = attributeNode.SelectNodes($"AllowedValues/AllowedValue[text()='{valueToValidateAgainst}']");
                if (allowedValueNodes?.Count == 0)
                {
                    conditionResult = false;
                }
            }

            // and then conditionally allowed values
            XmlNodeList? conditionNodes = attributeNode.SelectNodes($"Conditions/Condition[@field='{fieldName}']");
            if (conditionNodes?.Count > 0)
            {
                foreach (XmlNode conditionNode in conditionNodes)
                {
                    if (conditionNode.Attributes?.Count > 0)
                    {
                        var refersTo = conditionNode.Attributes["refersTo"]?.InnerText.ToString() ?? string.Empty;
                        var value = conditionNode.Attributes["value"]?.InnerText.ToString() ?? string.Empty;
                        var operatorType = conditionNode.Attributes["operator"]?.InnerText.ToString() ?? string.Empty;
                        var mode = conditionNode.Attributes["mode"]?.InnerText.ToString() ?? string.Empty;

                        if (conditionResult == null) // initial mode is always default assignment
                        {
                            mode = "";
                        }

                        var splittedRefersTo = refersTo.Split("/", StringSplitOptions.RemoveEmptyEntries);
                        if (splittedRefersTo.Length > 2)
                        {
                            refersTo = "";
                            for (int i = 0; i < splittedRefersTo.Length; i++)
                            {
                                refersTo += splittedRefersTo[i];
                                if (i > 1)
                                {
                                    refersTo += $"{splittedRefersTo[i]}_x";
                                }
                            }
                        }

                        if (attributesDictionary.ContainsKey(refersTo))
                        {
                            string referredValue = attributesDictionary[refersTo];
                            if (value.Equals(referredValue))
                            {
                                if (conditionNode.ChildNodes?.Count > 0 && conditionNode.ChildNodes[0]?.Name.Equals("AllowedValues") == true)
                                {
                                    var allowedValueNodes = conditionNode.SelectNodes($"AllowedValues/AllowedValue[text()='{valueToValidateAgainst}']");
                                    conditionResult &= allowedValueNodes?.Count > 0;
                                }
                            }
                        }
                    }
                }
            }

            return conditionResult == null ? true : (bool)conditionResult;
        }

        /// <summary>
        ///     Verifies conditions as specified in the XML template against the provided key/value collection
        /// </summary>
        /// <param name="attributeNode"></param>
        /// <returns>true if condition(s) are met</returns>
        private static bool VerifyConditions(string fieldName, XmlNode attributeNode, Dictionary<string, string> attributesDictionary)
        {
            XmlNodeList? conditionNodes = attributeNode.SelectNodes($"Conditions/Condition[@field='{fieldName}']");
            bool? conditionResult = null;
            if (conditionNodes?.Count > 0)
            {
                foreach (XmlNode conditionNode in conditionNodes)
                {
                    if (conditionNode.Attributes?.Count > 0)
                    {
                        var refersTo = conditionNode.Attributes["refersTo"]?.InnerText.ToString() ?? string.Empty;
                        var value = conditionNode.Attributes["value"]?.InnerText.ToString() ?? string.Empty;
                        var operatorType = conditionNode.Attributes["operator"]?.InnerText.ToString() ?? string.Empty;
                        var mode = conditionNode.Attributes["mode"]?.InnerText.ToString() ?? string.Empty;

                        if (conditionResult == null) // initial mode is always default assignment
                        {
                            mode = "";
                        }

                        var splittedRefersTo = refersTo.Split("/", StringSplitOptions.RemoveEmptyEntries);
                        if (splittedRefersTo.Length > 2)
                        {
                            refersTo = "";
                            for (int i = 0; i < splittedRefersTo.Length; i++)
                            {
                                if (i == 0 || i == splittedRefersTo.Length - 1)
                                {
                                    refersTo += $"/{splittedRefersTo[i]}";
                                }
                                else
                                {
                                    refersTo += $"/{splittedRefersTo[i]}_x";
                                }
                            }
                        }

                        if (attributesDictionary.ContainsKey(refersTo))
                        {
                            string referredValue = attributesDictionary[refersTo];
                            switch (operatorType.ToUpper())
                            {
                                case "EQUALS":
                                    switch (mode.ToUpper())
                                    {
                                        case "OR":
                                            conditionResult |= value.Trim().Equals(referredValue);
                                            break;

                                        case "AND":
                                            conditionResult &= value.Trim().Equals(referredValue);
                                            break;

                                        default:
                                            conditionResult = value.Trim().Equals(referredValue);
                                            break;
                                    }
                                    break;

                                case "NOT-EQUALS":
                                    switch (mode.ToUpper())
                                    {
                                        case "OR":
                                            conditionResult |= value.Trim().Equals(referredValue) == false;
                                            break;

                                        case "AND":
                                            conditionResult &= value.Trim().Equals(referredValue) == false;
                                            break;

                                        default:
                                            conditionResult = value.Trim().Equals(referredValue) == false;
                                            break;
                                    }
                                    break;

                                case "LARGER":

                                    break;

                                case "LARGER-OR-EQUALS":

                                    break;

                                case "SMALLER":

                                    break;

                                case "SMALLER-OR-EQUALS":

                                    break;

                            }
                        }
                        else
                        {
                            conditionResult = false;
                        }
                    }                    
                }
            }

            return conditionResult == null ? true : (bool)conditionResult;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="templateNode"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="timeIndex"></param>
        /// <returns></returns>
        protected static void ValidateAttributeValues(XmlNode templateNode, Dictionary<string, string> attributesDictionary, short timeIndex = -1)
        {
            var validationErrors = new Dictionary<string, string>();

            XmlNodeList? attributeNodes = templateNode.SelectNodes("Attributes/Attribute");
            if (attributeNodes != null && attributeNodes.Count > 0)
            {
                string level = GetLevel(templateNode) + "/";
                var currentCulture = Thread.CurrentThread.CurrentCulture;

                foreach (XmlNode attributeNode in attributeNodes)
                {
                    if (attributeNode.Attributes?.Count > 0)
                    {
                        var name = attributeNode.Attributes["name"]?.InnerText.ToString() ?? string.Empty;
                        var type = attributeNode.Attributes["type"]?.InnerText.ToString() ?? string.Empty;
                        var mask = attributeNode.Attributes["mask"]?.InnerText.ToString() ?? string.Empty;
                        var fillValueString = attributeNode.Attributes["fillValue"]?.InnerText.ToString() ?? string.Empty;
                        var minOccurs = attributeNode.Attributes["minOccurs"]?.InnerText.ToString() ?? string.Empty;
                        var maxOccurs = attributeNode.Attributes["maxOccurs"]?.InnerText.ToString() ?? string.Empty;
                        var minInclusiveString = attributeNode.Attributes["minInclusive"]?.InnerText.ToString() ?? string.Empty;
                        var maxInclusiveString = attributeNode.Attributes["maxInclusive"]?.InnerText.ToString() ?? string.Empty;
                        var minExclusiveString = attributeNode.Attributes["minExclusive"]?.InnerText.ToString() ?? string.Empty;

                        XmlNode? parentNode = attributeNode.ParentNode?.ParentNode;
                        if (parentNode?.Attributes?.Count > 0)
                        {
                            var parentNodeName = parentNode.Attributes["name"]?.InnerText ?? "/";
                            var isFeature = parentNode.Attributes["feature"]?.InnerText ?? "no";
                            var isFeatureInstance = parentNode.Attributes["feature_instance"]?.InnerText ?? "no";

                            if (!attributesDictionary.ContainsKey($"{level}{name}"))
                            {
                                bool conditionResult = VerifyConditions("minOccurs", attributeNode, attributesDictionary);
                                if (minOccurs.Equals("1") && conditionResult)
                                {
                                    validationErrors.Add($"{level}{name}", $"Attribute its minOccurs is set to 1 but attribute does not exist");
                                }
                            }
                            else
                            {
                                var valueString = attributesDictionary[$"{level}{name}"] ?? string.Empty;

                                switch (type.ToUpper())
                                {
                                    case "FLOAT":
                                    case "DOUBLE":
                                    case "INT":
                                    case "UINT":
                                    case "SHORT":
                                    case "USHORT":
                                    case "BYTE":
                                        // handle numerical (int, double, float) validation
                                        if (double.TryParse(valueString.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out var doubleValue))
                                        {
                                            double fillValue = -1;
                                            if (!String.IsNullOrEmpty(fillValueString) && !double.TryParse(fillValueString.Replace(",", "."), NumberStyles.Float, new CultureInfo("en-US"), out fillValue))
                                            {
                                                fillValue = -1;
                                            }

                                            // if specified, do allowed values check
                                            bool allowedValuesCheck = VerifyAllowedValues("", attributeNode, attributesDictionary, valueString);
                                            if (!allowedValuesCheck)
                                            {
                                                validationErrors.Add($"{level}{name}", $"Value {valueString} is not allowed!");
                                            }

                                            // check conditionality
                                            bool conditionalityCheck = VerifyConditions("", attributeNode, attributesDictionary);
                                            if (!conditionalityCheck)
                                            {
                                                validationErrors.Add($"{level}{name}", $"Attribute fails the specified conditions!");
                                            }

                                            // then if specified, do bounds checking
                                            if (!String.IsNullOrEmpty(minInclusiveString) && double.TryParse(minInclusiveString.Replace(minInclusiveString.Contains('.') ? "." : ",", currentCulture.NumberFormat.NumberDecimalSeparator), out var minInclusive))
                                            {
                                                bool conditionResult = VerifyConditions("minInclusive", attributeNode, attributesDictionary);
                                                if (doubleValue < minInclusive && conditionResult && fillValue != -1 && doubleValue != fillValue)
                                                {
                                                    validationErrors.Add($"{level}{name}", $"Attribute minInclusiveString is set to {minInclusiveString} but value is smaller! ({valueString})");
                                                }
                                            }

                                            if (!String.IsNullOrEmpty(maxInclusiveString) && double.TryParse(maxInclusiveString.Replace(maxInclusiveString.Contains('.') ? "." : ",", currentCulture.NumberFormat.NumberDecimalSeparator), out var maxInclusive))
                                            {
                                                bool conditionResult = VerifyConditions("maxInclusive", attributeNode, attributesDictionary);
                                                if (doubleValue > maxInclusive && conditionResult && fillValue != -1 && doubleValue != fillValue)
                                                {
                                                    validationErrors.Add($"{level}{name}", $"Attribute maxInclusiveString is set to {maxInclusiveString} but value is smaller! ({valueString})");
                                                }
                                            }

                                            if (!String.IsNullOrEmpty(minExclusiveString) && double.TryParse(minExclusiveString.Replace(minExclusiveString.Contains('.') ? "." : ",", currentCulture.NumberFormat.NumberDecimalSeparator), out var minExclusive))
                                            {
                                                bool conditionResult = VerifyConditions("minExclusive", attributeNode, attributesDictionary);
                                                if (doubleValue <= minExclusive && conditionResult && fillValue != -1 && doubleValue != fillValue)
                                                {
                                                    validationErrors.Add($"{level}{name}", $"Attribute minExclusiveString is set to {minExclusiveString} but value is smaller or equal! ({valueString})");
                                                }
                                            }
                                        }
                                        else
                                        {
                                            validationErrors.Add($"{level}{name}", $"Type failure! Attribute should be of type '{type}'!");
                                        }
                                        break;

                                    case "DATETIME":
                                        // handle datetime validation
                                        if (DateTime.TryParse(valueString, out var datetimeValue))
                                        {
                                            if (!String.IsNullOrEmpty(minInclusiveString))
                                            {
                                                if (DateTime.TryParse(minInclusiveString, out var minInclusive))
                                                {
                                                    bool conditionResult = VerifyConditions("minInclusive", attributeNode, attributesDictionary);
                                                    if (datetimeValue < minInclusive && conditionResult)
                                                    {
                                                        validationErrors.Add($"{level}{name}", $"Attribute minInclusiveString is set to {minInclusiveString} but value is smaller or equal! ({datetimeValue})");
                                                    }
                                                }
                                            }

                                            if (!String.IsNullOrEmpty(maxInclusiveString))
                                            {
                                                if (DateTime.TryParse(maxInclusiveString, out var maxInclusive))
                                                {
                                                    bool conditionResult = VerifyConditions("maxInclusive", attributeNode, attributesDictionary);
                                                    if (datetimeValue > maxInclusive && conditionResult)
                                                    {
                                                        validationErrors.Add($"{level}{name}", $"Attribute maxInclusiveString is set to {maxInclusiveString} but value is smaller or equal! ({datetimeValue})");
                                                    }
                                                }
                                            }

                                            if (!String.IsNullOrEmpty(minExclusiveString))
                                            {
                                                if (DateTime.TryParse(minExclusiveString, out var minExclusive))
                                                {
                                                    bool conditionResult = VerifyConditions("minExclusive", attributeNode, attributesDictionary);
                                                    if (datetimeValue <= minExclusive && conditionResult)
                                                    {
                                                        validationErrors.Add($"{level}{name}", $"Attribute minExclusiveString is set to {minExclusiveString} but value is smaller or equal! ({datetimeValue})");
                                                    }
                                                }
                                            }
                                        }
                                        else
                                        {
                                            validationErrors.Add($"{level}{name}", $"Type failure! Attribute should be of type '{type}'!");
                                        }
                                        break;

                                    default:
                                        // no checks for strings or enums!
                                        if (int.TryParse(valueString, out var intValue))
                                        {
                                            // if specified, do allowed values check
                                            bool allowedValuesCheck = VerifyAllowedValues("", attributeNode, attributesDictionary, valueString);
                                            if (!allowedValuesCheck)
                                            {
                                                validationErrors.Add($"{level}{name}", $"Value {valueString} is not allowed!");
                                            }
                                        }

                                        break;
                                }
                            }
                        }
                    }
                }
            }

            if (validationErrors.Count > 0)
            {
                throw new AttributeValidationFailedException(validationErrors);
            }
        }

        /// <summary>
        ///     Create dataset of type specified by string to create and add items and write to an HDF5 dataset
        /// </summary>
        /// <param name="objectType">type of object as string</param>
        /// <returns></returns>
        /// <exception cref="Exception">When type can't be created</exception>
        protected static object CreateDataSetType(string objectType)
        {
            var asm = Assembly.GetExecutingAssembly();
            ObjectHandle? handle = Activator.CreateInstance(asm.GetName().ToString(), $"S100TidalHeightsAndStreamsGenerator.Hdf5.Hdf5{objectType}DataSet");
            if (handle != null)
            {
                var datasetInstance = handle.Unwrap();

                if (datasetInstance != null)
                {
                    return datasetInstance;
                }
            }

            throw new Exception($"Couldn't create type '{objectType}'!");
        }

        /// <summary>
        ///     Create datatype that is associated with the dataset type
        /// </summary>
        /// <param name="objectType"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static object CreateDataType(string objectType)
        {
            var asm = Assembly.GetExecutingAssembly();
            ObjectHandle? handle = Activator.CreateInstance(asm.GetName().ToString(), $"S100TidalHeightsAndStreamsGenerator.Types.{objectType}");
            if (handle != null)
            {
                var datasetInstance = handle.Unwrap();

                if (datasetInstance != null)
                {
                    return datasetInstance;
                }
            }

            throw new Exception($"Couldn't create type '{objectType}'!");
        }

        /// <summary>
        ///     Processes an attribute to a strongly typed H5Attribute based on its type and value
        /// </summary>
        /// <param name="name"></param>
        /// <param name="type"></param>
        /// <param name="value"></param>
        /// <param name="mask"></param>
        protected static (string key, H5Attribute value) ProcessH5Attribute(string name, string type, string value, string mask = "")
        {
            switch (type.ToUpper())
            {
                case "BYTE":
                case "UINT8":
                    if (!byte.TryParse(value, out byte byteValue))
                    {
                        byteValue = 0;
                    }

                    return (name, new H5Attribute(byteValue));

                case "SHORT":
                case "INT16":
                    if (!short.TryParse(value, out short shortValue))
                    {
                        shortValue = -1;
                    }

                    return (name, new H5Attribute(shortValue));

                case "USHORT":
                case "UINT16":
                    if (!ushort.TryParse(value, out ushort ushortValue))
                    {
                        ushortValue = 0;
                    }

                    return (name, new H5Attribute(ushortValue));

                case "INT":
                case "INT32":
                    if (!int.TryParse(value, out int intValue))
                    {
                        intValue = -1;
                    }

                    return (name, new H5Attribute(intValue));

                case "UINT":
                case "UINT32":
                    if (!uint.TryParse(value, out uint uintValue))
                    {
                        uintValue = 0;
                    }

                    return (name, new H5Attribute(uintValue));

                case "LONG":
                case "INT64":
                    if (!long.TryParse(value, out long longValue))
                    {
                        longValue = -1;
                    }

                    return (name, new H5Attribute(longValue));

                case "DOUBLE":
                    if (!double.TryParse(value, value.Contains(',') ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out double doubleValue))
                    {
                        doubleValue = -1.0;
                    }

                    return (name, new H5Attribute(doubleValue));

                case "FLOAT":
                    if (!float.TryParse(value, value.Contains(',') ? new CultureInfo("nl-NL") : new CultureInfo("en-US"), out float floatValue))
                    {
                        floatValue = -1f;
                    }

                    return (name, new H5Attribute(floatValue));

                case "STRING":
                    return (name, new H5Attribute(value));

                case "DATETIME":
                    if (!DateTime.TryParse(value, out DateTime datetimeValue))
                    {
                        datetimeValue = DateTime.MinValue;
                    }

                    if (!String.IsNullOrEmpty(mask))
                    {
                        if (mask.EndsWith('Z'))
                        {
                            return (name, new H5Attribute(datetimeValue.ToUniversalTime().ToString(mask)));
                        }

                        return (name, new H5Attribute(datetimeValue.ToString(mask)));
                    }

                    return (name, new H5Attribute(datetimeValue.ToString("yyyyMMddTHHmmssZ")));

                case "CV_COMMONPOINTRULE":
                    var cprEnumValue = Enum.Parse<Hdf5CommonPointRule>(value);
                    return (name, new H5Attribute(cprEnumValue));

                case "S100_HDF_DATACODINGFORMAT":
                    var dcfEnumValue = Enum.Parse<Hdf5DataCodingFormat>(value);
                    return (name, new H5Attribute(dcfEnumValue));

                case "S104_DATADYNAMICITY":
                    var ddtyEnumValue = Enum.Parse<Hdf5DataDynamicity>(value);
                    return (name, new H5Attribute(ddtyEnumValue));

                case "S111_DEPTHTYPEINDEX":
                    var dtiEnumValue = Enum.Parse<Hdf5DepthTypeIndex>(value);
                    return (name, new H5Attribute(dtiEnumValue));

                case "S100_CV_INTERPOLATIONMETHOD":
                    var itEnumValue = Enum.Parse<Hdf5InterpolationType>(value);
                    return (name, new H5Attribute(itEnumValue));

                case "CV_SEQUENCETYPE":
                    var setEnumValue = Enum.Parse<Hdf5SequenceType>(value);
                    return (name, new H5Attribute(setEnumValue));

                case "TYPEOFHORIZONTALCRS":
                    var tohcEnumValue = Enum.Parse<Hdf5TypeOfHorizontalCRS>(value);
                    return (name, new H5Attribute(tohcEnumValue));

                case "VERTICALDATUMREFERENCE":
                    var vdrEnumValue = Enum.Parse<Hdf5VerticalDatumReference>(value);
                    return (name, new H5Attribute(vdrEnumValue));

                case "S104_STATIONTYPE":
                    var stEnumValue = Enum.Parse<Hdf5StationType>(value);
                    return (name, new H5Attribute(stEnumValue));

                case "S104_TYPEOFTIDE":
                    var totEnumValue = Enum.Parse<Hdf5TypeOfTide>(value);
                    return (name, new H5Attribute(totEnumValue));

                case "VERTICALCOORDINATEBASE":
                    var vcbEnumValue = Enum.Parse<Hdf5VerticalCoordinateBase>(value);
                    return (name, new H5Attribute(vcbEnumValue));

                case "DATAOFFSETCODE":
                    var docEnumValue = Enum.Parse<Hdf5DataOffsetCode>(value);
                    return (name, new H5Attribute(docEnumValue));

                // currently not use!
                case "TYPEOFCURRENTDATAENUM":
                    var tcdEnumValue = Enum.Parse<Hdf5TypeOfCurrentData>(value);
                    return (name, new H5Attribute(tcdEnumValue));

                default:
                    throw new TypeNotSupportedException(name, value, type);
            }
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="attributeNodes"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        protected static (Dictionary<string, List<string>> flatAttributres, Dictionary<string, H5Attribute> processedAttributes) CreateH5Attributes(XmlNodeList? attributeNodes, Dictionary<string, string> attributesDictionary, string level = "/")
        {
            if (attributeNodes == null)
            {
                throw new ArgumentNullException(nameof(attributeNodes));
            }

            if (attributesDictionary is null)
            {
                throw new ArgumentNullException(nameof(attributesDictionary));
            }

            var flatAttributes = new Dictionary<string, List<string>>();
            var processedAttributes = new Dictionary<string, H5Attribute>();
            foreach (XmlNode attributeNode in attributeNodes)
            {
                if (attributeNode.Attributes?.Count > 0)
                {
                    var name = attributeNode.Attributes["name"]?.InnerText.ToString() ?? string.Empty;
                    var type = attributeNode.Attributes["type"]?.InnerText.ToString() ?? string.Empty;
                    var mask = attributeNode.Attributes["mask"]?.InnerText.ToString() ?? string.Empty;

                    if (!String.IsNullOrEmpty(name) && !String.IsNullOrEmpty(type))
                    { 
                        IEnumerable<KeyValuePair<string, string>> dictionaryItem;

                        if (level.Contains('_') && !level.Contains("Group_F"))
                        {
                            var regex = new Regex("([0-9]{2,3})");
                            string key = "/" + regex.Replace(level, "x") + name;
                            dictionaryItem = attributesDictionary.Where(ad => ad.Key.Equals(key));
                        }
                        else
                        {
                            dictionaryItem =
                                attributesDictionary.Where(ad => ad.Key.Equals($"{level}{name}"));
                        }

                        string value = "";
                        if (dictionaryItem != null)
                        {
                            value = dictionaryItem.FirstOrDefault().Value;
                        }

                        if (!String.IsNullOrEmpty(name) && !String.IsNullOrEmpty(type) && value != null)
                        {
                            var codeList = attributeNode.Attributes["codeList"]?.InnerText.ToString() ?? string.Empty;
                            if (!String.IsNullOrEmpty(codeList) && type.Equals("HDF5Enum"))
                            {
                                type = codeList.LastPart("#");
                            }

                            var processedAttribute = ProcessH5Attribute(name, type, value, mask);
                            processedAttributes.Add(processedAttribute.key, processedAttribute.value);

                            flatAttributes.Add(name, new List<string> { value });
                        }
                    }
                }
            }

            return (flatAttributes, processedAttributes);
        }

        /// <summary>
        ///     Parses the XML in the specified XML dom and matches it with the specified attributes
        /// </summary>
        /// <param name="node"></param>
        /// <param name="attributesDictionary"></param>
        /// <param name="level"></param>
        protected static Dictionary<string, H5Attribute> ParseXMLTemplate(XmlNode node, Dictionary<string, string> attributesDictionary, string level)
        {
            if (node.Attributes != null && node.Attributes.Count > 0)
            {
                var attributesValue = node.Attributes["attributes"]?.InnerText.ToString() ?? string.Empty;
                if (attributesValue.ToUpper().Equals("YES"))
                {
                    XmlNodeList? attributeNodes = node.SelectNodes("Attributes/Attribute");
                    if (attributeNodes != null && attributeNodes.Count > 0)
                    {
                        (_, Dictionary<string, H5Attribute>? processedAttributes) = CreateH5Attributes(attributeNodes, attributesDictionary, level);
                        return processedAttributes;
                    }
                }
            }

            return new Dictionary<string, H5Attribute>();
        }

        /// <summary>
        ///     Retrieve attribute value as specified in the XML template
        /// </summary>
        /// <param name="node"></param>
        /// <param name="attributeName"></param>
        /// <returns></returns>
        /// <exception cref="ArgumentNullException"></exception>
        protected static string GetXMLTemplateAttributeValue(XmlNode node, string attributeName)
        {
            if (node is null)
            {
                throw new ArgumentNullException(nameof(node));
            }

            var attributeValue = node.Attributes?[attributeName]?.InnerText.ToString() ?? string.Empty;
            return attributeValue;
        }

        /// <summary>
        /// 
        /// </summary>
        /// <param name="currentNode"></param>
        /// <returns></returns>
        protected static string GetLevel(XmlNode currentNode)
        {
            string level = string.Empty;
            if (currentNode.ParentNode != null && currentNode.ParentNode.Name != "#document")
            {
                level = GetLevel(currentNode.ParentNode);
            }

            if (currentNode?.ParentNode?.Name != "#document")
            {
                if (currentNode?.Attributes != null && currentNode?.Attributes.Count > 0)
                {
                    level += "/" + currentNode.Attributes["name"]?.Value.ToString() ?? string.Empty;

                    if (currentNode.Attributes["multiple"] != null &&
                        currentNode.Attributes["multiple"]?.Value != null &&
                        currentNode.Attributes["multiple"].Value.ToUpper().Equals("TRUE"))
                    {
                        level += "_x";
                    }
                }
                else
                {
                    level += "/" + currentNode?.Name ?? string.Empty;
                }
            }

            return level;
        }

    }
}
