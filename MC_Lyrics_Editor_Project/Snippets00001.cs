#region -- Copyright 2005, Cambia Research.  Steve Lautenschlager, Ph.D.
// -----------------------------------------------------------
// What:    Snippets Class
// Author:  Steve Lautenschlager, Ph.D.
// Web:     http://www.CambiaResearch.com 
// Email:   steve@cambiaresearch.com
// Date:    09 jul 2005
// Version: 1.0
//
// Copyright © 2005 Cambia Research.  All Rights Reserved.
//
// This software may be used freely for any purpose provided this 
// exact notice (everything between and including the dashed 
// lines) accompanies the code or any part of it and that the 
// following conditions are accepted.
//
// This software is provided by the copyright holders and contributors
// "AS IS" and any express or implied warranties, including, but not
// limited to, the implied warranties of merchantability and fitness
// for a particular purpose are disclaimed. In no event shall
// the copyright owner or contributors be liable for any direct,
// indirect, incidental, special, examplary, or consequential damages
// (including, but not limited to, procurement of substitute goods or
// services; loss of use, data, or profits; or business interruption)
// however caused and on any theory of liability, whether in contract,
// strict liability, or tort (including negligence or otherwise)
// arising in any way out of the use of this software, even if advised
// of the possibility of such damage.
// -----------------------------------------------------------
#endregion

namespace Cambia.CoreLib
{
    using System;
    using System.Drawing;
    using System.Text.RegularExpressions;

    /// <summary>
    /// Useful C# snippets from CambiaResearch.com
    /// </summary>
    public class Snippets00001
    {

        public Snippets00001()
        {
        }

        /// <summary>
        /// Convert a hex string to a .NET Color object.
        /// </summary>
        /// <param name="hexColor">a hex string: "FFFFFF", "#000000"</param>
        public static Color HexStringToColor(string hexColor)
        {
            string hc = ExtractHexDigits(hexColor);
            if (hc.Length != 6)
            {
                // you can choose whether to throw an exception
                //throw new ArgumentException("hexColor is not exactly 6 digits.");
                return Color.Empty;
            }
            string r = hc.Substring(0, 2);
            string g = hc.Substring(2, 2);
            string b = hc.Substring(4, 2);
            Color color = Color.Empty;
            try
            {
                int ri
                   = Int32.Parse(r, System.Globalization.NumberStyles.HexNumber);
                int gi
                   = Int32.Parse(g, System.Globalization.NumberStyles.HexNumber);
                int bi
                   = Int32.Parse(b, System.Globalization.NumberStyles.HexNumber);
                color = Color.FromArgb(ri, gi, bi);
            }
            catch
            {
                // you can choose whether to throw an exception
                //throw new ArgumentException("Conversion failed.");
                return Color.Empty;
            }
            return color;
        }
        /// <summary>
        /// Extract only the hex digits from a string.
        /// </summary>
        public static string ExtractHexDigits(string input)
        {
            // remove any characters that are not digits (like #)
            Regex isHexDigit
               = new Regex("[abcdefABCDEF\\d]+", RegexOptions.Compiled);
            string newnum = "";
            foreach (char c in input)
            {
                if (isHexDigit.IsMatch(c.ToString()))
                    newnum += c.ToString();
            }
            return newnum;
        }

    }
}
