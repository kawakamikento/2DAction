using UnityEngine;

namespace Characters
{
    public class Player
    {
        public int HP;
        public int Attack;
        public float moveSpeed;
        public int jumpPower;

        public Player(int startHp = 10, int startAtk = 1, float startSpd = 1.0f, int startJumpPower = 5)
        {
            HP = startHp;
            Attack = startAtk;
            moveSpeed = startSpd;
            jumpPower = startJumpPower;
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
        public string Name;
        public int HP;
        public int Attack;
        public int moveSpeed;
        public EnemyType Type;

        public EnemyStatus(
            string name = "Enemy",
            int hp = 50,
            int attack = 10,
            int speed = 2,
            EnemyType type = EnemyType.Enemy_01)
        {
            Name = name;
            HP = hp;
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


