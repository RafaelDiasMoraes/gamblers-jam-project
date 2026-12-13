using System;
using System.Collections.Generic;
using System.Linq;
using Game.Scripts.GamePlay.Items;
using UnityEngine;

namespace Game.Scripts.GamePlay.Database
{
    public class ItemDataBase : MonoBehaviour
    {
        private Dictionary<string, BaseItemData> _items = new ();
        public static ItemDataBase Instance;
        public BaseItemData[] Items => _items.Values.ToArray();
        public Dictionary<string, BaseItemData> ItemData => _items;

        private void Awake()
        {
            if (Instance != null)
            {
                Destroy(gameObject);
                throw new Exception("ItemDataBase has already been initialized!");
            }

            Instance = this;
            BaseItemData[] items = Resources.LoadAll<BaseItemData>("Tuning");
            foreach (BaseItemData item in items)
            {
                if (!item.isDroppable)
                {
                    continue;
                }
                if (!_items.TryAdd(item.itemName, item))
                {
                    Debug.LogError($"Item {item.itemName} already exists!");
                }
            }
        }
    }
}