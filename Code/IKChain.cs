using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKChain
{
    private IKJoint rootTarget = null;                              
    private IKJoint endTarget = null;                               
    private List<IKJoint> joints = new List<IKJoint>();             
    private List<float> constraints = new List<float>();      
    private Vector3 _rootSafePosition;   
    public List<IKJoint> Joints { get { return joints; } }   

    public IKChain(Transform _rootNode, Transform _endNode, Transform _rootTarget, Transform _endTarget)
    {
        Debug.Log("=== IKChain::createChain ===");
        
        if (_rootTarget != null) rootTarget = new IKJoint(_rootTarget);
        if (_endTarget != null) endTarget = new IKJoint(_endTarget);

        Transform current = _endNode;
        while (current != null)
        {
            joints.Add(new IKJoint(current));
            if (current == _rootNode) break; 
            current = current.parent;
        }

        joints.Reverse();

        if (joints.Count == 0 || joints[0].transform != _rootNode) 
        {
            Debug.LogError("Erreur : La chaîne ne connecte pas correctement rootNode et endNode.");
            return;
        }

        for (int i = 0; i < joints.Count - 1; i++)
        {
            float length = Vector3.Distance(joints[i].transform.position, joints[i+1].transform.position);
            constraints.Add(length);
            Debug.Log("Link " + i + " Length: " + length);
        }
    }

    public void Merge(IKJoint j)
    {
        for (int i = 0; i < joints.Count; i++)
        {
            if (joints[i].transform == j.transform)
            {
                joints[i] = j;
                return; 
            }
        }
    }

    public void SaveRootPosition()
    {
        if (joints.Count > 0)
            _rootSafePosition = joints[0].transform.position;
    }

    public void Backward()
    {
        if (endTarget != null)
        {
            joints[joints.Count - 1].SetPosition(endTarget.transform.position);
        }

        for (int i = joints.Count - 2; i >= 0; i--)
        {
            joints[i].Solve(joints[i+1], constraints[i]);
        }
    }

    public void Forward(bool fixedRoot)
    {
        
        if (rootTarget != null)
        {
            joints[0].SetPosition(rootTarget.transform.position);
        }
        else if (fixedRoot)
        {
            joints[0].SetPosition(_rootSafePosition);
        }
        else
        {
            joints[0].SetPosition(joints[0].transform.position); 
        }

        for (int i = 1; i < joints.Count; i++)
        {
            joints[i].Solve(joints[i-1], constraints[i-1]);
        }
    }

    public void ToTransform()
    {
        for (int i = 0; i < joints.Count; i++)
        {
            joints[i].ToTransform();

            if (i < joints.Count - 1) 
            {
                bool isSharedJoint = (joints[i].name == "A2" || joints[i].name == "Torse"); 

                if ( !isSharedJoint ) 
                {
                    Vector3 direction = joints[i+1].position - joints[i].position;
                    if (direction.sqrMagnitude > 0.001f) 
                    {
                        joints[i].transform.rotation = Quaternion.LookRotation(direction);
                    }
                }
            }
        }
    }

    public void Check()
    {
        foreach(IKJoint j in joints) Debug.Log(j.name);
    }
}