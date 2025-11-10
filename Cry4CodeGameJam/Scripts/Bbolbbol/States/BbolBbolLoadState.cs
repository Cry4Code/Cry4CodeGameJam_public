using UnityEngine;

public class BbolBbolLoadState : IState
{
    private readonly BbolBbolController controller;

    public BbolBbolLoadState(BbolBbolController controller)
    {
        this.controller = controller;
    }

    public void Enter()
    {
        Debug.Log($"{controller.gameObject.name} entered: Load State.)");
        // 스테이지(또는 StageManager)에 로드 요청을 보내기
        // StageManager는 controller.OnLoadRequested에 구독하고,
        // 필요한 아이템 리스트를 받은 후 controller.LoadProps(...)를 호출해야 함.
        controller.RequestLoadFromStage();
    }

    public void Tick()
    {
        // 요청 후 응답을 기다리는 상태...일듯?
        // 응답이 오면 controller.LoadProps(...)에서 다음 상태로 전환될 예정
    }

    public void Exit() { }
}