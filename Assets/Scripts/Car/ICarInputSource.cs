using UnityEngine;

public interface ICarInputSource
{
    InputState GetInput();

    bool IsInputLocked { get; }
    void SetInputLocked(bool isLocked);
}
