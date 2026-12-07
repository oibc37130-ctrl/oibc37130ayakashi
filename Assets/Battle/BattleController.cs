using UnityEngine;
using UnityEngine.Events;

namespace Ayakashi
{
    public sealed class BattleController : MonoBehaviour
    {
        [SerializeField, Min(1)] private int playerMaxHp = 100;
        [SerializeField, Min(1)] private int playerAttackPower = 30;
        [SerializeField, Min(1)] private int enemyMaxHp = 100;
        [SerializeField, Min(1)] private int enemyAttackPower = 15;

        [SerializeField] private UnityEvent<string> onPlayerHpChanged = new();
        [SerializeField] private UnityEvent<string> onEnemyHpChanged = new();
        [SerializeField] private UnityEvent onVictory = new();
        [SerializeField] private UnityEvent onDefeat = new();

        private Battle battle;

        private void Start()
        {
            battle = new Battle(
                new BattleFighter("味方", playerMaxHp, playerAttackPower, BattleCommand.Attack,
                    BattleCommand.Talisman, BattleCommand.Guard, BattleCommand.Charge),
                new BattleFighter("敵", enemyMaxHp, enemyAttackPower, BattleCommand.Attack));

            PublishHp();
        }

        public void Attack()
        {
            if (battle == null || !battle.TryUse(BattleCommand.Attack, out _, out _))
                return;

            PublishHp();

            if (battle.Outcome == BattleOutcome.Victory)
                onVictory.Invoke();
            else if (battle.Outcome == BattleOutcome.Defeat)
                onDefeat.Invoke();
        }

        private void PublishHp()
        {
            onPlayerHpChanged.Invoke($"{battle.Player.Hp}/{battle.Player.MaxHp}");
            onEnemyHpChanged.Invoke($"{battle.Enemy.Hp}/{battle.Enemy.MaxHp}");
        }
    }
}
