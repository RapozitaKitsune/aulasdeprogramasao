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

    public enum ProofType { depoimento, pericia, documento, fisica, digital }

    public struct EvidenceSort
    {
        public string desc;
        public float reliability;
        public ProofType prooftype;
        public bool isverified;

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
            Debug.Log(Estoque[i].name + " que pesa: " + Estoque[i].weight + " será revendido por " + Estoque[i].resaleprice);
        }
        EvidenceSort[] Listaprovas = new EvidenceSort[5];
        Listaprovas[0] = new EvidenceSort { desc = "depoimento de um parente", reliability = 43.0f, prooftype = ProofType.depoimento, isverified = false };
        Listaprovas[1] = new EvidenceSort { desc = "Carta enviada pela mãe da vitima", reliability = 75.0f, prooftype = ProofType.documento, isverified = false };
        Listaprovas[2] = new EvidenceSort { desc = "Faca ensanguentada", reliability = 100.0f, prooftype = ProofType.fisica, isverified = false };
        Listaprovas[3] = new EvidenceSort { desc = "gravação das câmeras de segurança", reliability = 54.7f, prooftype = ProofType.digital, isverified = false  };
        Listaprovas[4] = new EvidenceSort { desc = "Laudo de análise de impressões digitais", reliability = 82.0f, prooftype = ProofType.pericia, isverified = false };
        for(int b = 0; b < Listaprovas.Length; b++)
        {
            bool isverified = UnityEngine.Random.Range(0, 2) == 1;
            Listaprovas[b].isverified = isverified;

            if(isverified == true)
            {
                Debug.Log("A pista " + Listaprovas[b].desc + " é confiável");
            }
            else
            {
                Debug.Log("A pista " + Listaprovas[b].desc + " não é confiável");
            }
        }

        EvidenceSort ultimafoto = new EvidenceSort();
        ultimafoto.desc = "última foto postada pela vítima em suas redes sociais";
        ultimafoto.reliability = 35.0f;
        ultimafoto.prooftype = ProofType.digital;
        ultimafoto.isverified = false;

    }

}
