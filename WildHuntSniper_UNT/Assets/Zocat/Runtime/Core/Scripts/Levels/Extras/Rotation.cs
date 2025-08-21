using System;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;

public class Rotation : ExtraComponent
{
    // public float Speed = 1;

    public Vector3 Direction = new(0, 0, -.2f);
    private bool enabled;

    // Start is called before the first frame update
    void Start()
    {
        enabled = true;
    }

    private void FixedUpdate()
    {
        if (!enabled) return;
        transform.Rotate(Direction, Space.Self);
    }

    public void Stop()
    {
        enabled = false;
    }

    public void Restart()
    {
        enabled = true;
    }
}