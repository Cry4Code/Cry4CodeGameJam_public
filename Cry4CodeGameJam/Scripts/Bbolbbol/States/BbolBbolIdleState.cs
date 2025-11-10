using UnityEngine;

public class BbolBbolIdleState : IState
{
    private readonly BbolBbolController controller;

    public BbolBbolIdleState(BbolBbolController controller)
    {
        this.controller = controller;
    }

    public void Enter()
    {
        Debug.Log($"{controller.gameObject.name} entered: Idle State.");
    }

    public void Tick()
    {
    }

    public void Exit() { }
}