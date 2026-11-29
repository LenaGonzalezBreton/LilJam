using System;
using UnityEngine;
using UnityEngine.Tilemaps;

namespace Stations
{
    public class FurnaceAnimator : MonoBehaviour
    {
        public TilemapRenderer tilemapRenderer;
        private WorkStation workStation;

        private void Start()
        {
            workStation = GetComponent<WorkStation>();
        }

        private void LateUpdate()
        {
            if (tilemapRenderer == null || workStation == null)
            {
                Debug.LogError("FurnaceAnimator: No TilemapRenderer or WorkStation component found.");
                return;
            }

            tilemapRenderer.sortingOrder = workStation.isCrafting ? 3 : -1;
        }
    }
}
