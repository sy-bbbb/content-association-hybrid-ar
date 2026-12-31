using UnityEngine;

/// <summary>
/// During the practice session, cycles through every content association technique:
/// the condition switches after every second question.
/// </summary>
public class PracticeManager : MonoBehaviour
{
    private const int QuestionsPerCondition = 2;

    [Header("References")]
    [SerializeField] private ConditionManager conditionManager;

    private StudySettings.Condition[] conditionOrder;
    private int currentConditionIndex = 0;

    void Start()
    {
        conditionOrder = (StudySettings.Condition[])System.Enum.GetValues(typeof(StudySettings.Condition));
    }

    public void OnQuestionAdvanced(int questionNumber)
    {
        if (questionNumber > 0 && questionNumber % QuestionsPerCondition == 0)
            SwitchToNextCondition();
    }

    private void SwitchToNextCondition()
    {
        currentConditionIndex++;

        if (currentConditionIndex < conditionOrder.Length && conditionManager != null)
            conditionManager.SwitchCondition(conditionOrder[currentConditionIndex]);
    }
}
