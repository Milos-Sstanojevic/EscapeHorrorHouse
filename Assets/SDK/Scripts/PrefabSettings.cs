using System;
using System.Collections.Generic;
using Game;
using UnityEngine;

namespace SDK.Scripts
{
    [CreateAssetMenu(menuName = "Prefabs", fileName = "PrefabSettings", order = 0)]
    public class PrefabSettings : ScriptableObject
    {
        [SerializeField] private List<HousePartEntry> houseParts;
        [SerializeField] private ItemSpawningPlacePlaceholder itemSpawningPlacePlaceholderPrefab;
        
        public HousePartPlaceholder GetPrefab(HousePartType housePartType)
        {
            for(int i=0;i<houseParts.Count;i++)
                if(houseParts[i].type==housePartType)
                    return houseParts[i].prefab;
            return null;
        }

        public ItemSpawningPlacePlaceholder GetItemSpawningPlacePrefab() => itemSpawningPlacePlaceholderPrefab;

    }

    [Serializable]
    public struct HousePartEntry
    {
        public HousePartType type;
        public HousePartPlaceholder prefab;
    }


    public enum HousePartType
    {
        Wall,
        Window,
        Door,
        Roof,
        Stairs
    }
}