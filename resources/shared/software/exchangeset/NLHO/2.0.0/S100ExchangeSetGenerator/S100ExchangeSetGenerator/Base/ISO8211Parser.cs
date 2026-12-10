using EncDotNet.Iso8211;
using S100ExchangeSetGenerator.Exceptions;
using System.Buffers.Binary;
using System.Globalization;

namespace S100ExchangeSetGenerator.Base
{
    public class Iso8211Parser
    {
        /// <summary>
        ///     Returns true if the file can be loaded
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static bool IsLoadableFile(string fileName)
        {
            try
            {
                var document = EncDotNet.Iso8211.Iso8211DocumentReader.ReadFromFile(fileName);
                return document != null;
            }
            catch (Exception)
            {
                return false;
            }
        }

        /// <summary>
        ///     Retrieve the creation date from the 000 file which is retrieved from the DSRD field
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static DateTime GetCreationDateTimeFromFile(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return DateTime.MinValue;
            }

            var document = EncDotNet.Iso8211.Iso8211DocumentReader.ReadFromFile(fileName);
            var ddr = Iso8211DataDescriptiveRecordReader.Read(document.DataDescriptiveRecord!);

            foreach (var record in document.DataRecords)
            {
                foreach (var field in record.Fields)
                {
                    // ── DSSI: read raw bytes – bypass DDR-driven reader ───────────────
                    if (field.Tag == "DSID")
                    {
                        var fieldDef = ddr.GetFieldDefinition("DSID");
                        if (fieldDef != null)
                        {
                            var reader = new Iso8211FieldReader(fieldDef, field.Data);

                            reader.TryGetSubfield<string>("DSRD", out var dateString);
                            var date = DateTime.ParseExact(dateString, "yyyyMMdd", CultureInfo.InvariantCulture);
                            return date;
                        }
                    }
                }
            }

            return DateTime.MinValue;
        }

