using System;
using _Game.Code.Players;
using _Game.Code.Spawners;
using VContainer;

namespace _Game.Code.Bonuses
{
    public class ExpansionBonus : IBonus
    {
        private const int MaxCellsCount = 10;
        
        private readonly WaitingAreaCellSpawner _waitingAreaCellSpawner;
        private readonly TankDispatcher _tankDispatcher;

        [Inject]
        public ExpansionBonus(WaitingAreaCellSpawner waitingAreaCellSpawner, TankDispatcher tankDispatcher)
        {
            _waitingAreaCellSpawner =
                waitingAreaCellSpawner ?? throw new ArgumentNullException(nameof(waitingAreaCellSpawner));

            _tankDispatcher = tankDispatcher ?? throw new ArgumentNullException(nameof(tankDispatcher));
        }

        public event Action<IBonus> Activated;
        
        public Bonus Bonus => Bonus.Expansion;
        public bool CanActivate => _tankDispatcher.CurrentTanksCountOnSpline < MaxCellsCount;

        public void Activate()
        {
            _waitingAreaCellSpawner.AddCell();
            _tankDispatcher.IncreaseMaxCellsCount();
            
            Activated?.Invoke(this);
        }
    }
}