using UnityEngine;

public class funçao : MonoBehaviour
{
    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        string Nome = "Bro";
        int Idade = 21;
        Aniversario(Nome, Idade);
        
    }

    static void Aniversario(string Nome, int Idade)
    {
        Debug.Log("Feliz aniversário de " + Idade + " anos, " + Nome);
        Debug.Log("Parabéns para você!");
        Debug.Log("Nessa data querida");
        Debug.Log("Muitas felicidades");
        Debug.Log("Muitos anos de vida");
    }
}
