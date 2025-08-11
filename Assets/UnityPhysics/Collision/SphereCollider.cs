using AE_BEPUPhysics_Addition;
using BEPUphysics.Entities;
using BEPUphysics.Entities.Prefabs;
using FixMath.NET;
using UnityEngine;
using UnityEngine.Serialization;
using UnityPhysics.MyEntities;
using Space = BEPUphysics.Space;

namespace UnityPhysics.Collision
{
    public class SphereCollider : MyBaseCollider
    {
        private Sphere m_sphere;

        [FormerlySerializedAs("m_radius")] [SerializeField]
        private float radius;
        
        [FormerlySerializedAs("m_kineticFriction")] [SerializeField]
        private float kineticFriction;
        
        [FormerlySerializedAs("m_staticFriction")] [SerializeField]
        private float staticFriction;

        public float Radius
        {
            get => radius;
            set
            {
                radius = value;
                if (m_sphere != null)
                {
                    m_sphere.Radius = value.ToFix64();
                }
            }
        }

        public void Init(Sphere box, BallContext ctx)
        {
            this.m_sphere = box;

            m_sphere.Material.StaticFriction = staticFriction.ToFix64();
            m_sphere.Material.KineticFriction = kineticFriction.ToFix64();
            m_sphere.Material.Bounciness = ctx.bounceForce;
        }

#if UNITY_EDITOR
        private void OnDrawGizmos()
        {
            //这里的center是相对目标中心而言，因为旋转cube与目标位置相同所以是zero
            float error = 0.005f;
            Gizmos.color = Color.green;
            var pos1 = transform.position;
            AEGizmosDraw.DrawWireCircle(pos1, transform.up, transform.forward, radius + error, 360f);
            AEGizmosDraw.DrawWireCircle(pos1, transform.up, transform.right, radius + error, 360f);
            AEGizmosDraw.DrawWireCircle(pos1, transform.forward, transform.right, radius + error, 360f);
        }
#endif
    }
}