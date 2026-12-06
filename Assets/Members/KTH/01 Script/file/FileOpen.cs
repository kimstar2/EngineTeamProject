using TMPro;
using UnityEngine;
using Members.KJY.Scripts.Program.Entry;

public class FileOpen : MonoBehaviour
{
    [SerializeField] private TMP_Text _fileName;
    [SerializeField] private FileEntry _fileData;
    [SerializeField] private FileViewer _fileViewer;

    private void Awake() => RefreshName();

    public void SetData(FileEntry data, FileViewer viewer)
    {
        _fileData = data;
        _fileViewer = viewer;
        RefreshName();
    }

    public void Open()
    {
        if (_fileData && _fileViewer)
            _fileViewer.SelectFile(_fileData, this);
    }

    public void RefreshName()
    {
        if (_fileData != null)
            _fileName.SetText(_fileData.ProgramName);
    }

}
