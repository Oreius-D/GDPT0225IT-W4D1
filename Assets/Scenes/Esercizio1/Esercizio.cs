using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Esercizio : MonoBehaviour
{
    [SerializeField] Player hero;
    [SerializeField] Enemy enemy;

    // Start is called before the first frame update
    void Start()
    {
        
    }

    // Update is called once per frame
    void Update()
    {
        while (!hero.IsVincitore() && enemy.getHp() > 0) 
        {
            hero.AttaccaNemico(enemy, 5);
        }

        Debug.Log("Fine");
        enabled = false;
        return;
    }
}
