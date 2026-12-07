using System;
using System.Collections.Generic;

namespace Ayakashi
{
    public enum BattleCommand { Attack, Talisman, Guard, Charge }
    public enum BattleOutcome { InProgress, Victory, Defeat }

    public sealed class BattleFighter
    {
        public string Name { get; }
        public int MaxHp { get; }
        public int Hp { get; private set; }
        public int AttackPower { get; }
        public IReadOnlyList<BattleCommand> Commands { get; }

        public BattleFighter(string name, int maxHp, int attackPower, params BattleCommand[] commands)
        {
            if (maxHp <= 0)
                throw new ArgumentOutOfRangeException(nameof(maxHp));
            if (attackPower <= 0)
                throw new ArgumentOutOfRangeException(nameof(attackPower));

            Name = name;
            MaxHp = maxHp;
            Hp = maxHp;
            AttackPower = attackPower;
            Commands = Array.AsReadOnly((BattleCommand[])commands.Clone());
        }

        internal int TakeDamage(int damage)
        {
            int appliedDamage = Math.Min(Hp, damage);
            Hp -= appliedDamage;
            return appliedDamage;
        }
    }

    public sealed class Battle
    {
        public BattleFighter Player { get; }
        public BattleFighter Enemy { get; }
        public BattleOutcome Outcome { get; private set; }

        public Battle(BattleFighter player, BattleFighter enemy)
        {
            Player = player;
            Enemy = enemy;
        }

        public bool CanUse(BattleCommand command)
        {
            if (Outcome != BattleOutcome.InProgress || command != BattleCommand.Attack)
                return false;

            foreach (BattleCommand available in Player.Commands)
            {
                if (available == command)
                    return true;
            }

            return false;
        }

        public bool TryUse(BattleCommand command, out int damageToEnemy, out int damageToPlayer)
        {
            damageToEnemy = 0;
            damageToPlayer = 0;
            if (!CanUse(command))
                return false;

            damageToEnemy = Enemy.TakeDamage(Player.AttackPower);
            if (Enemy.Hp == 0)
            {
                Outcome = BattleOutcome.Victory;
                return true;
            }

            damageToPlayer = Player.TakeDamage(Enemy.AttackPower);
            if (Player.Hp == 0)
                Outcome = BattleOutcome.Defeat;

            return true;
        }
    }
}
