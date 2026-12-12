using System;
using System.Collections;
using System.Collections.Generic;
using Game.Scripts.GamePlay.Items;
using UnityEngine;

namespace Game.Scripts.GamePlay.Drop.UI
{
    public class ItemDropUI : MonoBaseUI
    {
        [SerializeField] 
        private DropItemElement[] dropItemElements;

        public event Action OnClose;
        
        public void Populate(List<DropItem> dropItems, Action<DropItem> onChoose)
        {
            foreach (DropItemElement dropItemElement in dropItemElements)
            {
                dropItemElement.gameObject.SetActive(false);
            }
            int count = dropItems.Count;
            for (int i = 0; i < count; i++)
            {
                DropItem dropItem = dropItems[i];
                dropItemElements[i].SetData(dropItem, () => onChoose?.Invoke(dropItem), dropItem.IsGlitched);
                dropItemElements[i].gameObject.SetActive(true);
            }
        }

        public override IEnumerator Close()
        {
            yield return base.Close();
            OnClose?.Invoke();
        }
    }
}