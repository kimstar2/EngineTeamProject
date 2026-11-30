using System;
using Members.KJY.Scripts.Program.Func.FuncInternet;
using UnityEngine;

[CreateAssetMenu(fileName = "SearchData", menuName = "KTH/SearchData")]
public class SearchData : ScriptableObject
{
    public string Keyword;
    public string Title;
    public string Description;
    public WebSite openWebsite; 
}