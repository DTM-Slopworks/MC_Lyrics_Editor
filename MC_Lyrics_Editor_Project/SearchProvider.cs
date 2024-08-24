using System;
using System.Collections.Generic;
using System.Text;

namespace DTM.Utilities.SearchProvider
{
    public class SearchProvider: IComparable
    {
        private string _name;
        private string _searchURL;
		private bool _leaveSpaces;
		private bool _customSpaces;
		private bool _stripSpaces;
		private string _wordSep;
		private string _fieldSep;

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

		public bool LeaveSpaces
		{
			get { return _leaveSpaces; }
			set { _leaveSpaces = value; }
		}

		public bool CustomSpaces
		{
			get { return _customSpaces; }
			set { _customSpaces = value; }
		}

        public bool StripSpaces
        {
            get { return _stripSpaces; }
            set { _stripSpaces = value; }
        }

		public string WordSep
		{
			get { return _wordSep; }
			set { _wordSep = value; }
		}

		public string FieldSep
		{
			get { return _fieldSep; }
			set { _fieldSep = value; }
		}

        public SearchProvider()
        {
            _name = "";
            _searchURL = "";
			_leaveSpaces = true;
			_customSpaces = false;
            _stripSpaces = false;
        }

        public SearchProvider(string name, string searchURL)
        {
            _name = name;
            _searchURL = searchURL;
			_leaveSpaces = true;
			_customSpaces = false;
            _stripSpaces = false;
        }

        public SearchProvider(string name, string searchURL, bool stripSpaces)
        {
            _name = name;
            _searchURL = searchURL;
            _stripSpaces = stripSpaces;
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
