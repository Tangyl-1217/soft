using System;
using System.Collections.Generic;
using System.Text;

namespace BWNSMPTDecodeView
{
    public class BWMPTDecodeView
    {
        
    }

    public class BWMPTDecode
    {
        /* Fast M in N table
         * # of bits    Pulses (M)  Slots (N)   Resolution  Combinations    Excess
         *  1           1            4           1.00             2              0
         *  2           1            6           2.00             4              0
         *  3           2            9           3.32            10              2
         *  4           2           11           4.39            21              5
         *  5           2           13           5.17            36              4
         *  6           3           15           6.39            84             20
         *  7           3           17           7.37           165             37
         *  8           3           19           8.16           286             30
         *  9           4           21           9.48           715            203
         * 10           4           23          10.41          1365            341
         * 11           4           25          11.22          2380            322
         * 12           5           26          12.09          4368            272
         * 13           5           28          13.06          8658            376
         * 14           6           30          14.18         18564           2180
         * 15           6           32          15.24         38760           5922
         * 16           6           34          16.19         74613           9077
        */

        private const int L = 3;

        /// <summary>
        /// convert a unsigned integer to a bool array using combinatorial encoding.
        /// </summary>
        /// <param name="value">represents a binary number using numOfBits bits start from right (LST)</param>
        /// <returns></returns>
        public static bool[] Encode(uint value, ushort numOfBits)
        {
            bool[] boolArray = new bool[16];

            uint maxCombNum = C(L, M(numOfBits), N(numOfBits));

            return boolArray;
        }

        public static uint Decode(bool[] mudPulses)
        {
            return 0;
        }

        /// <summary>
        /// get number of slots (N) required for a given numOfBits
        /// </summary>
        /// <param name="numOfBits">numOfBits >= 1 && numOfBits <= 16</param>
        /// <returns>0 if param is out of range</returns>
        private static ushort N(ushort numOfBits)
        {
            if (numOfBits <= 0 || numOfBits > 16) return 0;

            switch (numOfBits)
            {
                case 1: return 4;
                case 2: return 6;
                case 3: return 9;
                case 4: return 11;
                case 5: return 13;
                case 6: return 15;
                case 7: return 17;
                case 8: return 19;
                case 9: return 21;
                case 10: return 23;
                case 11: return 25;
                case 12: return 26;
                case 13: return 28;
                case 14: return 30;
                case 15: return 32;
                case 16: return 34;
                default: return 0;
            }
        }

        /// <summary>
        /// get number of pulses (M) for a given numOfBits
        /// </summary>
        /// <param name="numOfBits">numOfBits >= 1 && numOfBits <= 16</param>
        /// <returns>0 if param is out of range</returns>
        private static ushort M(ushort numOfBits)
        {
            if (numOfBits <= 0 || numOfBits > 16) return 0;

            switch (numOfBits)
            {
                case 1: return 1;
                case 2: return 1;
                case 3: return 2;
                case 4: return 2;
                case 5: return 2;
                case 6: return 3;
                case 7: return 3;
                case 8: return 3;
                case 9: return 4;
                case 10: return 4;
                case 11: return 4;
                case 12: return 5;
                case 13: return 5;
                case 14: return 6;
                case 15: return 6;
                case 16: return 6;
                default: return 0;
            }
        }

        /// <summary>
        /// C(L, M, N) = (N-M*L + M)! / (M! * (N-M*L)!)
        /// </summary>
        /// <param name="l">L >= 1</param>
        /// <param name="m">M >= 1</param>
        /// <param name="n">N > M*L</param>
        /// <returns></returns>
        public static uint C(uint l, uint m, uint n)
        {
            if (l < 1 || m < 1 || m * l >= n) return 1;

            return (n - m * l + m) * C(l, m, n - 1) / (n - m * l);
        }
    }
}
