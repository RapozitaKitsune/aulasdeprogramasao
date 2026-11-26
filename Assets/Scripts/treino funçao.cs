using UnityEngine;

public class treinofunçao : MonoBehaviour
{
    public enum CharRaces
    {
        elf,
        human,
        tiefling,
        halfelf,
        githyanki
    }

    public enum CharClass { bard, warlock, fighter, sorcerer, druid, rogue, ranger, cleric }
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

        public struct armor
        {
            public string name;
            public int defense;
            public float weight;
        }

        public struct characterattributes
        {
            public int str;
            public int dex;
            public int intel;
            public int chr;
        }
        characterattributes calculetotalstats(int str, int dex, int smart, int charisma)
        {
            characterattributes totalstat = new characterattributes();
            totalstat.str = str;
            totalstat.dex = dex;
            totalstat.intel = smart;
            totalstat.chr = charisma;

            return totalstat;
        }
    Charactersheet LevelUp(Charactersheet character)
    {
        character.name = "Lumine";
        character.level += 1;
        character.strenght += 2;
        character.life += 10;
        return character;
    }

    armor Createarmor(string name, int defense, float weight)
       {
        armor result = new armor();
        result.name = name;
        result.defense = defense;
        result.weight = weight;

        return result;
       }
    void Start()
    {
        Charactersheet Lumine = new Charactersheet();
        Lumine.level = 12;
        Lumine.strenght = 15;
        Lumine.life = 50;
        Debug.Log("Personagem: " + Lumine.name + " | Nível: " + Lumine.level + " | Força: " + Lumine.strenght + " | Vida: " + Lumine.life);
        Charactersheet levelup = LevelUp(Lumine);
        Debug.Log("Personagem: " + levelup.name + " | Nível: " + levelup.level +" | Força: " + levelup.strenght +" | Vida: " + levelup.life );

        armor armadura = Createarmor("Armadura pesada de aço ", 15, 8.5f);

        Debug.Log(armadura.name + " defesa: " + armadura.defense + " peso: " + armadura.weight);

        characterattributes somastatus = calculetotalstats(10, 15, 20, 8);
        int total = somastatus.str + somastatus.dex + somastatus.intel + somastatus.chr;
        float mediastats = (somastatus.str + somastatus.dex + somastatus.intel + somastatus.chr) / 4f;

        Debug.Log("soma dos atributos: " + total+ " media dos atributos: " + mediastats);

        Charactersheet[] Party = new Charactersheet[4];
        Party[0] = new Charactersheet { name = "Kallista", level = 12, Cclass = CharClass.bard, race = CharRaces.tiefling };
        Party[1] = new Charactersheet { name = "Alice", level = 18, Cclass = CharClass.sorcerer, race = CharRaces.elf };
        Party[2] = new Charactersheet { name = "Lumine", level = 5, Cclass = CharClass.cleric, race = CharRaces.elf };
        Party[3] = new Charactersheet { name = "Luna", level = 3, Cclass = CharClass.warlock, race = CharRaces.human };
        for(int a = 0; a < Party.Length; a++)
        {
            Party[a] = NewLevel(Party[a]);
            Debug.Log(Party[a].name + " subiu para o nivel " + Party[a].level);
        }
    }

    Charactersheet NewLevel(Charactersheet Party)
    {
        int LvlUp = Party.level +1;
        Party.level = LvlUp;

        return Party;
    }

    // Update is called once per frame
    void Update()
    {
        
    }
}
