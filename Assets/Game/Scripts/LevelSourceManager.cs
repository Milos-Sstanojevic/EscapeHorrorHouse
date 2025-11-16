using System.Collections.Generic;
using System.Linq;
using Game.Scripts.LevelSource;
using NaughtyAttributes;
using SDK;
using SDK.Scripts;
using UnityEditor;
using UnityEngine;

namespace Game
{
    public class LevelSourceManager : MonoBehaviour
    {
        [SerializeField] private PrefabSettings prefabSettings;
        [SerializeField] private HouseFloorSource houseFloorSource;
        [SerializeField] private HousePartType housePartType;
        [SerializeField] private Vector3 houseFloorPosition;
        [SerializeField,HideInInspector] private bool isOpen;
        
        private void Awake()
        {
            gameObject.SetEditorModeOnly();
            if (houseFloorSource!=null && isOpen)
                Open();
            else
                CloseLevelEditor();
        }

        [Button]
        public void Close()
        {
            bool shouldSave=EditorUtility.DisplayDialog("Save?", "Do you want to save before closing?", "Yes", "No");
            if (shouldSave)
                Save(); 
            CloseLevelEditor();
        }

        private void CloseLevelEditor()
        {
            transform.DestroyImmediateChildren();
            isOpen = false;
            houseFloorPosition=Vector3.zero;
        }
    
    
        [Button]
        public void Save()
        {
            if (houseFloorSource == null) return;
        
            var houseLevel = _SaveHouse();
            houseFloorSource.houseLevel = houseLevel;
            houseFloorSource.houseFloorPosition=houseFloorPosition;
            EditorUtility.SetDirty(houseFloorSource);
        }

        private HouseLevel _SaveHouse()
        {
            var houseParts = GetComponentsInChildren<HousePartPlaceholder>().Select(_=>_.GetHousePart()).ToList();
            var spawningPlaces=GetComponentsInChildren<ItemSpawningPlacePlaceholder>().Select(_=>_.Get()).ToList();
            var houseLevel = new HouseLevel()
            {
                houseParts = new List<HousePart>(houseParts),
                itemSpawningPlaces = new List<ItemSpawningPlace>(spawningPlaces)
            };
            
            
            return houseLevel;
        }

        [Button]
        public void AddHousePart()
        {
            var partPrefab=prefabSettings.GetPrefab(housePartType);
            if (partPrefab == null)
            {
                Debug.LogError("No prefab for that part");
                return;
            }
            LevelEditorSpawner.SpawnHousePart(transform,partPrefab,housePartType);
        }

        [Button]
        public void AddItemSpawningPlace()
        {
            var itemPlacePlaceholderPrefab=prefabSettings.GetItemSpawningPlacePrefab();
            if (itemPlacePlaceholderPrefab == null)
            {
                Debug.LogError("No prefab for item spawning place");
                return;
            }

            LevelEditorSpawner.SpawnItemSpawningPlacePlaceholder(transform,itemPlacePlaceholderPrefab);
        }

        [Button]
        public void Open()
        {
            var houseLevel=houseFloorSource.houseLevel;
            houseFloorPosition=houseFloorSource.houseFloorPosition;
            LevelEditorSpawner.SpawnHouseFloor(transform, houseLevel,prefabSettings);
        }
    }
}
