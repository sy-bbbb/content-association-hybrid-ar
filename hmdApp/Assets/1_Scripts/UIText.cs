/// <summary>Language of the prompts built into the HMD app.</summary>
public enum UILanguage { English, Korean }

/// <summary>
/// The few texts that are built into the HMD app rather than loaded from the content
/// sheets. The study was run with <see cref="UILanguage.Korean"/>; the language is chosen
/// with the <c>Language</c> field of <see cref="TaskManager"/> in the scene.
/// </summary>
public static class UIText
{
    public static UILanguage Language = UILanguage.English;

    private static bool IsKorean => Language == UILanguage.Korean;

    public static string StartButton => IsKorean ? "시작" : "Start";

    public static string QuizComplete => IsKorean ? "퀴즈 종료!" : "Quiz complete!";

    /// <summary>Shown when a label or object is selected under Proximity.</summary>
    public static string ApproachPrompt =>
        IsKorean ? "설명을 보려면 가까이 다가가주세요." : "Approach closer to the object to see its description.";

    /// <summary>The same prompt, formatted for the smartphone screen.</summary>
    public static string ApproachPromptForPhone =>
        IsKorean
            ? "<size=200%>※<br>설명을 보려면<br>가까이 다가가주세요.</size>"
            : "<size=200%>※<br>Approach closer<br>to the object<br>to see its description.</size>";

    /// <summary>Name of the current technique, shown above the quiz panel.</summary>
    public static string TechniqueName(StudySettings.Condition condition)
    {
        switch (condition)
        {
            case StudySettings.Condition.Proximity:
                return IsKorean ? "근접 모드" : "Proximity";
            case StudySettings.Condition.Line:
                return IsKorean ? "선 모드" : "Line";
            case StudySettings.Condition.Color:
                return IsKorean ? "색상 모드" : "Color-coding";
            case StudySettings.Condition.Highlight:
                return IsKorean ? "하이라이트 모드" : "Highlight";
            default:
                return condition.ToString();
        }
    }
}
