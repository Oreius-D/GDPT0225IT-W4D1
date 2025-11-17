using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

[Serializable]
public class Player
{
    [SerializeField] private string nome;
    [SerializeField] private int punteggio;

    public Player() { }

    public Player(string nome, int punteggio) { setNome(nome); setPunteggio(punteggio); }

    public string getNome() => this.nome;
    public int getPunteggio() => this.punteggio;

    public void setNome(string nome) => this.nome = nome;
    public void setPunteggio(int punteggio) => this.punteggio = punteggio;

    public void IncrementaPunteggio(int punti) => Mathf.Max(0, this.punteggio += punti);

    public bool IsVincitore() => this.punteggio == 100;

    public void AttaccaNemico(Enemy nemico, int danni)
    {
        Debug.Log("L'eroe " + nome + "attacca " + nemico.getNome());
        Debug.Log("L'eroe " + nome + "infligge " + danni + "danni");
        nemico.setHp(Math.Max(0, nemico.getHp() - danni));

        Debug.Log("Il nemico ha " + nemico.getHp() + " punti ferita rimasti");

        IncrementaPunteggio(danni);
    }

}
