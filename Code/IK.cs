using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IK : MonoBehaviour
{
    public GameObject rootNode = null;
    
    public Transform[] srcNodes;
    public Transform[] targetNodes;

    public bool createChains = true;
    public bool fixRoot = true; 
    public List<IKChain> chains = new List<IKChain>();
    public int nb_ite = 10;

    void Start()
    {
        if (createChains)
        {
            chains.Clear();
            createChains = false;

            for (int i = 0; i < srcNodes.Length; i++)
            {
                if (i < targetNodes.Length && srcNodes[i] != null)
                {
                    IKChain newChain = new IKChain(rootNode.transform, srcNodes[i], null, targetNodes[i]);
                    chains.Add(newChain);
                }
            }

            for (int i = 0; i < chains.Count; i++)
            {
                for (int j = i + 1; j < chains.Count; j++)
                {
                    IKChain chainA = chains[i];
                    IKChain chainB = chains[j];

                    foreach (IKJoint jointA in chainA.Joints)
                    {
                        chainB.Merge(jointA);
                    }
                }
            }
        }
    }

    void Update()
    {
        if (createChains) Start();

        IKOneStep(true);
    }

    void IKOneStep(bool down)
    {
        foreach (IKChain ch in chains) ch.SaveRootPosition();

        for (int j = 0; j < nb_ite; ++j)
        {
            foreach (IKChain ch in chains) ch.Backward();

            foreach (IKChain ch in chains) ch.Forward(fixRoot);
        }
        
        foreach (IKChain ch in chains) ch.ToTransform();
    }
}