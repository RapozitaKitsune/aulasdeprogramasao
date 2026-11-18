using System;
using UnityEngine;

public class funçao : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        // função: executa uma seção do códico quando é chamada ou "invocada"
        // beneficio: permite reutilizar um código sem precisar escrevê-lo novamente
        // funções não podem acessar variáveis em outra função
        // argumento = é a informação passada de uma função para outra
        // parâmetros = o que uma fun~ção precisa para ser invocada
        string Nome = "Shaolin Matador de Porco";
        int Idade = 67;
        Debug.Log("Start executou");

        Aniversario(Nome, Idade);
        Beep(8);

    }

    static void Aniversario(string Aniversariante, int Aninhos)
    {
        Debug.Log("Feliz aniversário de " + Aninhos + " anos, " + Aniversariante);
        Debug.Log("Parabéns para você!");
        Debug.Log("Nessa data querida!");
        Debug.Log("Muitas felicidades!");
        Debug.Log("Muitos anos de vida!");
    }
    
    static void Beep(int times)
    {
        for(int i = 0; i < times; i++)
        {
         Debug.Log("Seu computador fez beep! :D");
        }
  
    }
}  