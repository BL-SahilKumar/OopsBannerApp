using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsBanner
{
    /** OOPSBannerApp UC3:-OOPS Banner Display Apllication
    * UC3:  Refactor Banner Logic into Functions
    * Improve modularity by extracting banner-building and printing into reusable functions.
    * Demonstrates use of strings,functions,modularity,encapsulation and DRY principle.
    * @author Sahil Kumar
    * @version 3.0
    */
    internal class OopsBannerAppUC3
    {
        static void Main(string[] args)
        {
            List<string> banner = BuildOopsBanner();
            PrintOopsBanner(banner);
        }
        // ---------------- PATTERN METHODS ----------------
        static string[] GetOPattern()
        {
            return new string[] {
                " ******  ",
                " **  **  ",
                " **  **  ",
                " **  **  ",
                " **  **  ",
                " **  **  ",
                " ******  "
            };
        }

        static string[] GetPPattern()
        {
            return new String[] {
                " ******  ",
                " **  **  ",
                " **  **  ",
                " ******  ",
                " **      ",
                " **      ",
                " **      "
            };
        }

        static string[] GetSPattern()
        {
            return new string[]
            {
                " ******  ",
                " **      ",
                " **      ",
                " ******  ",
                "      ** ",
                "      ** ",
                " ******  "
            };
        }

        // --------------------- BANNER BUILDER ---------------------
        static List<string> BuildOopsBanner()
        {
            string[] O = GetOPattern();
            string[] P = GetPPattern();
            string[] S = GetSPattern();

            List<string> oopsLines = new List<string>();

            for (int i = 0; i < O.Length; i++)
            {
                string rows = O[i] + " " + O[i] + " " + P[i] + " " + S[i];
                oopsLines.Add(rows);
            }

            return oopsLines;
        }

        // --------------------- PRINT FUNCTION ---------------------

        static void PrintOopsBanner(List<string> oopsBanner)
        {
            Console.WriteLine("Banner: OOPS\n");

            foreach (string lines in oopsBanner)
            {
                Console.WriteLine(lines);
            }
        }

    }
}
