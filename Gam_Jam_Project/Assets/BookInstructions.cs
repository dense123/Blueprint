using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class BookInstructions : Interactable
{
    protected override void Interact()
    {
        base.Interact();
        GameManager.instance.Menu.PauseMenuActivate(true);
        GameManager.instance.Menu.OpenInstructions();
        GameManager.instance.PLAYER.GetComponent<PlayerInteraction>().deselectMethod();
    }
}
