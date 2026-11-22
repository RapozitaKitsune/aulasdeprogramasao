using Unity.Mathematics;
using UnityEngine;

public class funçãocomstruct : MonoBehaviour
{
    public enum CharRaces 
    {
        elf,
        human,
        tiefling, 
        halfelf,
       githyanki
    
    }

    public enum CharClass { bard, warlock, fighter, sorcerer, druid, rogue, ranger }

    public struct Charactersheet
    {
        public string name;
        public float life;
        public int strenght;
        public int level;
        public float mana;
        public CharClass Cclass;
        public CharRaces race;


    }

    public struct InventarioItem
    {
        public string name;
        public float weight;
        public float price;
        public float used;
        public float resaleprice;

    }

    Charactersheet Initializecharacter(string name, int st, int lvl, float HP, CharRaces race, CharClass charClass)
    {
        Charactersheet result = new Charactersheet();
        result.name = name;
        result.strenght = st;
        result.level = lvl;
        result.life = HP;
        result.race = race;
        result.Cclass = charClass;

        return result;
    }
    void Start()
    {
        Charactersheet Kallista = new Charactersheet();
        Kallista.name = "Kallista";
        Kallista.race = CharRaces.tiefling;
        Kallista.Cclass = CharClass.bard;
        Kallista.strenght = 12;
        Kallista.level = 17;
        Kallista.life = 172.0f;

        Debug.Log("Ficha da Kallista, struct version: " + Kallista.name + " raça: " + Kallista.race + " Classe: " + Kallista.Cclass);

        Charactersheet Alice = Initializecharacter("Alice", 10, 20, 72.0f, CharRaces.elf, CharClass.sorcerer);
        Debug.Log("Ficha da Alice, função version: " + Alice.name + " força " +  Alice.strenght + " nivel " + Alice.level + " raça " + Alice.race + " classe" + Alice.Cclass);

        float dano = UnityEngine.Random.Range(1.0f, 20.0f);
        float Alicefull = Alice.life;
        Alice.life -= dano;
        float Alicepostdmg = Alice.life;
        Debug.Log($"{Alice.name} tomou {dano:F2} de dano, agora ela está com {Alicepostdmg:F2} de vida");
        // atribuição de personagem usando só struct


        InventarioItem[] Estoque = new InventarioItem[8];
        Estoque[0] = new InventarioItem { name = "Adaga Enferrujada", weight = 0.8f, price = 8.5f, used = 65.0f };
        Estoque[1] = new InventarioItem { name = "Espada Longa de Aço", weight = 3.2f, price = 45.0f, used = 10.0f };
        Estoque[2] = new InventarioItem { name = "Escudo de Carvalho Reforçado", price = 30.0f, weight = 5.5f, used= 25.0f};
        Estoque[3] = new InventarioItem { name = "Arco Longo de Teixo", price = 55.0f, weight = 1.5f, used = 15.0f };
        Estoque[4] = new InventarioItem { name = "Poção de Cura Menor", weight = 0.3f, price = 20.0f, used = 0f };
        Estoque[5] = new InventarioItem { name = "Elmo de ferro amassado", weight = 2.4f, price = 18.0f, used = 50.0f };
        Estoque[6] = new InventarioItem { name = "Cajado de Aprendiz", price = 60.0f, weight = 1.8f, used = 5.0f };
        Estoque[7] = new InventarioItem { name = "Botas de Couro Gasto", price = 12.5f, weight = 1.1f, used = 40.0f };
        
        for(int E = 0; E < Estoque.Length; E++)
        {
            Estoque[E] = Desconto(Estoque[E]);
            Debug.Log(Estoque[E].name + " custa " + Estoque[E].resaleprice + " Com Desconto de " + Estoque[E].used +"%");
        }
    }
    InventarioItem Desconto(InventarioItem Estoque)
    {
        float Promocao = Estoque.price * (1 - Estoque.used / 100);
        Estoque.resaleprice = Promocao;
        return Estoque;
    }

}

