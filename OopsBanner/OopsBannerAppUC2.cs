using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

/** OOPSBannerApp UC2:-OOPS Banner Display Apllication
 * UC2: Render OOPS as Banner (spaces and *)
 * Show "OOPS" in a large banner of height 7 lines and width of 9 characters made from spaces and * characters.
 * Demonstrates use of string arrays, loops, and console printing.
 * @author Sahil Kumar
 * @version 2.0
 */
namespace OopsBanner
{
    internal class OopsBannerAppUC2
    {
        // Each letter is a 7-line (height) × 9-character (width) pattern.
        static void Main(string[] args)
        {
            String[] O = new string[] {
                " ******  ",
                " **  **  ",
                " **  **  ",
                " **  **  ",
                " **  **  ",
                " **  **  ",
                " ******  "
            };

            String[] P = new String[] {
                " ******  ",
                " **  **  ",
                " **  **  ",
                " ******  ",
                " **      ",
                " **      ",
                " **      "
            };

            string[] S = new string[]
            {
                " ******  ",
                " **      ",
                " **      ",
                " ******  ",
                "      ** ",
                "      ** ",
                " ******  "
            };

            Console.WriteLine("OOPS:Banner");

            // Combine all letters row-by-row using foreach
            IEnumerator<string> o1 = ((IEnumerable<string>)O).GetEnumerator();
            IEnumerator<string> o2 = ((IEnumerable<string>)O).GetEnumerator();
            IEnumerator<string> p = ((IEnumerable<string>)P).GetEnumerator();
            IEnumerator<string> s = ((IEnumerable<string>)S).GetEnumerator();

            // Move through each row in parallel
            while (o1.MoveNext() && o2.MoveNext() && p.MoveNext() && s.MoveNext())
            {
                Console.WriteLine($"{o1.Current} {o2.Current} {p.Current} {s.Current}");
            }

        }
    }
}
