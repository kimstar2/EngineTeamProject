using _TevLib.ServiceLocatorSystem;
using Members.KJY.Scripts.Core.Services;
using Members.KJY.Scripts.Program;
using Members.KJY.Scripts.Program.Entry;
using UnityEngine;

namespace Members.JJW._01.Code
{
    [DefaultExecutionOrder(1001)]
    public class MailDesktopIcon : MonoBehaviour
    {
        [SerializeField] private ProgramInfoSO mail;
        [SerializeField] private ProgramEntry mailEntry;

        private void Start()
        {
            if (transform.Find(mailEntry.name) != null)
                return;

            var apps = ServiceLocator.GetService<IApplicationManager>();
            apps.Make(mail, mailEntry);
        }
    }
}
