using System;
using Touchstone.Core;
using static ParityMatrix.Test.Shared.TestSuites;

namespace ParityMatrix.Test.Shared
{
    /// <summary>Tests for the core <see cref="ParityMatrix"/> type.</summary>
    internal static class ParityMatrixSuite
    {
        private const string Id = "ParityMatrix";

        internal static TestSuiteDescriptor Build()
        {
            return new TestSuiteDescriptor(
                suiteId: Id,
                displayName: "ParityMatrix core",
                cases: new[]
                {
                    // ---- Negative: constructor argument validation ----------------------
                    Case(Id, "NullData", "ctor throws on null data", () =>
                        Assert.Throws<ArgumentNullException>(() => new ParityMatrix(null, 2))),

                    Case(Id, "EmptyData", "ctor throws on empty data", () =>
                        Assert.Throws<ArgumentNullException>(() => new ParityMatrix(new byte[0], 2))),

                    Case(Id, "NonPowerOfTwoLength", "ctor throws when length is not a power of two", () =>
                        Assert.Throws<ArgumentException>(() => new ParityMatrix(new byte[] { 1, 2, 3 }, 2))),

                    Case(Id, "MatrixSizeTooSmall", "ctor throws when matrix size < 2", () =>
                        Assert.Throws<ArgumentException>(() => new ParityMatrix(new byte[4], 1))),

                    Case(Id, "MatrixSizeTooLarge", "ctor throws when matrix size > 4", () =>
                        Assert.Throws<ArgumentException>(() => new ParityMatrix(new byte[4], 5))),

                    Case(Id, "InsufficientData4x4", "ctor throws when data cannot fill a 4x4 matrix", () =>
                        Assert.Throws<ArgumentException>(() => new ParityMatrix(new byte[4], 4))),

                    Case(Id, "InsufficientData3x3", "ctor throws when data cannot fill a 3x3 matrix", () =>
                        Assert.Throws<ArgumentException>(() => new ParityMatrix(new byte[8], 3))),

                    // ---- Positive: 2x2, segment length 1 --------------------------------
                    Case(Id, "TwoByTwo", "2x2 matrix computes row and column parity", () =>
                    {
                        // Matrix: [00][ff]
                        //         [00][aa]
                        ParityMatrix pm = new ParityMatrix(new byte[] { 0x00, 0xff, 0x00, 0xaa }, 2);

                        Assert.Equal(2, pm.RowParity.Length);
                        Assert.Equal(2, pm.ColumnParity.Length);

                        Assert.BytesEqual(new byte[] { 0xff }, pm.RowParity[0]);   // 00 ^ ff
                        Assert.BytesEqual(new byte[] { 0xaa }, pm.RowParity[1]);   // 00 ^ aa
                        Assert.BytesEqual(new byte[] { 0x00 }, pm.ColumnParity[0]); // 00 ^ 00
                        Assert.BytesEqual(new byte[] { 0x55 }, pm.ColumnParity[1]); // ff ^ aa
                    }),

                    // ---- Positive: 2x2, segment length 2 --------------------------------
                    Case(Id, "TwoByTwoSegmentLenTwo", "2x2 matrix with multi-byte segments", () =>
                    {
                        // 8 bytes -> segment length 2. Cells (row-major):
                        // [01,02][03,04]
                        // [05,06][07,08]
                        ParityMatrix pm = new ParityMatrix(
                            new byte[] { 0x01, 0x02, 0x03, 0x04, 0x05, 0x06, 0x07, 0x08 }, 2);

                        Assert.BytesEqual(new byte[] { 0x02, 0x06 }, pm.RowParity[0]);    // 01^03, 02^04
                        Assert.BytesEqual(new byte[] { 0x02, 0x0e }, pm.RowParity[1]);    // 05^07, 06^08
                        Assert.BytesEqual(new byte[] { 0x04, 0x04 }, pm.ColumnParity[0]); // 01^05, 02^06
                        Assert.BytesEqual(new byte[] { 0x04, 0x0c }, pm.ColumnParity[1]); // 03^07, 04^08
                    }),

                    // ---- Positive: 3x3 (integer division => segment length 1) -----------
                    Case(Id, "ThreeByThree", "3x3 matrix computes parity from first nine bytes", () =>
                    {
                        // 16 bytes, size 3 -> segment length 16/9 = 1; first 9 bytes used.
                        // [00][01][02]
                        // [03][04][05]
                        // [06][07][08]
                        ParityMatrix pm = new ParityMatrix(
                            new byte[] { 0, 1, 2, 3, 4, 5, 6, 7, 8, 9, 10, 11, 12, 13, 14, 15 }, 3);

                        Assert.Equal(3, pm.RowParity.Length);
                        Assert.Equal(3, pm.ColumnParity.Length);

                        Assert.BytesEqual(new byte[] { 0x03 }, pm.RowParity[0]);    // 00^01^02
                        Assert.BytesEqual(new byte[] { 0x02 }, pm.RowParity[1]);    // 03^04^05
                        Assert.BytesEqual(new byte[] { 0x09 }, pm.RowParity[2]);    // 06^07^08
                        Assert.BytesEqual(new byte[] { 0x05 }, pm.ColumnParity[0]); // 00^03^06
                        Assert.BytesEqual(new byte[] { 0x02 }, pm.ColumnParity[1]); // 01^04^07
                        Assert.BytesEqual(new byte[] { 0x0f }, pm.ColumnParity[2]); // 02^05^08
                    }),

                    // ---- Positive: 4x4 (the sample from the interactive console app) ----
                    Case(Id, "FourByFour", "4x4 matrix computes row and column parity", () =>
                    {
                        ParityMatrix pm = new ParityMatrix(new byte[]
                        {
                            0x00, 0x01, 0x02, 0xff,
                            0x10, 0x11, 0xef, 0x13,
                            0x20, 0xfd, 0x22, 0x23,
                            0xcf, 0x31, 0x32, 0x33
                        }, 4);

                        Assert.BytesEqual(new byte[] { 0xfc }, pm.RowParity[0]);
                        Assert.BytesEqual(new byte[] { 0xfd }, pm.RowParity[1]);
                        Assert.BytesEqual(new byte[] { 0xdc }, pm.RowParity[2]);
                        Assert.BytesEqual(new byte[] { 0xff }, pm.RowParity[3]);

                        Assert.BytesEqual(new byte[] { 0xff }, pm.ColumnParity[0]);
                        Assert.BytesEqual(new byte[] { 0xdc }, pm.ColumnParity[1]);
                        Assert.BytesEqual(new byte[] { 0xfd }, pm.ColumnParity[2]);
                        Assert.BytesEqual(new byte[] { 0xfc }, pm.ColumnParity[3]);
                    }),

                    // ---- Property invariant: XOR of a row's parity with its cells is 0 --
                    Case(Id, "RowParityIsXorOfRow", "row parity XORed with the row's cells yields zero", () =>
                    {
                        byte[] data = new byte[] { 0x11, 0x22, 0x33, 0x44 };
                        ParityMatrix pm = new ParityMatrix(data, 2);
                        // Row 0 cells are data[0], data[1]; parity should equal their XOR.
                        Assert.BytesEqual(new byte[] { (byte)(0x11 ^ 0x22) }, pm.RowParity[0]);
                        Assert.BytesEqual(new byte[] { (byte)(0x33 ^ 0x44) }, pm.RowParity[1]);
                    }),

                    // ---- Property invariant: XOR of a column's parity with its cells is 0 --
                    Case(Id, "ColumnParityIsXorOfColumn", "column parity XORed with the column's cells yields zero", () =>
                    {
                        // Row-major cells: [11][22] / [33][44].
                        byte[] data = new byte[] { 0x11, 0x22, 0x33, 0x44 };
                        ParityMatrix pm = new ParityMatrix(data, 2);
                        // Column 0 cells are data[0], data[2]; column 1 cells are data[1], data[3].
                        Assert.BytesEqual(new byte[] { (byte)(0x11 ^ 0x33) }, pm.ColumnParity[0]);
                        Assert.BytesEqual(new byte[] { (byte)(0x22 ^ 0x44) }, pm.ColumnParity[1]);
                    }),

                    // ---- Positive: 4x4 with multi-byte segments (32 bytes -> segment len 2) --
                    Case(Id, "FourByFourSegmentLenTwo", "4x4 matrix with multi-byte segments computes parity per byte lane", () =>
                    {
                        // 32 bytes, size 4 -> segment length 2. Cell (r,c) occupies bytes at
                        // offset (r*4 + c)*2. Row 0 cells: [00,01][02,03][04,05][06,07].
                        byte[] data = new byte[32];
                        for (int i = 0; i < data.Length; i++) data[i] = (byte)i;

                        ParityMatrix pm = new ParityMatrix(data, 4);

                        Assert.Equal(4, pm.RowParity.Length);
                        Assert.Equal(4, pm.ColumnParity.Length);
                        Assert.Equal(2, pm.RowParity[0].Length);

                        // Row 0 parity = XOR of the four cells' two-byte segments, lane by lane.
                        byte lane0 = (byte)(0x00 ^ 0x02 ^ 0x04 ^ 0x06);
                        byte lane1 = (byte)(0x01 ^ 0x03 ^ 0x05 ^ 0x07);
                        Assert.BytesEqual(new byte[] { lane0, lane1 }, pm.RowParity[0]);

                        // Column 0 parity = XOR of cells (0,0),(1,0),(2,0),(3,0), whose two-byte
                        // segments start at byte offsets 0, 8, 16 and 24 respectively.
                        byte col0Lane0 = (byte)(0x00 ^ 0x08 ^ 0x10 ^ 0x18);
                        byte col0Lane1 = (byte)(0x01 ^ 0x09 ^ 0x11 ^ 0x19);
                        Assert.BytesEqual(new byte[] { col0Lane0, col0Lane1 }, pm.ColumnParity[0]);
                    }),

                    // ---- DisplayMatrix should not throw (output suppressed) --------------
                    Case(Id, "DisplayMatrixDoesNotThrow", "DisplayMatrix writes without throwing", () =>
                        SuppressConsole(() =>
                        {
                            ParityMatrix pm = new ParityMatrix(new byte[] { 0x00, 0xff, 0x00, 0xaa }, 2);
                            pm.DisplayMatrix();
                        }))
                });
        }
    }
}
