using System;
using UnityEngine;

public class IntroCinematicCarInput : ICarInputSource
{
    private IntroCoordinator coordinator;
    private bool isBot = false;

    public IntroCinematicCarInput(IntroCoordinator coordinator, bool isBot)
    {
        this.coordinator = coordinator;
        this.isBot = isBot;
    }

    public bool IsInputLocked => false;

    public InputState GetInput()
    {
        if (!isBot)
        {
            switch (coordinator.hintsStage)
            {
                case 0:
                    return OnlyForward();
                case 1:
                    return OnlyForward();
                case 2:
                    return ForwardLeftDrift();
                default:
                    return OnlyForward();
            }
        }
        else
        {
            switch (coordinator.hintsStage)
            {
                case 4:
                    return OnlyForward();
                default:
                    return NoInput();
            }
        }
    }

    public void SetInputLocked(bool isLocked)
    {
        
    }

    private InputState NoInput()
    {
        return new InputState(0f, 0f, false, false, false, false);
    }

    private InputState OnlyForward()
    {
        return new InputState(1f, 0f, false, false, false, false);
    }

    private InputState ForwardLeftDrift()
    {
        return new InputState(1f, -1f, true, false, false, false);
    }
}
