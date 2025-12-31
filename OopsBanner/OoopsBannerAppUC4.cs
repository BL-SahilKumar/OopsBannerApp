using System;
using System.Collections.Generic;


/** OOPSBannerApp UC3:-OOPS Banner Display Apllication
* UC3:Encapsulate banner data in a dedicated class to separate data from rendering logic.  
* Program defines a `BannerCharacter` (or similar) class holding the rows for each letter; main constructs the class instances for O, P, S; rendering function consumes the class data to print the banner; output matches UC2; program exits. 
* Improve modularity by extracting banner-building and printing into reusable functions.
* Demonstrates use of strings,functions,modularity,encapsulation and DRY principle.
* @author Sahil Kumar
* @version 4.0
*/
public class OopsBannerAppUC4
{
    // ================================
    // Part 1 – Inner Classes (Letters)
    // ================================
    public class Letters
    {
        public class O
        {
            public static List<string> Get()
            {
                return new List<string>()
                {
                    "  *****  ",
                    " *     * ",
                    " *     * ",
                    " *     * ",
                    " *     * ",
                    " *     * ",
                    "  *****  "
                };
            }
        }

        public class P
        {
            public static List<string> Get()
            {
                return new List<string>()
                {
                    " ******  ",
                    " *     * ",
                    " *     * ",
                    " ******  ",
                    " *       ",
                    " *       ",
                    " *       "
                };
            }
        }

        public class S
        {
            public static List<string> Get()
            {
                return new List<string>()
                {
                    "  *****  ",
                    " *     * ",
                    " *       ",
                    "  *****  ",
                    "       * ",
                    " *     * ",
                    "  *****  "
                };
            }
        }
    }

    // ================================================
    // Part 2 – Outer Class Utility Static Methods
    // ================================================
    public static class Utility
    {
        // Merges letters row-by-row using foreach
        public static void PrintBanner(List<string> O1, List<string> O2, List<string> P, List<string> S)
        {
            Console.WriteLine("\n=== OOPS Banner ===\n");

            // Loop 7 rows
            for (int i = 0; i < 7; i++)
            {
                string line = "";

                foreach (string part in new List<string> { O1[i], O2[i], P[i], S[i] })
                {
                    line += part + "   "; // spacing between letters
                }

                Console.WriteLine(line);
            }
        }
    }

    // ==========================
    // Part 3 – Main Method
    // ==========================
    public static void Main()
    {
        // Get each letter pattern
        List<string> O1 = Letters.O.Get();
        List<string> O2 = Letters.O.Get();
        List<string> P = Letters.P.Get();
        List<string> S = Letters.S.Get();

        // Print using foreach logic
        Utility.PrintBanner(O1, O2, P, S);
    }
}
