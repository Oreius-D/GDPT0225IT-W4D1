using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Enemy
{
    [SerializeField] private string nome;
    [SerializeField] private int hp;

    public Enemy() { }

    public Enemy(string nome, int hp) { setNome(nome); setHp(hp); }

    public string getNome() => this.nome;
    public int getHp() => this.hp;

    public void setNome(string nome) => this.nome = nome;
    public void setHp(int hp) => this.hp = hp;

}
