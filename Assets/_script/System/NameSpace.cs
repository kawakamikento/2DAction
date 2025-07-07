using System.Collections;
using System.Collections.Generic;
using NUnit.Framework.Constraints;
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
        public int Speed;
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
            Speed = speed;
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

public enum ItemCategory
{
    Help,
    Attack
}

public enum ItemId
{
    // Help
    Heal,
    Invincible,
    AutoShot,

    // Attack
    Bomb,
    Tornado,
    Thunder
}


public static class ItemUtility
{
    public static ItemCategory GetCategory(ItemId itemId)
    {
        return itemId switch
        {
            ItemId.Heal or ItemId.Invincible or ItemId.AutoShot => ItemCategory.Help,
            ItemId.Bomb or ItemId.Tornado or ItemId.Thunder => ItemCategory.Attack,
            _ => throw new System.ArgumentOutOfRangeException(nameof(itemId), $"未定義のアイテムID: {itemId}")
        };
    }

    public static string GetDisplayName(ItemId itemId)
    {
        return itemId switch
        {
            ItemId.Heal => "回復薬",
            ItemId.Invincible => "無敵化",
            ItemId.AutoShot => "自動攻撃",
            ItemId.Bomb => "爆弾",
            ItemId.Tornado => "竜巻",
            ItemId.Thunder => "雷撃",
            _ => "不明なアイテム"
        };
    }
}


