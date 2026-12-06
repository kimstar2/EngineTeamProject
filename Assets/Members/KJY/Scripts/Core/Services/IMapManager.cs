using Members.JJW._01.Code;
using Members.KJY.Scripts.Program.Entry;
using Members.KJY.Scripts.World;

namespace Members.KJY.Scripts.Core.Services
{
    public interface IMapManager
    {
        WorldMap GetOrCreate(MapEntry entry);
        PlayerWindowBoundsJJW ActivePlayer { get;  }
        public void SetPlayer(PlayerWindowBoundsJJW player);
        public void SetRainWindowVisible(bool visible);
        public void BeginMapMusic();
        public void EndMapMusic();
    }
}
