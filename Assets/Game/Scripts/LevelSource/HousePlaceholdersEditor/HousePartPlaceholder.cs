using Game.Scripts.LevelSource;
using SDK.Scripts;
using UnityEngine;

namespace Game
{
    public class HousePartPlaceholder : MonoBehaviour
    {
        private HousePartPlaceholder _prefab;
        private HousePartType _type;
        private Transform _tr;

        public HousePart GetHousePart()=>new HousePart()
            {
                position = _tr.position,
                type = _type,
                rotation = _tr.rotation
            };

        public void Init(Vector3 position, Quaternion rotation, HousePartType type)
        {
            _type = type;
            _tr = transform;
            _tr.position = position;
            _tr.rotation = rotation;
        }
    }
}