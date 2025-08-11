using System.Collections.Generic;
using ConfigData;
using Hero;
using Tools;
using UnityEngine;

namespace DefaultNamespace
{
    public class ConfigManager : Singleton<ConfigManager>
    {
        private Dictionary<int, HeroConfigData> heroConfigData = new Dictionary<int, HeroConfigData>();
        private List<int> selectableHeroes = new List<int>();

        public void Init()
        {
            ReadConfig();
        }

        private void ReadConfig()
        {
            string path = Application.streamingAssetsPath + "/Heroes.csv";
            var dataList = CSVUtils.ReadCSV<HeroConfigData>(path);

            foreach (var item in dataList)
            {
                heroConfigData[item.Id] = item;
                selectableHeroes.Add(item.Id);
            }
        }

        public HeroConfigData GetHeroConfigData(int heroId)
        {
            if (!heroConfigData.ContainsKey(heroId))
            {
                return null;
            }

            return heroConfigData[heroId];
        }

        public int GetRandomHeroId()
        {
            return selectableHeroes[Random.Range(0, selectableHeroes.Count)];
        }

        public HeroData GetRandomHeroData()
        {
            return GetHeroData(GetRandomHeroId());
        }

        public List<int> GetRandomHeroesId(int count)
        {
            if (count > selectableHeroes.Count)
            {
                Debug.LogError("请求数量大于已有英雄数量");
                return null;
            }
            
            List<int> copy = new List<int>(selectableHeroes);
            List<int> result = new List<int>();

            for (int i = 0; i < count; i++)
            {
                int index = Random.Range(0, copy.Count);
                result.Add(copy[index]);
                copy.RemoveAt(index); // 确保不重复
            }

            return result;
        }

        public List<HeroData> GetRandomHeroesData(int count)
        {
            var result = GetRandomHeroesId(count);
            if (result == null)
            {
                return new List<HeroData>();
            }
            
            var heroes = new List<HeroData>();
            foreach (var id in result)
            {
                heroes.Add(GetHeroData(id));
            }
            
            return heroes;
        }

        public HeroData GetHeroData(int id)
        {
            var configData = GetHeroConfigData(id);

            return new HeroData()
            {
                id = configData.Id,
                name = configData.Name,
                description = configData.Description,
                isHide = true,
                kickPower = configData.KickPower,
                jumpPower = configData.JumpPower
            };
        }
    }
}