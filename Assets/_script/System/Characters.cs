using UnityEngine;

namespace Characters
{
    public class Player
    {
        public int HP { get; private set; }
        public int Attack { get; private set; }
        public float moveSpeed { get; private set; }
        public int jumpPower { get; private set; }

        public Player(int startHp = 10, int startAtk = 1, float startSpd = 1.0f, int startJumpPower = 5)
        {
            HP = startHp;
            Attack = startAtk;
            moveSpeed = startSpd;
            jumpPower = startJumpPower;
        }

        public void ChangeDashSpeed(float Dspd)
        {
            moveSpeed *= Dspd;
        }

        public void ChangeNormalSpeed(float Nspd)
        {
            moveSpeed /= Nspd;
        }

        public void HealPlayer(int Heal)
        {
            HP += Heal;
            if (HP >= 10)
            {
                HP = 10;
            }
        }

        public void TakeDamage(int damage)
        {
            HP -= damage;
            if (HP < 0) HP = 0;

            Debug.Log($"プレイヤーは{damage}ダメージを受けた (残りHP{HP})");
        }
        public bool IsDead => HP <= 0;
    }
    public enum EnemyType
    {
        Enemy_01,
        Enemy_02,
        Boss
    }

    public class EnemyStatus
    {
        public string Name { get; private set; }
        public int MaxHp { get; private set; }
        public int HP { get; private set; }
        public int Attack { get; private set; }
        public int moveSpeed { get; private set; }
        public EnemyType Type { get; private set; }

        public EnemyStatus(
            string name = "Enemy",
            int hp = 10,
            int attack = 10,
            int speed = 10,
            EnemyType type = EnemyType.Enemy_01) //仮のステータス
        {
            Name = name;
            HP = hp;
            MaxHp = hp;
            Attack = attack;
            moveSpeed = speed;
            Type = type;
        }

        public void TakeDamage(int damage)
        {
            HP -= damage;
            if (HP < 0) HP = 0;

            Debug.Log($"{Name} は {damage} ダメージを受けた（残HP: {HP}）");
        }

        public bool IsDead => HP <= 0;
    }
}


