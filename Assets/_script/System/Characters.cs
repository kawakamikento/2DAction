using UnityEngine;

namespace Characters
{
    public class Player
    {
        // ===== プロパティ =====
        [Header("ステータス")]
        public int HP { get; private set; }
        public int Attack { get; private set; }
        
        [Header("移動パラメータ")]
        public float moveSpeed { get; private set; }
        public int jumpPower { get; private set; }
        
        [Header("状態")]
        public bool IsDead => HP <= 0;

        // ===== 定数 =====
        private const int MAX_HP = 10;

        // ===== コンストラクタ =====
        public Player(int startHp, int startAtk, float startSpd, int startJumpPower)
        {
            HP = startHp;
            Attack = startAtk;
            moveSpeed = startSpd;
            jumpPower = startJumpPower;
        }

        // ===== スピード変更メソッド =====
        public void ChangeDashSpeed(float DSpeed) => moveSpeed *= DSpeed;
        public void ChangeNormalSpeed(float NSpeed) => moveSpeed /= NSpeed;

        // ===== HP管理メソッド =====
        public void HealPlayer(int Heal)
        {
            HP = Mathf.Min(HP + Heal, MAX_HP);
        }

        public void TakeDamage(int damage)
        {
            HP = Mathf.Max(0, HP - damage);
            Debug.Log($"プレイヤーは{damage}ダメージを受けた (残りHP{HP})");
        }
    }

    // ===== 敵タイプ定義 =====
    public enum EnemyType
    {
        Enemy_01,
        Enemy_02,
        Boss
    }

    public class EnemyStatus
    {
        // ===== プロパティ =====
        [Header("基本情報")]
        public string Name { get; private set; }
        public EnemyType Type { get; private set; }
        
        [Header("HPステータス")]
        public int MaxHp { get; private set; }
        public int HP { get; private set; }
        
        [Header("戦闘ステータス")]
        public int Attack { get; private set; }
        
        [Header("移動パラメータ")]
        public float moveSpeed { get; private set; }
        public float defaultSpeed { get; private set; }
        
        [Header("状態")]
        public bool IsDead => HP <= 0;

        // ===== コンストラクタ =====
        public EnemyStatus(string name, int hp, int attack, int speed, EnemyType type)
        {
            Name = name;
            HP = hp;
            MaxHp = hp;
            Attack = attack;
            moveSpeed = speed;
            defaultSpeed = speed;
            Type = type;
        }

        // ===== HP管理メソッド =====
        public void TakeDamage(int damage)
        {
            HP = Mathf.Max(0, HP - damage);
            Debug.Log($"{Name} は {damage} ダメージを受けた（残HP: {HP}）");
        }

        // ===== スピード変更メソッド =====
        public void ChangeDashSpeed(float DSpeed) => moveSpeed *= DSpeed;
        public void ChangeNormalSpeed(float NSpeed) => moveSpeed /= NSpeed;
        public void ChangeDefaultSpeed() => moveSpeed = defaultSpeed;
        public void ChangeFireSpeed() => moveSpeed = 0f;
    }
}