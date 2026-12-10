using UnityEngine;
using UnityEngine.AI;

public class EnemyAI : MonoBehaviour
{ 
    public NavMeshAgent agent;

    public Transform player;

    public LayerMask WhatIsGround, WhatIsPlayer;

    public float health;

    public bool isHunter;

    //Patrol
    public Vector3 walkpoint;
    bool walkPointSet;
    public float walkPointRange;

    //Attack
    public float timeBetweenAttacks;
    bool alreadyAttacked;
    public GameObject projectile;

    //Melee attack
    public float meleeRange = 2f;
    public int meleeDamage = 20;
    public float meleeCooldown = 1f;

    public float knockbackForce = 8f;
    public float knockbackUpwardForce = 2f;

    private float nextMeleeAttack;

    //State
    public float sightRange, attackRange;
    public bool playerInSightRange, playerInAttackRange;


    private void Awake()
    {
        agent = GetComponent<NavMeshAgent>();
    }

    private void Update()
    {
        // Hunter AI: Always track the player
        if (isHunter)
        {
            float distanceToPlayer = Vector3.Distance(
                transform.position,
                player.position
            );

            if (distanceToPlayer <= meleeRange)
            {
                HunterAttack();
            }
            else
            {
                ChasePlayer();
            }

            return;
        }

        // Walker AI: Use normal sight and attack ranges
        playerInSightRange = Physics.CheckSphere(
            transform.position,
            sightRange,
            WhatIsPlayer
        );

        playerInAttackRange = Physics.CheckSphere(
            transform.position,
            attackRange,
            WhatIsPlayer
        );

        if (!playerInSightRange && !playerInAttackRange)
            Patroling();

        if (playerInSightRange && !playerInAttackRange)
            ChasePlayer();

        if (playerInSightRange && playerInAttackRange)
            AttackPlayer();
    }

    private void Patroling()
    {
        if (!walkPointSet) SearchWalkPoint();

        if (walkPointSet)
            agent.SetDestination(walkpoint);

        Vector3 distanceToWalkPoint = transform.position - walkpoint;

        //Walkpoint reached
        if (distanceToWalkPoint.magnitude < 1f)
            walkPointSet = false;
    }

    private void SearchWalkPoint()
    {
        //Calculate random point in range
        float randomZ = Random.Range(-walkPointRange, walkPointRange);
        float randomX = Random.Range(-walkPointRange, walkPointRange);

        walkpoint = new Vector3(transform.position.x + randomX, transform.position.y, transform.position.z + randomZ);

        if (Physics.Raycast(walkpoint, -transform.up, 2f, WhatIsGround))
            walkPointSet = true;
    }

    private void ChasePlayer()
    {
        agent.isStopped = false;
        agent.SetDestination(player.position);
    }

    private void AttackPlayer()
    {
        // Make sure enemy doesn't move
        agent.SetDestination(transform.position);

        // Face the player
        transform.LookAt(player);

        if (!alreadyAttacked)
        {
            // Spawn projectile in front of enemy
            Vector3 spawnPosition = transform.position
                                  + transform.forward * 1.5f
                                  + transform.up * 0.5f;

            GameObject bullet = Instantiate(
                projectile,
                spawnPosition,
                Quaternion.identity
            );

            // Get projectile Rigidbody
            Rigidbody rb = bullet.GetComponent<Rigidbody>();

            // Prevent projectile from colliding with enemy
            Collider[] enemyColliders = GetComponentsInChildren<Collider>();
            Collider[] bulletColliders = bullet.GetComponentsInChildren<Collider>();

            foreach (Collider enemyCol in enemyColliders)
            {
                foreach (Collider bulletCol in bulletColliders)
                {
                    Physics.IgnoreCollision(enemyCol, bulletCol);
                }
            }

            // Launch projectile
            rb.AddForce(transform.forward * 32f, ForceMode.Impulse);
            rb.AddForce(transform.up * 8f, ForceMode.Impulse);

            alreadyAttacked = true;
            Invoke(nameof(ResetAttack), timeBetweenAttacks);
        }
    }

    private void ResetAttack()
    {
        alreadyAttacked = false;
    }

    public void TakeDamage(int damage)
    {
        health -= damage;

        if (health <= 0) Invoke(nameof(DestroyEnemy), .5f);
    }

    private void DestroyEnemy()
    {
        Destroy(gameObject);
    }

    private void OnDrawGizmosSelected()
    {
        Gizmos.color = Color.red;
        Gizmos.DrawWireSphere(transform.position, attackRange);
        Gizmos.color = Color.yellow;
        Gizmos.DrawWireSphere(transform.position, sightRange);
    }

    private void HunterAttack()
    {
        agent.isStopped = true;

        // Face the player
        Vector3 direction = player.position - transform.position;
        direction.y = 0f;

        if (direction != Vector3.zero)
            transform.rotation = Quaternion.LookRotation(direction);

        if (Time.time >= nextMeleeAttack)
        {
            Health playerHealth = player.GetComponentInParent<Health>();

            if (playerHealth == null)
                playerHealth = player.GetComponentInChildren<Health>();

            if (playerHealth != null)
            {
                playerHealth.TakeDamage(meleeDamage);

                // Find the PlayerMovement script
                PlayerMovement playerMovement =
                    player.GetComponentInParent<PlayerMovement>();

                if (playerMovement == null)
                    playerMovement =
                        player.GetComponentInChildren<PlayerMovement>();

                if (playerMovement != null)
                {
                    Vector3 knockbackDirection =
                        player.position - transform.position;

                    playerMovement.ApplyKnockback(
                        knockbackDirection,
                        knockbackForce,
                        knockbackUpwardForce
                    );

                    Debug.Log("HUNTER KNOCKBACK SUCCESSFUL!");
                }
                else
                {
                    Debug.LogWarning("PlayerMovement component not found!");
                }
            }

            nextMeleeAttack = Time.time + meleeCooldown;
        }
    }


}