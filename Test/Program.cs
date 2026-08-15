using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks; 

namespace ParityMatrix
{
    public class Program
    {
        static void Main(string[] args)
        {
            // 2x2x1 matrix
            // byte[] data = new byte[] { 0x00, 0xff, 0x00, 0xaa };

            // 4x4x1 matrix
            byte[] data = new byte[] { 0x00, 0x01, 0x02, 0xff, 0x10, 0x11, 0xef, 0x13, 0x20, 0xfd, 0x22, 0x23, 0xcf, 0x31, 0x32, 0x33 };
             
            ParityMatrix pm = new ParityMatrix(data, 4);
            pm.DisplayMatrix();

            Console.WriteLine("ENTER to exit");
            Console.ReadLine();
        }
    }
}
