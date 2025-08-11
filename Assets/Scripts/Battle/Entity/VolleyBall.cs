using AE_BEPUPhysics_Addition;

using BEPUphysics.Entities.Prefabs;
using DefaultNamespace;
using ResourceManger;
using UnityEngine;
using UnityPhysics.MyEntities;
using SphereCollider = UnityPhysics.Collision.SphereCollider;

namespace Battle.Entity
{
    public class VolleyBall : Ball
    {
        public override void Init(MyEntityContext ctx)
        {
            base.Init(ctx);
            myShape.Tag = "VolleyBall";
        }

        public override void CreateEntity()
        {
            collider = ResourcesManager.Instance.LoadAndInstantiate(ballCtx.prefabPath).GetComponent<SphereCollider>();
            
            ballCtx.radius = collider.Radius.ToFix64();
            
            myShape = new Sphere(ballCtx.pos, ballCtx.radius, ballCtx.mass);
            
            collider.Init(myShape,ballCtx);
        }

        public override void DestroyEntity()
        {
            GameObject.Destroy(collider.gameObject);
        }

        public override void UpdatePosition()
        {
            var v = GetEntity().LinearVelocity;
            v.Z = 0;
            GetEntity().LinearVelocity = v;

            var pos = GetEntity().Position;
            pos.Z = 0;
            GetEntity().Position = pos;
            base.UpdatePosition();
        }
    }
}