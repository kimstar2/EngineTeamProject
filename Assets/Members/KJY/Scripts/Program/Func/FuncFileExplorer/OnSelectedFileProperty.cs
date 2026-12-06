using System;
using System.Collections.Generic;
using System.Text;
using _TevLib.CoreLib.EventSystem;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncFileExplorer
{
    public class OnSelectedFileProperty : GameEvent
    {
        public readonly ProgramEntry SendingEntry;
        public readonly ProgramEntry[] Entries;
        public string Path { get; private set; }

        public OnSelectedFileProperty(ProgramEntry sendingEntry,ProgramEntry[] array, List<FileEntry> path)
        {
            SendingEntry = sendingEntry;
            Entries = array;
            MakePath(path);
        }
        
        public OnSelectedFileProperty(ProgramEntry entryData, List<FileEntry> path)
        {
            SendingEntry = entryData;
            MakePath(path);
        }
        
        internal OnSelectedFileProperty(ProgramEntry entry, ProgramEntry[] contents, string path)
        {
            SendingEntry = entry;
            Entries = contents;
            Path = path;
        }

        private void MakePath(List<FileEntry> path)
        {
            StringBuilder sb = new StringBuilder();
            sb.Append("C: ");
            foreach (FileEntry f in path)
                sb.Append("\\"+f.ProgramName);
            Path = sb.ToString();
        }

    }
}