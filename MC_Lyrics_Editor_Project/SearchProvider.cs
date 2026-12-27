using System;
using System.Collections.Generic;
using System.Text;

namespace DTM.Utilities.SearchProvider
{
    public class SearchProvider: IComparable
    {
        private string _name;
        private string _searchURL;
		private bool _stripSpaces;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string SearchURL
        {
            get { return _searchURL; }
            set { _searchURL = value; }
        }

        public bool StripSpaces
        {
            get { return _stripSpaces; }
            set { _stripSpaces = value; }
        }

        public SearchProvider()
        {
            _name = "";
            _searchURL = "";
            _stripSpaces = false;
        }

        public SearchProvider(string name, string searchURL)
        {
            _name = name;
            _searchURL = searchURL;
            _stripSpaces = false;
        }

        public SearchProvider(string name, string searchURL, bool stripSpaces)
        {
            _name = name;
            _searchURL = searchURL;
            _stripSpaces = stripSpaces;
        }

        /// <summary>
        /// Adds https:// to an address that was typed without http:// or https://
        /// </summary>
        public static string AddUrlPrefix(string url)
        {
            url = url.Trim();

            if (url.StartsWith("http://", StringComparison.OrdinalIgnoreCase) ||
                url.StartsWith("https://", StringComparison.OrdinalIgnoreCase))
                return url;

            return "https://" + url;
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            // Can't compare apples to oranges.
            if (!(obj is SearchProvider))
            {
                throw new ArgumentException();
            }

            // The cast is safe now.
            SearchProvider pObj = (SearchProvider)obj;

            // Sort by SearchProvider Name, URL
            if (this._name == pObj._name)
            {
                return (this._searchURL.CompareTo(pObj._searchURL));
            }
            else
            {
                return (this._name.CompareTo(pObj._name));
            }
        }
    }
}
