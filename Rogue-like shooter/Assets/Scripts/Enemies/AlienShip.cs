
using System.Collections;
using UnityEngine;


public class AlienShip : EnemyBase
{
    [SerializeField] float distanceFromCorePatrol = 10f;
    [SerializeField] Transform patrolCorePoint;
    [SerializeField] Transform shootPoint;
    [SerializeField] int bombsDropped = 3;
    bool isFighting = false;

    private void Update()
    {
        if (isFighting)
            Patrol();
        else
            Approach();
    }
    void Approach()
    {
        float step = speed * Time.deltaTime;
        transform.position = Vector2.MoveTowards(transform.position, patrolCorePoint.position, step);
        if (Vector2.Distance(transform.position, patrolCorePoint.position) < 0.2f)
        {
            isFighting = true;
            StartCoroutine(DropBombsRoutine());
        }
    }
    void Patrol()
    {
        rb.velocity = new Vector2(transform.localScale.x * speed, rb.velocity.y);
        if ((transform.position.x - patrolCorePoint.transform.position.x) < -distanceFromCorePatrol)
            transform.localScale = new Vector3(1, 1, 1);
        else if ((transform.position.x - patrolCorePoint.transform.position.x) > distanceFromCorePatrol)
            transform.localScale = new Vector3(-1, 1, 1);
    }

    IEnumerator DropBombsRoutine()
    {
        while (true)
        {
            float timeBetweenAttacks = Random.Range(2.5f, 4f);
            for (int i = 0; i < bombsDropped; i++)
            {
                Transform bombTransform = Instantiate(projectilePrefab, shootPoint.position, Quaternion.identity);
                Bullet bomb = bombTransform.GetComponent<Bullet>();
                bomb.SetDirection(270);
                yield return new WaitForSeconds(0.25f);
            }
            yield return new WaitForSeconds(timeBetweenAttacks);
        }
    }


}
