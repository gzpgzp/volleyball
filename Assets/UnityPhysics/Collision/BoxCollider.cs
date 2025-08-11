using AE_BEPUPhysics_Addition;
using BEPUphysics.Entities;
using BEPUphysics.Entities.Prefabs;
using FixMath.NET;
using UnityEngine;
using UnityEngine.Serialization;
namespace UnityPhysics.Collision
{
    // 可以后续考虑把这个脚本当作开始创建的脚本而不是先数值，这样就可以不用每创建一个东西就建一个脚本
    public class BoxCollider : MyBaseCollider
    {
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

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            Vector3 halfExtents = new Vector3(width/transform.localScale.x, height/transform.localScale.y, length/transform.localScale.z);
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

