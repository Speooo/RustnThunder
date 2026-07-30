public class CarDriver
{
    public int Id;
    public bool IsPlayer;

    public int ClosestGuideIndex;
    public int CurrentLap = 1;
    public float RaceProgress;

    public bool CheckpointPassed;
    public bool HasFinished;
    public int FinishPlace = -1;
    public float FinishedTime;

    public CarController Car;

    public bool IsAlive => Car != null;
}
