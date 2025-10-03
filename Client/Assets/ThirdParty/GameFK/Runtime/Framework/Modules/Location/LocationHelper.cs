using MyGameFK.Core;
using TMPro;
using Unity.Collections;
using UnityEngine;
using UnityEngine.UI;

namespace MyGameFK.Location
{
    public class LocationHelper : MonoBehaviour
    {
        public string Id;

        [ReadOnly]
        public string LocationStr;


        [ContextMenu("Execute")]
        public void Execute()
        {
            LoadLocation();
            
            var text = gameObject.GetComponent<Text>();
            if (text != null)
            {
                text.text = LocationStr;
                return;
            }

            var tmpText = gameObject.GetComponent<TMP_Text>();
            if (tmpText != null)
            {
                tmpText.text = LocationStr;
                return;
            }

            var tmText = gameObject.GetComponent<TextMesh>();
            if (tmText != null)
            {
                tmText.text = LocationStr;
                return;
            }
        }

        private void LoadLocation()
        {
            LocationStr = GameCenter.LocationMgr.GetLocationStr(Id);
        }

        private void Start()
        {
            Execute();
        }
    }
}