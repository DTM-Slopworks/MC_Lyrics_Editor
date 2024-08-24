using System;
using System.Collections.Generic;
using System.Text;

namespace DTM.Utilities.Playlist
{
    class MCFileA : IComparable
    {
        private string _artist;
        private string _name;
        private string _filename;

        public string Artist
        {
            get{ return _artist; }
            set{ _artist = value; }
        }
        
        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public string Filename
        {
            get { return _filename; }
            set { _filename = value; }
        }

        public MCFileA()
        {
            _artist = "";
            _name = "";
            _filename = "";
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            // Can't compare apples to oranges.
            if (!(obj is MCFileA))
            {
                throw new ArgumentException();
            }

            // The cast is safe now.
            MCFileA pObj = (MCFileA)obj;

            // Sort by Playlist Name, Index
            if (this._artist == pObj._artist)
            {
                return (this._name.CompareTo(pObj._name));
            }
            else
            {
                return (this._artist.CompareTo(pObj._artist));
            }
        }

    }
}
