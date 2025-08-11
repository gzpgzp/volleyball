using System.Collections.Generic;
using System.Text;
using Battle.Entity;
using BEPUphysics;
using BEPUphysics.CollisionShapes.ConvexShapes;
using BEPUphysics.Constraints.SolverGroups;
using BEPUphysics.Constraints.TwoEntity.Joints;
using BEPUphysics.PositionUpdating;
using BEPUutilities;
using DefaultNamespace;
using Net.FrameSync;
using UnityPhysics.MyEntities;

namespace Battle
{
    public class EntityManager
    {
        private Dictionary<int,HeroEntity> heroEntities = new Dictionary<int, HeroEntity>();
        private Dictionary<int, MyEntity> entities = new Dictionary<int, MyEntity>();
        private Dictionary<string, BattlePlayer> playerHeroes = new Dictionary<string, BattlePlayer>();
        private Space space;

        private int entityId = 0;

        public Dictionary<int, HeroEntity> HeroEntities { get { return heroEntities; } }
        
        public EntityManager(Space space)
        {
            this.space = space;
        }

        public void Init(Dictionary<string, BattlePlayer> playerHeroes)
        {
            this.playerHeroes = playerHeroes;
        }

        public void ParseInput(Dictionary<string, InputContent> playerInputs)
        {
            foreach (var playerInput in playerInputs)
            {
                playerHeroes[playerInput.Key].Action(playerInput.Value);
            }
        }

        public void InitPlayerHero(string playerId, int heroOneId, int heroTwoId)
        {
            var player = playerHeroes[playerId];
            var heroOne = CreateHero(heroOneId);
            var heroTwo = CreateHero(heroTwoId);
            player.AddHero(heroOne, heroTwo);
        }

        public void Update()
        {
            foreach (var kv in heroEntities)
            {
                kv.Value.Update(space);
            }   
            foreach (var kv in entities)
            {
                kv.Value.UpdatePosition();
            }
        }

        public HeroEntity CreateHero(int heroId)
        {
            entityId++;

            StringBuilder prefabPath = new StringBuilder(Prefabs.HeroPath);
            prefabPath.Append(heroId);
            
            var heroEntity = new HeroEntity();
            var heroContext = new HeroEntityContext()
            {
                id = entityId,
                heroId = heroId,
                heroData = ConfigManager.Instance.GetHeroData(heroId),

                width = 1,
                height = 1,
                length = 1,
                mass = 1,
                
                prefabPath = prefabPath.ToString(),
            };

            heroEntity.Init(heroContext);
            heroEntity.GetEntity().LocalInertiaTensorInverse = new Matrix3x3(1,0,0,0,1,0,0,0,0);
            heroEntity.GetEntity().PositionUpdateMode=PositionUpdateMode.Continuous;
            space.Add(heroEntity.GetEntity());
            
            entities[entityId] = heroEntity;
            heroEntities[entityId] = heroEntity;
            return heroEntity;
        }

        public T CreateEntity<T>(MyEntityContext ctx) where T : MyEntity, new()
        {
            entityId++;
            ctx.id = entityId;

            var entity = new T();
            entity.Init(ctx);

            space.Add(entity.GetEntity());
            entity.GetEntity().LocalInertiaTensorInverse = new Matrix3x3(1,0,0,0,1,0,0,0,0);
            entity.GetEntity().PositionUpdateMode = PositionUpdateMode.Continuous;

            entities[entityId] = entity;

            return entity;
        }

        public void DestroyEntity(MyEntity entity)
        {
            entity.DestroyEntity();
            space.Remove(entity.GetEntity());
            entities.Remove(entityId);
        }
    }
}