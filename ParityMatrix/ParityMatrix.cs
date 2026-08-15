using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParityMatrix
{
    public class ParityMatrix
    {
        #region Public-Members

        public byte[][] RowParity { get; private set; }
        public byte[][] ColumnParity { get; private set; }

        #endregion

        #region Private-Members

        private byte[] _Data;
        private int _MatrixSize;
        private byte[][][] _Matrix;
        private int _SegmentLength;

        #endregion

        #region Constructors-and-Factories

        public ParityMatrix(byte[] data, int matrixSize)
        {
            if (data == null || data.Length < 1) throw new ArgumentNullException(nameof(data));
            if (!IsPowerOfTwo(data.Length)) throw new ArgumentException("Data must be of a length that is a power of 2.");
            if (matrixSize < 2 || matrixSize > 4) throw new ArgumentException("Matrix size must be 2, 3, or 4.");
            if (data.Length < (matrixSize * matrixSize)) throw new ArgumentException("Insufficient data to fill the matrix.");

            _Data = data;
            _MatrixSize = matrixSize;
            _SegmentLength = _Data.Length / (_MatrixSize * _MatrixSize);

            BuildMatrix();
            CalculateRowParity();
            CalculateColumnParity();
        }

        #endregion

        #region Public-Methods

        public void DisplayMatrix()
        {
            Console.WriteLine("Segment length: " + _SegmentLength);

            Console.WriteLine("");
            Console.WriteLine("Matrix:");
            for (int i = 0; i < _MatrixSize; i++)
            {
                for (int j = 0; j < _MatrixSize; j++)
                {
                    Console.Write(" " + Common.BytesToHexString(_Matrix[i][j]));
                }

                Console.WriteLine("");
            }

            Console.WriteLine("");
            Console.WriteLine("Row parity:");
            for (int i = 0; i < _MatrixSize; i++)
            {
                Console.WriteLine(" " + i + ": " + Common.BytesToHexString(RowParity[i]));
            }

            Console.WriteLine("");
            Console.WriteLine("Column parity:");
            for (int i = 0; i < _MatrixSize; i++)
            {
                Console.WriteLine(" " + i + ": " + Common.BytesToHexString(ColumnParity[i]));
            }

            Console.WriteLine("");
        }

        #endregion

        #region Private-Methods

        private bool IsPowerOfTwo(int x)
        {
            return (x > 0) && ((x & (x - 1)) == 0);
        }

        private void BuildMatrix()
        {
            int currPointer = 0;
            _Matrix = new byte[_MatrixSize][][];

            for (int i = 0; i < _MatrixSize; i++)
            {
                _Matrix[i] = new byte[_MatrixSize][];

                for (int j = 0; j < _MatrixSize; j++)
                {
                    _Matrix[i][j] = new byte[_SegmentLength];
                     
                    Buffer.BlockCopy(
                        _Data,
                        currPointer,
                        _Matrix[i][j],
                        0,
                        _SegmentLength);

                    currPointer += _SegmentLength;
                }
            }
        }

        private byte[] ExclusiveOrBytes(byte[] arr1, byte[] arr2)
        {
            if (arr1.Length != arr2.Length) throw new ArgumentException("Input arrays must be of the same length.");

            byte[] result = new byte[arr1.Length];

            for (int i = 0; i < arr1.Length; ++i)
            {
                result[i] = (byte)(arr1[i] ^ arr2[i]);
            }

            return result;
        }

        private void CalculateRowParity()
        {
            RowParity = new byte[_MatrixSize][];
            for (int i = 0; i < _MatrixSize; i++)
            {
                RowParity[i] = new byte[_SegmentLength];
            }

            for (int i = 0; i < _MatrixSize; i++)
            {
                #region Iterate-Rows

                byte[] currParity = null;

                for (int j = 0; j < _MatrixSize; j++)
                {
                    #region Iterate-Columns

                    if (currParity == null)
                    {
                        currParity = new byte[_SegmentLength];
                        Buffer.BlockCopy(_Matrix[i][j], 0, currParity, 0, _SegmentLength);
                    }
                    else
                    {
                        currParity = ExclusiveOrBytes(currParity, _Matrix[i][j]);
                    }

                    #endregion
                }

                Buffer.BlockCopy(currParity, 0, RowParity[i], 0, _SegmentLength);

                #endregion
            }
        }

        private void CalculateColumnParity()
        {
            ColumnParity = new byte[_MatrixSize][];
            for (int i = 0; i < _MatrixSize; i++)
            {
                ColumnParity[i] = new byte[_SegmentLength];
            }

            for (int i = 0; i < _MatrixSize; i++)
            {
                #region Iterate-Columns

                byte[] currParity = null;

                for (int j = 0; j < _MatrixSize; j++)
                {
                    #region Iterate-Rows

                    if (currParity == null)
                    {
                        currParity = new byte[_SegmentLength];
                        Buffer.BlockCopy(_Matrix[j][i], 0, currParity, 0, _SegmentLength);
                    }
                    else
                    {
                        currParity = ExclusiveOrBytes(currParity, _Matrix[j][i]);
                    }

                    #endregion
                }

                Buffer.BlockCopy(currParity, 0, ColumnParity[i], 0, _SegmentLength);

                #endregion
            }
        }

        #endregion
    }
}
