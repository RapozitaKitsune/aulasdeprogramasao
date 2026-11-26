using UnityEngine;

public class revisãoprovafinal : MonoBehaviour
{                                                      
    public struct segundamao
    {
        public string name;
        public float price;
        public float weight;
        public float wear;
        public float resaleprice;
    }
    segundamao Desconto(segundamao Estoque)
    {
        float finalprice = Estoque.price * (1 - Estoque.wear / 100);
        Estoque.resaleprice = finalprice;
        return Estoque;
    }
    void Start()
    {
        segundamao[] Estoque = new segundamao[8];
        Estoque[0] = new segundamao { name = "Adaga Enferrujada", price = 8.5f, weight = 0.8f, wear = 65.0f};
        Estoque[1] = new segundamao { name = "Espada Longa de Aço", price = 45.0f, weight = 3.2f, wear = 10.0f };
        Estoque[2] = new segundamao { name = "Escudo de Carvalho Reforçado", price =30.0f, weight = 5.5f, wear =25.0f};
        Estoque[3] = new segundamao { name = "Arco Longo de Teixo", price = 55.0f, weight =1.5f, wear = 0f};
        Estoque[4] = new segundamao { name = "Elmo de ferro amassado", price = 18.0f, weight = 2.4f, wear = 50.0f};
        Estoque[5] = new segundamao { name = "Poção de cura menor", price = 20.0f, weight = 0.3f, wear = 0.0f };
        Estoque[6] = new segundamao { name = "Cajado de Aprendiz", price = 60.0f, weight = 1.8f, wear = 5.0f};
        Estoque[7] = new segundamao { name = "Botas de couro gasto", price = 12.5f, weight = 1.1f, wear = 50.0f};
        for(int i = 0; i < Estoque.Length; i++)
        {
            Estoque[i] = Desconto(Estoque[i]);
            Debug.Log(Estoque[i].name + "será revendido por " + Estoque[i].resaleprice);
        }

    }

}