        /// <summary>
        ///     Retreives the dataset name from the 000 file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        public static string GetDatasetName(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return String.Empty;
            }

            var document = EncDotNet.Iso8211.Iso8211DocumentReader.ReadFromFile(fileName);
            var ddr = Iso8211DataDescriptiveRecordReader.Read(document.DataDescriptiveRecord!);

            foreach (var record in document.DataRecords)
            {
                foreach (var field in record.Fields)
                {
                    // ── DSSI: read raw bytes – bypass DDR-driven reader ───────────────
                    if (field.Tag == "DSID")
                    {
                        var fieldDef = ddr.GetFieldDefinition("DSID");
                        if (fieldDef is not null)
                        {
                            var reader = new Iso8211FieldReader(fieldDef, field.Data);
                            if (reader.TryGetSubfield<string>("DSNM", out var dsnm))
                            {
                                return dsnm;
                            }
                        }
                    }
                }
            }

            return string.Empty;
        }

        /// <summary>
        ///     Retrieve the boundingbox from the 000 file
        /// </summary>
        /// <param name="fileName"></param>
        /// <returns></returns>
        /// <exception cref="Exception"></exception>
        public static (double minLat, double maxLat,  double minLon, double maxLon) GetBoundingBoxFromFile(string fileName)
        {
            if (fileName.ToUpper().EndsWith(".XML"))
            {
                return (-1.0, -1.0, -1.0, -1.0);
            }

            var document = EncDotNet.Iso8211.Iso8211DocumentReader.ReadFromFile(fileName);
            var ddr = Iso8211DataDescriptiveRecordReader.Read(document.DataDescriptiveRecord!);

            // ── 2. Coordinate scale factors ───────────────────────────────────────────────
            //
            // The DSSI field uses format (3b48, 10b14):
            //   3 × b48  = three 8-byte signed int64s  (DCOX, DCOY, DCOZ)
            //   10 × b14 = ten 4-byte signed int32s    (CMFX, CMFY, CMFZ, NOIR, …)
            //
            // EncDotNet.Iso8211 0.5.0 does not recognise b48 as a valid binary format code
            // (it expects b1n = unsigned, b2n = signed, so b48 is treated as invalid and
            // skipped). This shifts all subsequent subfield offsets by 12 bytes, making the
            // DDR-driven reader return 0 for CMFX/CMFY.
            //
            // Work-around: read field.Data directly with BinaryPrimitives using the known
            // S-101 DSSI byte layout:
            //   offset  0 –  7 : DCOX (Int64 LE)
            //   offset  8 – 15 : DCOY (Int64 LE)
            //   offset 16 – 23 : DCOZ (Int64 LE)
            //   offset 24 – 27 : CMFX (Int32 LE)
            //   offset 28 – 31 : CMFY (Int32 LE)
            //   …
            long dcox = 0, dcoy = 0;
            int cmfx = 10_000_000;   // S-101 default; overwritten from DSSI
            int cmfy = 10_000_000;

            double minLat = double.MaxValue, maxLat = double.MinValue;
            double minLon = double.MaxValue, maxLon = double.MinValue;
            int coordPairsFound = 0;

            // ── 3. Walk every data record ─────────────────────────────────────────────────
            foreach (var record in document.DataRecords)
            {
                foreach (var field in record.Fields)
                {
                    // ── DSSI: read raw bytes – bypass DDR-driven reader ───────────────
                    if (field.Tag == "DSSI")
                    {
                        var d = field.Data.AsSpan();
                        if (d.Length >= 32)
                        {
                            dcox = BinaryPrimitives.ReadInt64LittleEndian(d[0..]);
                            dcoy = BinaryPrimitives.ReadInt64LittleEndian(d[8..]);
                            // DCOZ at d[16] – not needed
                            cmfx = BinaryPrimitives.ReadInt32LittleEndian(d[24..]);
                            cmfy = BinaryPrimitives.ReadInt32LittleEndian(d[28..]);
                        }
//                        Console.WriteLine($"[DSSI] DCOX={dcox}  DCOY={dcoy}  CMFX={cmfx}  CMFY={cmfy}");
                        continue;
                    }

                    // For all geometry fields we still need the DDR to understand repeating
                    // group structure (field tag, subfield indices).
                    var fieldDef = ddr.GetFieldDefinition(field.Tag);
                    if (fieldDef is null)
                        continue;

                    // ── C2IL: 2-D Integer Coordinate List ────────────────────────────
                    //
                    // DDR descriptor: *YCOO!XCOO  Format: (2b24)
                    // Each group = one (YCOO, XCOO) coordinate pair.
                    // GetSubfieldAt: index 0 = YCOO, index 1 = XCOO.
                    if (field.Tag == "C2IL")
                    {
                        var reader = new Iso8211FieldReader(fieldDef, field.Data);
                        foreach (var group in reader.GetSubfieldGroups())
                        {
                            int rawY = group.GetSubfieldAt<int>(0); // YCOO
                            int rawX = group.GetSubfieldAt<int>(1); // XCOO
                            UpdateBounds((dcoy + rawY) / (double)cmfy,
                                         (dcox + rawX) / (double)cmfx);
                            coordPairsFound++;
                        }
                    }

                    // ── C3IL: 3-D Integer Coordinate List ────────────────────────────
                    //
                    // DDR descriptor: VCID\*YCOO!XCOO!ZCOO  Format: (b11,(3b24))
                    // Non-repeating VCID prefix, then repeating triples.
                    // GetSubfieldAt in each group: index 0 = YCOO, index 1 = XCOO.
                    else if (field.Tag == "C3IL")
                    {
                        var reader = new Iso8211FieldReader(fieldDef, field.Data);
                        foreach (var group in reader.GetSubfieldGroups())
                        {
                            int rawY = group.GetSubfieldAt<int>(0); // YCOO
                            int rawX = group.GetSubfieldAt<int>(1); // XCOO
                            UpdateBounds((dcoy + rawY) / (double)cmfy,
                                         (dcox + rawX) / (double)cmfx);
                            coordPairsFound++;
                        }
                    }
                }
            }

            // ── 4. Print results ──────────────────────────────────────────────────────────
            if (coordPairsFound == 0)
            {
                throw new NoCoordinatesException("No coordinate pairs found in C2IL or C3IL fields.");
            }

            return (minLat, maxLat, minLon, maxLon);

            void UpdateBounds(double lat, double lon)
            {
                if (lat < minLat) minLat = lat;
                if (lat > maxLat) maxLat = lat;
                if (lon < minLon) minLon = lon;
                if (lon > maxLon) maxLon = lon;
            }
        }
    }
}
