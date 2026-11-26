using UnityEngine;

public class revisaofunçao : MonoBehaviour
{ 
   public struct Evidence
   {
        public string description;
        public float reliability;
        public bool isverified;
   }

    public struct investigation
    {
        public string casename;
        public int proofamount;
        public int verifiedEvidenceCount;
        public bool isclosed;
    }
    Evidence RegisterEvidence(string desc, float truth, bool verify)
    {
        Evidence NewEvidence = new Evidence();
        NewEvidence.description = desc;
        NewEvidence.reliability = truth;
        NewEvidence.isverified = verify;

        return NewEvidence;
    }

    investigation AddEvidence(investigation currentcase, Evidence newproof)
    {
        investigation NewCaseEvidence = currentcase;
        NewCaseEvidence.proofamount += 1;
        if (newproof.isverified == true)
        {
            NewCaseEvidence.verifiedEvidenceCount += 1;
        }
        return NewCaseEvidence;
    }

        void Start()
        {
         Evidence Letter = RegisterEvidence("Carta enviada pela mãe da vitima", 98.0f, true);
            Debug.Log(Letter.description + " confiabilidade: " + Letter.reliability + " é verificada? " + Letter.isverified);
        }


    }
}
