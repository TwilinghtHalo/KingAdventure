using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IgnorePlayerCollision : MonoBehaviour
{
    private void Start()
    {
        var player = PlayerControl.Instance;
        if (player == null)
        {
            return;
        }

        var playerColliders = player.GetComponents<Collider2D>();
        if(playerColliders.Length==0)
        {
            return;
        }
        foreach(var mine in GetComponents<Collider2D>())
        {
            if(mine.isTrigger)
            {
                continue;
            }
            foreach(var theirs in playerColliders)
            {
                Physics2D.IgnoreCollision(theirs, mine, true);
            }
        }
    }
}
