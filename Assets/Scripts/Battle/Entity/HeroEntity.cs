using AE_BEPUPhysics_Addition;
using Battle.Entity.Shape;
using Battle.View;
using BEPUphysics.BroadPhaseEntries;
using BEPUphysics.BroadPhaseEntries.MobileCollidables;
using BEPUphysics.CollisionTests;
using BEPUphysics.Entities.Prefabs;
using BEPUphysics.NarrowPhaseSystems.Pairs;
using BEPUutilities;
using FixMath.NET;
using Hero;
using ResourceManger;
using UnityEngine;
using UnityPhysics.Collision;
using UnityPhysics.MyEntities;
using Ray = BEPUutilities.Ray;
using Space = BEPUphysics.Space;
using Vector3 = BEPUutilities.Vector3;

namespace Battle.Entity
{
    public class HeroEntityContext : MyEntityContext
    {
        public int heroId;
        public HeroData heroData;
        public Fix64 width;
        public Fix64 height;
        public Fix64 length;
        public Fix64 mass;
    }

    public class HeroEntity : MyEntity
    {
        private HeroEntityContext ctx;
        private Box shape;
        private HeroView view;
        private Vector3 rayDir = new Vector3(0, -1f, 0);

        private bool isGrounded;
        
        public Vector3 Pos => shape.Position;
        
        public void Jump()
        {
            if (isGrounded)
            {
                shape.ApplyImpulse(shape.Position, ctx.heroData.jumpPower * Vector3.Up);
            }
        }

        public override void Init(MyEntityContext ctx)
        {
            this.ctx = (HeroEntityContext)ctx;
            CreateEntity();
            shape.CollisionInformation.Events.ContactCreated += OnContactCreated;
        }

        public void Update(Space space)
        {
            Vector3 rayOrigin = shape.Position;
            Vector3 rayDirection = rayDir;

            isGrounded = space.RayCast(new Ray(rayOrigin, rayDirection),
                1.1f.ToFix64(),
                (coll) =>
                {
                    if (coll == shape.CollisionInformation)
                        return false;
                    return true;
                },
             out var result);
        }

        public override void CreateEntity()
        {
            view = ResourcesManager.Instance.LoadAndInstantiate(ctx.prefabPath).GetComponent<HeroView>();

            ctx.width = view.Width.ToFix64();
            ctx.height = view.Height.ToFix64();
            ctx.length = view.Length.ToFix64();

            shape = new Box(ctx.pos, ctx.width, ctx.height, ctx.length, ctx.isStatic ? F64.C0 : ctx.mass);
            view.Init(shape);
        }

        public override void DestroyEntity()
        {
        }

        public override int GetId()
        {
            return ctx.id;
        }

        public override BEPUphysics.Entities.Entity GetEntity()
        {
            return shape;
        }

        public override MyBaseCollider GetCollider()
        {
            return view;
        }

        public override void UpdatePosition()
        {
            view.UpdatePosition(shape.Position);
        }

        public override void SetPos(Vector3 heroPos)
        {
            shape.Position = heroPos;
            shape.LinearVelocity = Vector3.Zero;
        }

        // 设置是否镜像
        public void SetTurn(bool needTurn)
        {
            view.SetTurn(needTurn);
        }

        private void OnContactCreated(EntityCollidable sender, Collidable other, CollidablePairHandler pair,
            ContactData contact)
        {
            var otherEntity = (other as EntityCollidable)?.Entity;

            if (otherEntity?.Tag is string tag)
            {
                if (tag == "VolleyBall")
                {
                    var dir = (otherEntity.Position - shape.Position);
                    dir.X = dir.X > 0 ? 1 : -1;
                    dir.Z = 0f.ToFix64();
                    dir.Y = 0f.ToFix64();
                    dir.Normalize();
                    dir.Y = 2f.ToFix64();
                    dir.Normalize();
                    otherEntity.ApplyImpulse(otherEntity.Position, ctx.heroData.kickPower * dir);
                }
            }
        }
    }
}