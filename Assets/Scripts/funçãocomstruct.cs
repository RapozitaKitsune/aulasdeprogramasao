using UnityEngine;

public class funçãocomstruct : MonoBehaviour
{
    public enum CharRaces 
    {
        elf;
        human;
        tiefling; 
        halfelf;
       gnome
    
    }

    public enum CharClass { bard, warlock, fighter, }

    public struct InventarioItem
    {
        public string name;
        public float weight;
        public float price;
        public float used;
        public float resaleprice;

    }
    void Start()
    {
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
