#if UNITY_EDITOR
using System.Collections.Generic;
using System.Linq;

using UnityEditor;

using UnityEngine;

namespace Core
{
    public class ObjectArray : MonoBehaviour
    {
        [SerializeField] GameObject Prefab;

        [Space]
        [SerializeField] Vector3Int Dimensions = Vector3Int.one;
        [SerializeField] Vector3 Spread = Vector3.zero;
        [SerializeField] Vector3 Offset = Vector3.zero;
        [SerializeField] Vector3 Rotation = Vector3.zero;

        public void Apply()
        {
            if (!Prefab)
                return;

            var list = new List<Transform>();

            list.AddRange(transform.GetComponentsInChildren<Transform>().Where(x => !x.Equals(transform)));

            var c = 0;
            for (int x = 0; x < Dimensions.x; x++)
                for (int y = 0; y < Dimensions.y; y++)
                    for (int z = 0; z < Dimensions.z; z++, c++)
                    {
                        Transform t = null;
                        if (c < list.Count)
                            t = list[c];
                        else
                            t = Instantiate(Prefab, transform).transform;

                        t.localPosition = x * Spread.x * Vector3.right + y * Spread.y * Vector3.up + z * Spread.z * Vector3.forward + Offset;
                        t.localRotation = Quaternion.Euler(Rotation);
                    }

            if (c < list.Count)
                for (int l = list.Count - 1; l >= c; l--)
                {
                    DestroyImmediate(list[l].gameObject);

                    list.RemoveAt(l);
                }

            EditorUtility.SetDirty(this);
        }
    }

    [CustomEditor(typeof(ObjectArray))]
    public class ObjectArrayEditor : Editor
    {
        public override void OnInspectorGUI()
        {
            var array = (ObjectArray)target;
            if (!array)
                return;

            if (GUILayout.Button("Apply"))
                array.Apply();

            base.OnInspectorGUI();
        }
    }
}
#endif