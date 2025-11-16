using System;
using System.Collections.Generic;
using SDK.Scripts;
using UnityEngine;

namespace Game.Scripts.LevelSource
{
    [CreateAssetMenu(menuName = "Level/LevelSource", fileName = "LevelSource", order = 0)]
    public class HouseFloorSource : ScriptableObject
    {
        [HideInInspector] public HouseLevel houseLevel;
        public Vector3 houseFloorPosition;
    }

    [Serializable]
    public struct HouseLevel
    {
        public List<HousePart> houseParts;
        public List<ItemSpawningPlace> itemSpawningPlaces;
    }
    
    [Serializable]
    public struct HousePart
    {
        public HousePartType type;
        public Vector3 position;
        public Quaternion rotation;
    }

    [Serializable]
    public struct ItemSpawningPlace
    {
        public Vector3 position;
    }
}