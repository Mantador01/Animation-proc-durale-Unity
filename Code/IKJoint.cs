using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class IKJoint
{
    private Vector3 _position;      
    
    private Transform _transform;
    
    private float _weight = 0.0f;   

    public Transform transform 
    {
        get 
        { 
            return _transform; 
        }
    }

    public string name 
    { 
        get { return _transform.name; } 
    }

    public Vector3 position 
    {
        get 
        { 
            if (_weight == 0.0f) return _position;
            else return _position / _weight; 
        }
    }

    public IKJoint(Transform t)
    {
        _transform = t;      
        _position = t.position; 
        _weight = 1.0f;
    }

    public void SetPosition(Vector3 p)
    {
        _position = p;
        _weight = 1.0f;
    }

    public void AddPosition(Vector3 p)
    {
        _position += p;
        _weight += 1.0f;
    }

    public void ToTransform()
    {
        _transform.position = this.position;
        
        _position = _transform.position; 
        _weight = 1.0f; 
    }

    public void Solve(IKJoint anchor, float l)
    {
        Vector3 direction = (this.position - anchor.position).normalized;
        Vector3 newPos = anchor.position + direction * l;
        SetPosition(newPos);
    }
}