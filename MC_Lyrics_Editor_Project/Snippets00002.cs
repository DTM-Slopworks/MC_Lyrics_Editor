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
// THIS SOFTWARE MAY BE USED FREELY FOR ANY PURPOSE PROVIDED THIS 
// EXACT NOTICE (EVERYTHING BETWEEN AND INCLUDING THE DASHED 
// LINES) ACCOMPANIES THE CODE OR ANY PART OF IT AND THAT THE 
// FOLLOWING CONDITIONS ARE ACCEPTED.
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

    /// <summary>
    /// Useful C# snippets from CambiaResearch.com
    /// </summary>
    public class Snippets00002
    {
        #region -- Data Members --
        static char[] hexDigits = {
         '0', '1', '2', '3', '4', '5', '6', '7',
         '8', '9', 'A', 'B', 'C', 'D', 'E', 'F'};
        #endregion

        public Snippets00002()
        {
        }

        /// <summary>
        /// Convert a .NET Color to a hex string.
        /// </summary>
        /// <returns>ex: "FFFFFF", "AB12E9"</returns>
        public static string ColorToHexString(Color color)
        {
            byte[] bytes = new byte[3];
            bytes[0] = color.R;
            bytes[1] = color.G;
            bytes[2] = color.B;
            char[] chars = new char[bytes.Length * 2];
            for (int i = 0; i < bytes.Length; i++)
            {
                int b = bytes[i];
                chars[i * 2] = hexDigits[b >> 4];
                chars[i * 2 + 1] = hexDigits[b & 0xF];
            }
            return new string(chars);
        }


    }
}