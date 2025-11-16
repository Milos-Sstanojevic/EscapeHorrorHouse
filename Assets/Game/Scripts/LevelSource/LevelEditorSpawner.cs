using System.Collections.Generic;
using SDK.Scripts;
using UnityEditor;
using UnityEngine;

namespace Game.Scripts.LevelSource
{
    public static class LevelEditorSpawner
    {
        public static void SpawnHouseFloor(Transform parent, HouseLevel houseLevel, PrefabSettings prefabs)
        {
            var parts=houseLevel.houseParts;
            var places=houseLevel.itemSpawningPlaces;
            SpawnItemPlaces(places,prefabs,parent);
            SpawnHouseParts(parts,prefabs,parent);
        }

        private static void SpawnHouseParts(List<HousePart> parts, PrefabSettings prefabs, Transform parent)
        {
            if (parts == null || parts.Count <= 0) return;

            for (int i = 0; i < parts.Count; i++)
            {
                var part = parts[i];
                var prefab = prefabs.GetPrefab(part.type);
                if(prefab==null) continue;
                var partInstance=(HousePartPlaceholder)PrefabUtility.InstantiatePrefab(prefab,parent);
                partInstance.Init(part.position,part.rotation,part.type);
            }
        }
        
        private static void SpawnItemPlaces(List<ItemSpawningPlace> places, PrefabSettings prefabs, Transform parent)
        {
            if(places==null || places.Count<=0) return;
            
            for (int i = 0; i < places.Count; i++)
            {
                var place = places[i];
                var prefab=prefabs.GetItemSpawningPlacePrefab();
                if (prefab == null) return;
                var placeInstance = (ItemSpawningPlacePlaceholder)PrefabUtility.InstantiatePrefab(prefab,parent);
                placeInstance.Init(place.position);
            }
        }

        public static void SpawnHousePart(Transform parent, HousePartPlaceholder prefab, HousePartType type)
        {
            var part=(HousePartPlaceholder)PrefabUtility.InstantiatePrefab(prefab,parent);
            part.Init(Vector3.zero,Quaternion.identity,type);
        }

        public static void SpawnItemSpawningPlacePlaceholder(Transform parent, ItemSpawningPlacePlaceholder itemPlacePlaceholderPrefab)
        {
            var place=(ItemSpawningPlacePlaceholder)PrefabUtility.InstantiatePrefab(itemPlacePlaceholderPrefab,parent);
            place.Init(Vector3.zero);
        }
    }
}