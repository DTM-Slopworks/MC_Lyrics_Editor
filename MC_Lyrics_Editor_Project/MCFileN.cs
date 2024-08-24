using System;
using System.Collections.Generic;
using System.Text;

namespace DTM.Utilities.Playlist
{
    class MCFileN : IComparable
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

        public MCFileN()
        {
            _artist = "";
            _name = "";
            _filename = "";
        }

        public int CompareTo(object obj)
        {
            if (obj == null) return 1;
            // Can't compare apples to oranges.
            if (!(obj is MCFileN))
            {
                throw new ArgumentException();
            }

            // The cast is safe now.
            MCFileN pObj = (MCFileN)obj;

            // Sort by Playlist Name, Index
            if (this._name == pObj._name)
            {
                return (this._artist.CompareTo(pObj._artist));
            }
            else
            {
                return (this._name.CompareTo(pObj._name));
            }
        }

    }
}