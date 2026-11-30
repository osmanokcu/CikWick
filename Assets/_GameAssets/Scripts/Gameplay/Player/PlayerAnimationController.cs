using System;
using Unity.VisualScripting;
using UnityEngine;

public class PlayerAnimationController : MonoBehaviour
{
    [SerializeField] private Animator _playerAnimatör;

    private PlayerController _playerController;
    private StateController _stateController;
    private void Awake()
    {
        _playerController = GetComponent<PlayerController>();
        _stateController = GetComponent<StateController>();    
    }
    private void Start() 
    {
        _playerController.OnPlayerJumped += PlayerController_OnplayerJumped;    
    }
    private void Update() 
    {
        SetPlayerAnimations();
    }
    private void PlayerController_OnplayerJumped()
    {
        _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_JUMPING, true);
        Invoke(nameof(ResetJumping), 0.5f);
    }
    private void ResetJumping()
    {
        _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_JUMPING, false);
    }

    private void SetPlayerAnimations()
    {
        var currentState = _stateController.GetCurrentState();

        switch (currentState)
        {
            case PlayerState.Idle:
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_SLIDING, false);
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_MOVING, false);
                break;
            case PlayerState.Move:
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_SLIDING, false);
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_MOVING, true);
                break;
            case PlayerState.SlideIdle:
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_SLIDING, true);
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_SLIDING_ACTIVE, false);
                break;
            case PlayerState.Slide:
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_SLIDING, true);
                _playerAnimatör.SetBool(Consts.PlayerAnimations.IS_SLIDING_ACTIVE, true);
                break;          
        }
    }
}
