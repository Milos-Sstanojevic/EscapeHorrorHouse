using Game.Scripts.LevelSource;
using UnityEngine;

namespace Game
{
    public class ItemSpawningPlacePlaceholder : MonoBehaviour
    {
        private Transform _tr;

        public void Init(Vector3 position)
        {
            _tr = transform;
            _tr.position = position;
        }

        public ItemSpawningPlace Get() =>new ItemSpawningPlace(){position =  _tr.position};
    }
}
