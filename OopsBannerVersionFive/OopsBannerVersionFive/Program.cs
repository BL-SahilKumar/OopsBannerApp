using System;
using System.Collections.Generic;
using OopsBannerVersionFive;

public class Program
{
    public static void Main()
    {
        // Step 1: Build map
        Dictionary<char, BannerCharacter> patternMap = OopsBannerUtility.BuildPatternMap();

        // Step 2: Word to print
        string word = "OOPS";

        // Step 3: Render banner
        OopsBannerUtility.DisplayBanner(word, patternMap);
    }
}
