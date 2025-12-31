using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsBannerVersionFive
{
    internal class OopsBannerUtility
    {
        // Build dictionary for character patterns
        public static Dictionary<char, BannerCharacter> BuildPatternMap()
        {
            var map = new Dictionary<char, BannerCharacter>();

            // Pattern O
            map['O'] = new BannerCharacter(new string[]
            {
            " *** ",
            "*   *",
            "*   *",
            "*   *",
            " *** "
            });

            // Pattern P
            map['P'] = new BannerCharacter(new string[]
            {
            "**** ",
            "*   *",
            "**** ",
            "*    ",
            "*    "
            });

            // Pattern S
            map['S'] = new BannerCharacter(new string[]
            {
            " ****",
            "*    ",
            " *** ",
            "    *",
            "**** "
            });

            return map;
        }


        // Display banner for any word
        public static void DisplayBanner(string word, Dictionary<char, BannerCharacter> map)
        {
            word = word.ToUpper();

            // All patterns have 5 rows
            for (int row = 0; row < 5; row++)
            {
                StringBuilder sb = new StringBuilder();

                foreach (char ch in word)
                {
                    if (map.ContainsKey(ch))
                    {
                        sb.Append(map[ch].Rows[row] + "  "); // spacing between letters
                    }
                }

                Console.WriteLine(sb.ToString());
            }
        }
    }
}

