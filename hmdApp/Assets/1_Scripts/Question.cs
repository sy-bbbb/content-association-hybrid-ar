[System.Serializable]
public class Question
{
    public string questionText;
    public string[] options;  // Length = 4
    public int correctIndex;  // 1-based number of the correct option (1-4), as stored in the sheet
}
