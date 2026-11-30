using System;
using System.Linq;
using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Utils.Mono;
using NaughtyAttributes;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func.FuncFileExplorer
{
    public class FuncFileProperty : ProgramFunc
    {
        [SerializeField] private MonoImage iconImage;
        [SerializeField] private MonoTMP_UGUI nameText;
        [SerializeField] private MonoTMP_UGUI programTypeText;
        [SerializeField] private MonoTMP_UGUI pathText;
        [SerializeField] private MonoTMP_UGUI sizeText;
        [SerializeField] private MonoTMP_UGUI makeDateText;
        
        [Header("File Setting")]
        [HorizontalLine(color: EColor.Gray)]
        [SerializeField] private MonoRect fileSettingParent;
        [SerializeField] private MonoTMP_UGUI contentText;

        public void SetPropertyData(FilePropEntry entry)
        {
            pathText.SetText(entry.FilePropEvent.Path);
            nameText.SetText(entry.FilePropEvent.SendingEntry.ProgramName);
            programTypeText.SetText(entry.FilePropEvent.SendingEntry.BaseProgram.ToString());
            
            if (ServiceLocator.GetService<IApplicationManager>().ProgramDict.TryGetValue(entry.FilePropEvent.SendingEntry.BaseProgram, out var info))
                iconImage.SetImage(info.ProgramIcon);
            sizeText.SetText($"{entry.FilePropEvent.SendingEntry.FileSize}{entry.FilePropEvent.SendingEntry.SizeType}");
            makeDateText.SetText(entry.FilePropEvent.SendingEntry.MakeDate);
            
            if (entry.FilePropEvent.SendingEntry is not FileEntry file)
            {
                fileSettingParent.gameObject.SetActive(false);
                return;
            }
            
            var size = GetSize(entry.FilePropEvent.Entries);
            sizeText.SetText($"{size.size}{size.type}");
            
            int folderCount = 0;
            foreach (ProgramEntry prgEntry in file.ProgramList)
            {
                if (prgEntry.BaseProgram == ProgramType.File)
                    ++folderCount;
            }    
            foreach (ProgramEntry prgEntry in file.HideProgramEntryList)
            {
                if (prgEntry.BaseProgram == ProgramType.File)
                    ++folderCount;
            }

            contentText.SetText($"파일 { file.HideProgramEntryList.Count+file.ProgramList.Count - folderCount}, 폴더 {folderCount}");
        }

        private (int size, SizeType type) GetSize(ProgramEntry[] entries)
        {
            int result = 0;
            foreach (ProgramEntry e in entries)
            {
                result += Calc(e);
            }

            return result switch
            {
                >= 1024 * 1024 => (result/(1024*1024), SizeType.Gb),
                >= 1024 => (result/1024, SizeType.Mb),
                >= 0 => (result, SizeType.Kb), 
                _ => throw new ArgumentOutOfRangeException()
            };
        }

        private int Calc(ProgramEntry e)
        {
            int multi = e.SizeType switch
            {
                SizeType.Kb => 1,
                SizeType.Mb => 1024,
                SizeType.Gb => 1024 * 1024,
                _ => throw new ArgumentOutOfRangeException()
            };
            
            int addChild = 0;
            if (e is FileEntry file)
            {
                addChild += file.ProgramList.Sum(Calc);
                addChild += file.HideProgramEntryList.Sum(Calc);
            }

            return e.FileSize * multi + addChild;
        }
    }
}