using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Diagnostics;
using System.Runtime.InteropServices;

namespace ConsoleApp1
{
    class Program
    {


        [DllImport("msvcrt.dll", CallingConvention = CallingConvention.Cdecl)]
        public static extern int printf(string format, __arglist);

        static string GenerateFlag()
        {
            int[] asciiValues = { 55, 57, 102, 51, 53, 57, 57, 54, 56, 51, 50, 102, 98, 99, 56, 102, 102, 56, 102, 101, 99, 50, 56, 56, 49, 56, 48, 99, 57, 97, 49, 97 }; // ASCII values for "79f35996832fbc8ff8fec288180c9a1a"

            char[] flagParts = new char[32];

            for (int i = 0; i < asciiValues.Length; i++)
            {
                flagParts[i] = (char)asciiValues[i];
            }

            string flag = "OS{" + new string(flagParts) + "}";
            return flag;
        }

        static void Main(string[] args)
        {
            string flag = GenerateFlag();
            printf("Your flag is: %s\n", __arglist(flag));

        }
    }
}