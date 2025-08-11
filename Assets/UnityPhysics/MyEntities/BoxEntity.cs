using AE_BEPUPhysics_Addition;
using BEPUphysics.Entities;
using BEPUphysics.Entities.Prefabs;
using BEPUutilities;
using FixMath.NET;
using ResourceManger;
using UnityEngine;
using UnityPhysics.Collision;
using BoxCollider = UnityPhysics.Collision.BoxCollider;
using SphereCollider = UnityPhysics.Collision.SphereCollider;
using Vector3 = BEPUutilities.Vector3;

namespace UnityPhysics.MyEntities
{
    public class BoxContext : MyEntityContext
    {
        public Fix64 mass;
        public Fix64 width;
        public Fix64 height;
        public Fix64 length;
    }

    public class BoxEntity : MyEntity
    {
        protected BoxCollider collider;
        protected Box myShape;
        protected BoxContext ctx;
        
        public override void Init(MyEntityContext ctx)
        {
            this.ctx = (BoxContext)ctx;
            CreateEntity();
        }

        public override void CreateEntity()
        {
            // todo:这些数据应该从配置表还是预制体获取呢？
            collider = ResourcesManager.Instance.LoadAndInstantiate(ctx.prefabPath).GetComponent<BoxCollider>();
            ctx.width = collider.Width.ToFix64();
            ctx.height = collider.Height.ToFix64();
            ctx.length = collider.Length.ToFix64();
            
            myShape = new Box(ctx.pos,ctx.width,ctx.height,ctx.length,ctx.isStatic ? F64.C0 : ctx.mass);
            myShape.Material.Bounciness = ctx.bounceForce;
        }

        public override void DestroyEntity()
        {
            
        }

        public override int GetId()
        {
            return ctx.id;
        }

        public override void SetPos(Vector3 pos)
        {
            myShape.Position = pos;
        }

        public override Entity GetEntity()
        {
            return myShape;
        }

        public override MyBaseCollider GetCollider()
        {
            return collider;
        }

        public override void UpdatePosition()
        {
            collider.UpdatePosition(myShape.Position);
        }
    }
}