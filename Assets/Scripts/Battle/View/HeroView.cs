using AE_BEPUPhysics_Addition;
using BEPUphysics.Entities.Prefabs;
using UnityEngine;
using UnityEngine.Serialization;
using UnityPhysics.Collision;

namespace Battle.View
{
    public class HeroView : MyBaseCollider
    {
        private static Vector3 TurnV3 = new Vector3(-1f,1f,1f); 
        
        [SerializeField] private SpineController spineController;
        private Box m_box;
        [FormerlySerializedAs("m_length")] [SerializeField]
        private float length;

        [FormerlySerializedAs("m_width")] [SerializeField]
        private float width;

        [FormerlySerializedAs("m_height")] [SerializeField]
        private float height;

        public float Length
        {
            get => length;
            set
            {
                length = value;
                if (m_box != null)
                {
                    m_box.Length = value.ToFix64();
                }
            }
        }

        public float Width
        {
            get => width;
            set
            {
                width = value;
                if (m_box != null)
                {
                    m_box.Width = value.ToFix64();
                }
            }
        }

        public float Height
        {
            get => height;
            set
            {
                height = value;
                if (m_box != null)
                {
                    m_box.Height = value.ToFix64();
                }
            }
        }

        public void Init(Box box)
        {
            this.m_box = box;
        }

        public void SetTurn(bool needTurn)
        {
            spineController.transform.localScale = needTurn? Vector3.one : TurnV3;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Vector3 halfExtents = new Vector3(width/transform.localScale.x, height/transform.localScale.z, length/transform.localScale.y);
            // // 获取原始变换的位置、旋转和缩放信息
            // Vector3 position = transform.position;
            // Quaternion rotation = transform.rotation;
            // Vector3 scale = new Vector3(1, 1, 1); // 将缩放设置为 (1, 1, 1)
            // // 构建一个新的局部到世界的变换矩阵，缩放为 (1, 1, 1)
            // Matrix4x4 newLocalToWorldMatrix = Matrix4x4.TRS(position, rotation, scale);
            Matrix4x4 newLocalToWorldMatrix = transform.localToWorldMatrix;
            Gizmos.matrix = newLocalToWorldMatrix;
            Gizmos.color = Color.green;
            Gizmos.DrawWireCube(Vector3.zero, halfExtents);
        }
#endif
    }
}