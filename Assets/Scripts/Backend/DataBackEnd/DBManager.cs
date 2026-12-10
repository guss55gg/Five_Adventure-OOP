using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public static class DBManager
{

    public static string username;
    public static int star;
    public static int dimond = 100;
    public static int crystal = 150;
    public static int gold = 50;
    public static int levels;

    public static Player currentPlayer;

    public static float exp; //เลขตรงๆ แต่ไม่ควรปรับเองเลย ใช้AddExpเอา
    public static float expCap;

    public static bool LoggedIn {  get { return username != null; } }  

    public static void LogOut()
    {
        username = null;
    }

    public static void PlayerSpawn()
    { 
        levels = 1;
        exp = 0;
        expCap = defaultExpCap;
    }

    public static void AddExp(float value)
    {
        exp += value;
        if(exp > expCap) 
        {
            UpdateExpCap();
            levels++;
            exp = 0;
        }
    }

    private const float defaultExpCap = 100f;
    private static float expCapMultiplier = 1.5f;
    public static float LevelPercentage //อันนี้ได้เปอร์
    {
        get
        {
            // แปลงให้เป็น float เพราะมันต้องหารติดทศนิยม
            if (exp == 0 || expCap == 0) return 0f;
            return (float)exp / (float)expCap;
        }
    }
    private static void UpdateExpCap()
    {
        expCap = defaultExpCap * expCapMultiplier; //สูตรบ้านๆ เวลคูณแม็กจะได้เลขแบบ Linear สูตรง่ายแต่คนเล่นจะเวลยาก ต้องไปสึกษาสูตรพวกเกมRPGตีมอนเก็บเวล บลาๆ
    }

}
