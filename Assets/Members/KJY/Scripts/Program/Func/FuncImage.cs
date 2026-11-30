using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.Utils.Mono;
using UnityEngine;

namespace Members.KJY.Scripts.Program.Func
{
    public class FuncImage : ProgramFunc
    {
        [SerializeField] private MonoImage image;
        public void SetImage(ProgramController pc,ImageEntry entry)
        {
            image.SetImage(entry.SpriteImage);
            image.Image.type = entry.ImageType;
            image.Image.preserveAspect = entry.PreserveAspect;

            if (entry.UseSpriteSize)
            {
                pc.ProgramRect.Rect.sizeDelta = entry.SpriteImage.textureRect.size * entry.ScaleMulti;
                pc.SetLastSize(entry.SpriteImage.textureRect.size * entry.ScaleMulti);
            }
        }
    }
}