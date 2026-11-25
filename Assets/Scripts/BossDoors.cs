using System;
using UnityEngine;

public class BossDoors : MonoBehaviour
{
    private Animator animator;
    private Collider2D collider;

    void Start()
    {
        animator = GetComponent<Animator>();
        collider = GetComponent<Collider2D>();
        
        StartBoss.OnCombatStart += CloseDoor;
        BossController.OnBossDefeated += OpenDoor;
    }

    void CloseDoor()
    {
        animator.SetBool("CloseDoor", true);
        collider.enabled = true;
    }

    void OpenDoor()
    {
        animator.SetBool("CloseDoor", false);
        collider.enabled = false;
    }

    private void OnDisable()
    {
        StartBoss.OnCombatStart -= CloseDoor;
        BossController.OnBossDefeated -= OpenDoor;
    }
}
