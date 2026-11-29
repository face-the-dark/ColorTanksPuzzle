using System;
using System.Collections.Generic;
using _Game.Code.Bonuses;
using _Game.Code.Configurations.Difficulty;
using VContainer;

namespace _Game.Code.PersistenceProgress
{
    public class PlayerDataService : IPlayerDataService
    {
        private readonly IPlayerRepository _playerRepository;

        private readonly PlayerData _previousPlayerData;
        
        private PlayerData _currentPlayerData;

        [Inject]
        public PlayerDataService(IPlayerRepository playerRepository)
        {
            _playerRepository = playerRepository ?? throw new ArgumentNullException(nameof(playerRepository));

            _previousPlayerData = playerRepository.LoadPlayerData();
            _currentPlayerData = _previousPlayerData.Clone();
        }

        public event Action<int> MoneyChanged;
        public event Action<Bonus, int> BonusCountChanged;

        public void Initialize()
        {
            MoneyChanged?.Invoke(_currentPlayerData.Money);
            
            foreach (Bonus bonus in Enum.GetValues(typeof(Bonus)))
            {
                BonusCount bonusCount = GetBonusCount(bonus);
                
                if (bonusCount == null)
                {
                    bonusCount = new BonusCount(bonus, 0);
                    _currentPlayerData.BonusesCounts.Add(bonusCount);
                }

                BonusCountChanged?.Invoke(bonus, bonusCount.Value);
            }
        }

        public void IncreaseMoney(int amount)
        {
            if (amount <= 0)
                throw new InvalidOperationException();

            _currentPlayerData.Money += amount;

            MoneyChanged?.Invoke(_currentPlayerData.Money);
        }

        public bool TryDeductMoney(int amount)
        {
            if (amount > 0 && amount <= _currentPlayerData.Money)
            {
                _currentPlayerData.Money -= amount;

                MoneyChanged?.Invoke(_currentPlayerData.Money);

                return true;
            }

            return false;
        }

        public void IncreaseBonusCount(Bonus bonus, int count)
        {
            BonusCount bonusCount = GetBonusCount(bonus);

            if (bonusCount == null)
                throw new InvalidOperationException();

            bonusCount.Value += count;

            BonusCountChanged?.Invoke(bonus, bonusCount.Value);
        }

        public void DecreaseBonusCount(Bonus bonus, int count)
        {
            BonusCount bonusCount = GetBonusCount(bonus);

            if (bonusCount == null)
                throw new InvalidOperationException();

            bonusCount.Value -= count;

            BonusCountChanged?.Invoke(bonus, bonusCount.Value);
        }

        public bool IsEnoughBonusCount(Bonus bonus)
        {
            BonusCount bonusCount = GetBonusCount(bonus);

            if (bonusCount == null)
                return false;

            return bonusCount.Value > 0;
        }

        public void MarkLevelPassed(int levelId, DifficultyMode difficulty)
        {
            PassedLevel level = GetOrFindPassedLevel(levelId);

            level.PassedDifficulties.Add(difficulty);

            SavePlayerData();
        }

        public bool IsLevelPassed(int levelId)
        {
            return _currentPlayerData.PassedLevels.Find
            (x =>
                x.Id == levelId
                && x.PassedDifficulties.Contains(DifficultyMode.Easy)
                && x.PassedDifficulties.Contains(DifficultyMode.Normal)
                && x.PassedDifficulties.Contains(DifficultyMode.Hard)
            ) != null;
        }

        public bool IsDifficultyPassed(int levelId, DifficultyMode difficultyMode)
        {
            List<PassedLevel> passedLevels = _currentPlayerData.PassedLevels;
            
            if  (passedLevels == null || passedLevels.Count == 0)
                return false;

            PassedLevel passedLevel = passedLevels.Find(x => x.Id == levelId);
            
            if (passedLevel == null) 
                return false;


            List<DifficultyMode> passedDifficulties = passedLevel.PassedDifficulties;
            
            if (passedDifficulties == null || passedDifficulties.Count == 0)
                return false;
            
            return passedDifficulties.Contains(difficultyMode);
        }

        public void Reset()
        {
            _currentPlayerData = _previousPlayerData.Clone();
            
            MoneyChanged?.Invoke(_currentPlayerData.Money);
            
            foreach (Bonus bonus in Enum.GetValues(typeof(Bonus)))
                BonusCountChanged?.Invoke(bonus, GetBonusCount(bonus).Value);
        }

        private PassedLevel GetOrFindPassedLevel(int levelId)
        {
            PassedLevel level = _currentPlayerData.PassedLevels.Find(x => x.Id == levelId);

            if (level == null)
            {
                level = new PassedLevel
                {
                    Id = levelId
                };
                _currentPlayerData.PassedLevels.Add(level);
            }

            return level;
        }

        private BonusCount GetBonusCount(Bonus bonus)
        {
            List<BonusCount> bonusesCounts = _currentPlayerData.BonusesCounts;

            return bonusesCounts.Find(x => x.Bonus == bonus);
        }

        private void SavePlayerData() =>
            _playerRepository.SavePlayerData(_currentPlayerData);
    }
}