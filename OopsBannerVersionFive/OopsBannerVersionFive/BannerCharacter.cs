using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace OopsBannerVersionFive
{
    internal class BannerCharacter
    {
        public string[] Rows { get; }

        public BannerCharacter(string[] rows)
        {
            Rows = rows;
        }
    }
}
