using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AD03
{
    internal class StringFunctions
    {
        public static int GetCountOfUpperCaseChars(string word)
        {
            int count = 0;
            if (!string.IsNullOrEmpty(word))
            {
                for (int i = 0; i < word.Length; i++)
                {
                    if (char.IsUpper(word[i]))
                    {
                        count++;
                    }

                }

            }

            return count;
        }

    }
}
