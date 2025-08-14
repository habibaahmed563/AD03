using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AD03
{
    internal class SortingAlgorithms
    {
        public static void BubbleSortAscending(int[] Arr)
        {
            if (Arr?.Length > 0)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    for (int j = 0; j < Arr.Length - 1; j++)
                    {
                        if ((Arr[j] > Arr[j + 1])) //swap
                            Swap(ref Arr[j], ref Arr[j + 1]);



                    }

                }

            }
        }

        public static void BubbleSortDscending(int[] Arr)
        {
            if (Arr?.Length > 0)
            {
                for (int i = 0; i < Arr.Length; i++)
                {
                    for (int j = 0; j < Arr.Length - 1; j++)
                    {
                        if ((Arr[j] < Arr[j + 1])) //swap
                            Swap(ref Arr[j], ref Arr[j + 1]);



                    }

                }

            }
        }


        private static void Swap(ref int x, ref int y)
        {
            int temp = x;
            x = y;
            y = temp;

        }

    }
}
