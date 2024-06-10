using System.Collections;
using System.Collections.Generic;
using UnityEngine;


namespace Game
{
    
    public class Player
    {
        public string name;
        public int hp;
        public int atk;
        public int spd;
    }

    public class Enemy
    {
        public int name;
        public int hp;
        public int atk;
        public int spd;
    }

    public class Items
    {
        public int HelpItems;
        public int AttackItems;
    }


    public static class HelpItems
    {

    }

    public static class AttackItems
    {

    }
}

public class GameManager : MonoBehaviour
{
    protected float xMin, xMax, yMin, yMax;

    protected virtual void Start()
    {
        // カメラの境界を取得
        Camera cam = Camera.main;
        Vector3 bottomLeft = cam.ViewportToWorldPoint(new Vector3(0, 0, cam.nearClipPlane));
        Vector3 topRight = cam.ViewportToWorldPoint(new Vector3(1, 1, cam.nearClipPlane));

        xMin = bottomLeft.x;
        xMax = topRight.x;
        yMin = bottomLeft.y;
        yMax = topRight.y;
    }

    protected virtual void Update()
    {
        Vector3 position = transform.position;

        // オブジェクトが画面外に出たかどうかをチェック
        if (position.x < xMin || position.x > xMax || position.y < yMin || position.y > yMax)
        {
            Destroy(gameObject);
        }
    }
}
