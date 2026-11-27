using Unity.VisualScripting;
using UnityEngine;

public class StateController : MonoBehaviour
{
    private PlayerState _currnetPlayerState = PlayerState.Idle;
    private void Start()
    {
        ChangeState(PlayerState.Idle);
    }
    public void ChangeState(PlayerState newPlayerState)
    {
        if (_currnetPlayerState == newPlayerState)
        {
            return;
        }
        _currnetPlayerState = newPlayerState;
    }

    public PlayerState GetCurrentState()
    {
        return _currnetPlayerState;
    }
}
