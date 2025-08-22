[System.Serializable]
public struct ActionData
{
    public float xInput;
    public bool jump;

    public ActionData(float xInput, bool jump)
    {
        this.xInput = xInput;
        this.jump = jump;
    }
}
