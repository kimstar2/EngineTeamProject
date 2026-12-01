using NaughtyAttributes;
using UnityEngine;
using UnityEngine.UI;

namespace Members.KJY.Scripts.Program.Entry
{
    [CreateAssetMenu(fileName = "Image Entry", menuName = "KJY/Program/Program Entry/Image Entry", order = 0)]
    public class ImageEntry : ProgramEntry
    {
        [field:Header("Image Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field:SerializeField] public Sprite SpriteImage {get; private set;}
        [field:SerializeField] public Image.Type ImageType {get;private set;}
        [field:SerializeField] public bool PreserveAspect {get; private set;}
        [field:Header("Override Setting")]
        [field:HorizontalLine(color:EColor.Gray)]
        [field:SerializeField] public bool UseSpriteSize {get; private set;}
        [field:ShowIf(nameof(UseSpriteSize))]
        [field: SerializeField] public float ScaleMulti { get; private set; } = 1f;
    }   
}