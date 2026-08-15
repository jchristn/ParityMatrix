using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ParityMatrix
{
    public class FileProcessor
    {
        #region Public-Members

        #endregion

        #region Private-Members

        private byte[] _Data;

        #endregion

        #region Constructors-and-Factories

        public FileProcessor(string filename)
        {
            if (String.IsNullOrEmpty(filename)) throw new ArgumentNullException(nameof(filename));

            _Data = Common.ReadBinaryFile(filename);
            if (_Data == null || _Data.Length < 1) throw new ArgumentException("Unable to read data from file or file is empty.");
        }

        public FileProcessor(byte[] data)
        {
            if (data == null) throw new ArgumentNullException(nameof(data));
            if (data.Length < 1) throw new ArgumentException("Data must not be null or empty.");

            _Data = data; 
        }

        #endregion

        #region Public-Methods

        #endregion

        #region Private-Methods

        #endregion
    }
}
