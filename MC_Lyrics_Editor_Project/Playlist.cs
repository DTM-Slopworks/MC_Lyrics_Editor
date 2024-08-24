using System;
using System.Collections.Generic;
using System.Text;

namespace DTM.Utilities.Playlist
{
    class Playlist: IComparable
    {
        private string _name;
        private int _index;

        public string Name
        {
            get { return _name; }
            set { _name = value; }
        }

        public int Index
        {
            get { return _index; }
            set { _index = value; }
        }

        public Playlist()
        {
            _name = "";
            _index = -1;
        }

         public int CompareTo(object obj)
         {
             if ( obj == null) return 1;
             // Can't compare apples to oranges.
             if ( !(obj is Playlist) )
             {
                 throw new ArgumentException();
             }
                    
             // The cast is safe now.
             Playlist pObj = (Playlist) obj;

             // Sort by Playlist Name, Index
             if (this._name == pObj._name)
             {
                 return (this._index.CompareTo (pObj._index));
             }
             else
             {
                 return (this._name.CompareTo (pObj._name));
             }
         }

    }
}
