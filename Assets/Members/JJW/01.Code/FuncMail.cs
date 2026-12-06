using System;
using Members.KJY.Scripts.Program.Func;
using TMPro;
using UnityEngine;
using UnityEngine.UI;

namespace Members.JJW._01.Code
{
    public class FuncMail : ProgramFunc
    {
        private enum Folder { Inbox, Sent, Drafts }

        [Serializable]
        private struct Letter
        {
            public Folder folder;
            public string contact;
            public string subject;
            [TextArea(3, 14)] public string body;
        }

        [SerializeField] private Letter[] letters;
        [SerializeField] private Button inboxButton;
        [SerializeField] private Button sentButton;
        [SerializeField] private Button draftsButton;
        [SerializeField] private Button homeButton;
        [SerializeField] private Color selectedColor = new Color32(178, 220, 249, 255);
        [SerializeField] private ScrollRect listView;
        [SerializeField] private MailRowJJW rowTemplate;
        [SerializeField] private ScrollRect detailView;
        [SerializeField] private TMP_Text detailContact;
        [SerializeField] private TMP_Text detailSubject;
        [SerializeField] private TMP_Text detailBody;

        private MailRowJJW[] _rows;

        public override void Init()
        {
            inboxButton.onClick.AddListener(() => ShowFolder(Folder.Inbox));
            sentButton.onClick.AddListener(() => ShowFolder(Folder.Sent));
            draftsButton.onClick.AddListener(() => ShowFolder(Folder.Drafts));
            homeButton.onClick.AddListener(() => ShowFolder(Folder.Inbox));

            _rows = new MailRowJJW[letters.Length];
            for (int i = 0; i < letters.Length; i++)
            {
                Letter letter = letters[i];
                MailRowJJW row = Instantiate(rowTemplate, listView.content);
                row.Bind(letter.contact, letter.subject, letter.body, () => ShowLetter(letter));
                _rows[i] = row;
            }
            ShowFolder(Folder.Inbox);
        }

        private void ShowFolder(Folder folder)
        {
            inboxButton.image.color = folder == Folder.Inbox ? selectedColor : Color.white;
            sentButton.image.color = folder == Folder.Sent ? selectedColor : Color.white;
            draftsButton.image.color = folder == Folder.Drafts ? selectedColor : Color.white;
            detailView.gameObject.SetActive(false);
            listView.gameObject.SetActive(true);
            for (int i = 0; i < letters.Length; i++)
                _rows[i].gameObject.SetActive(letters[i].folder == folder);
            ScrollToTop(listView);
        }

        private void ShowLetter(Letter letter)
        {
            listView.gameObject.SetActive(false);
            detailView.gameObject.SetActive(true);
            detailContact.text = letter.contact;
            detailSubject.text = letter.subject;
            detailBody.text = letter.body;
            ScrollToTop(detailView);
        }

        private static void ScrollToTop(ScrollRect view)
        {
            LayoutRebuilder.ForceRebuildLayoutImmediate(view.content);
            view.StopMovement();
            view.verticalNormalizedPosition = 1f;
        }
    }
}
