
using UnityEngine;

public class GameHUD : MonoBehaviour
{
    public int health = 100;
    public int ammo = 30;

    void OnGUI()
    {
        GUI.color = Color.white;

        GUI.Label(
            new Rect(20, 20, 200, 40),
            "HEALTH: " + health
        );

        GUI.Label(
            new Rect(20, 55, 200, 40),
            "AMMO: " + ammo + "/30"
        );

        float cx = Screen.width / 2;
        float cy = Screen.height / 2;

        GUI.Label(
            new Rect(cx - 10, cy - 20, 40, 40),
            "+"
        );
    }
}
