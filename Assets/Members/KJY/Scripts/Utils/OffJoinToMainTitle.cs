using System;
using Members.KJY.Scripts.MainTitle;
using UnityEngine;

namespace Members.KJY.Scripts.Utils
{
    public class OffJoinToMainTitle : MonoBehaviour
    {
        [SerializeField] private bool isNull;
        private void Awake()
        {
            if (RenderManager.Inst != isNull)
                gameObject.SetActive(false);
        }
    }
}