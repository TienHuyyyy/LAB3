using UnityEngine;

public class DamageTester : MonoBehaviour
{
    public PlayerHealth player;
    void Update()
    {
        if (Input.GetKeyDown(KeyCode.H))
            player.TakeDamage(20);
    }
}
