using BEPUphysics.Entities;
using BEPUphysics.Entities.Prefabs;
using FixMath.NET;
using ResourceManger;
using UnityEngine;
using UnityPhysics.Collision;
using SphereCollider = UnityPhysics.Collision.SphereCollider;
using Vector3 = BEPUutilities.Vector3;

namespace UnityPhysics.MyEntities
{
    public class BallContext : MyEntityContext
    {
        public Fix64 radius;
        public Fix64 mass;
    }

    public class Ball : MyEntity
    {
        protected SphereCollider collider;
        protected Sphere myShape;
        protected BallContext ballCtx;
        
        public Vector3 pos=>myShape.Position;
        
        public override void Init(MyEntityContext ctx)
        {
            ballCtx = (BallContext)ctx;
            CreateEntity();
        }

        public override void CreateEntity()
        {
            collider = ResourcesManager.Instance.LoadAndInstantiate(ballCtx.prefabPath).GetComponent<SphereCollider>();
            myShape = new Sphere(ballCtx.pos, ballCtx.radius, ballCtx.mass);

            myShape.Material.Bounciness = ballCtx.bounceForce;
            
            collider.Init(myShape,ballCtx);
        }

        public override void DestroyEntity()
        {
             
        }

        public override int GetId()
        {
            return ballCtx.id;
        }

        public override Entity GetEntity()
        {
            return myShape;
        }

        public override MyBaseCollider GetCollider()
        {
            return collider;
        }
        
        public override void SetPos(Vector3 pos)
        {
            myShape.LinearVelocity = Vector3.Zero;
            myShape.Position = pos;
        }

        public void SetActive(bool isActive)
        {
            collider.gameObject.SetActive(isActive);
        }

        public override void UpdatePosition()
        {
            collider.UpdatePosition(myShape.Position);
        }
    }
}