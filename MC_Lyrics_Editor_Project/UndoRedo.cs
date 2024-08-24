using System;
using System.Collections.Generic;
using System.Text;

namespace DTM.Utilities.Undo
{
    class UndoRedo
    {
        private string _content;
        private string _command;

        public string Content
        {
            get { return _content; }
            set { _content = value; }
        }

        public string Command
        {
            get { return _command; }
            set { _command = value; }
        }

        public UndoRedo()
        {
            _content = "";
            _command = "";
        }

        public UndoRedo(string content)
        {
            _content = content;
            _command = "";
        }

        public UndoRedo(string content, string command)
        {
            _content = content;
            _command = command;
        }

    }
}
