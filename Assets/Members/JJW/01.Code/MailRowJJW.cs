using TMPro;
using UnityEngine;
using UnityEngine.Events;
using UnityEngine.UI;

namespace Members.JJW._01.Code
{
    public class MailRowJJW : MonoBehaviour
    {
        [SerializeField] private Button button;
        [SerializeField] private TMP_Text contactLabel;
        [SerializeField] private TMP_Text previewLabel;

        public void Bind(string contact, string subject, string body, UnityAction onOpen)
        {
            contactLabel.text = contact;
            string preview = (body ?? string.Empty).Replace('\r', ' ').Replace('\n', ' ').Trim();
            previewLabel.text = string.IsNullOrEmpty(preview) ? subject : $"{subject}   {preview}";
            button.onClick.AddListener(onOpen);
        }
    }
}
