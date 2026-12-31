using Microsoft.MixedReality.Toolkit.UI;
using System.Collections.Generic;
using TMPro;
using UnityEngine;

/// <summary>
/// Shows the multiple-choice quiz panel: one question at a time, four answer buttons that
/// behave as a radio group, and a "next" button that records the answer.
/// </summary>
public class QuizManager : MonoBehaviour
{
    private const int PracticeQuestionCount = 8;

    [Header("External Managers")]
    [SerializeField] private PracticeManager practiceManager;

    [Header("Quiz Content")]
    [SerializeField] private List<Question> questions = new List<Question>();

    [Header("Button References")]
    [SerializeField] private ButtonConfigHelper[] buttonHelpers = new ButtonConfigHelper[4];
    [SerializeField] private ButtonConfigHelper nextButton;
    [SerializeField] private TextMeshPro questionLabel;

    private TaskManager taskManager;
    private int currentQuestionIndex = 0;
    private int selectedAnswerIndex = -1;
    private bool hasSelectedAnswer = false;

    public ButtonConfigHelper[] ButtonHelpers => buttonHelpers;

    private void Start()
    {
        taskManager = GetComponent<TaskManager>();

        if (nextButton != null)
        {
            var nextInteractable = nextButton.GetComponent<Interactable>();
            nextInteractable.OnClick.AddListener(OnNextButtonPressed);
            nextInteractable.IsEnabled = false;
        }
    }

    public void InitializeQuiz(List<Question> loadedQuestions)
    {
        questions = loadedQuestions;
        currentQuestionIndex = 0;
        ShowQuestion(currentQuestionIndex);
    }

    void ShowQuestion(int index)
    {
        int maxQuestions = taskManager.IsPracticeSession ? PracticeQuestionCount : questions.Count;

        if (index >= maxQuestions)
        {
            EndQuiz();
            return;
        }

        selectedAnswerIndex = -1;
        hasSelectedAnswer = false;

        if (nextButton != null)
            nextButton.GetComponent<Interactable>().IsEnabled = false;

        Question q = questions[index];
        questionLabel.text = q.questionText;

        for (int i = 0; i < buttonHelpers.Length; i++)
        {
            int choiceIndex = i;
            buttonHelpers[i].MainLabelText = q.options[i];
            var interactable = buttonHelpers[i].GetComponent<Interactable>();
            interactable.IsEnabled = true;

            interactable.OnClick.RemoveAllListeners();
            interactable.OnClick.AddListener(() => OnAnswerSelected(choiceIndex));

            interactable.IsToggled = false;

            interactable.HasFocus = false;
            interactable.HasPress = false;
        }
    }

    private void EndQuiz()
    {
        foreach (var btn in buttonHelpers)
        {
            btn.MainLabelText = "";
            btn.GetComponent<Interactable>().IsEnabled = false;
        }

        if (nextButton != null)
            nextButton.GetComponent<Interactable>().IsEnabled = false;

        questionLabel.text = UIText.QuizComplete;
        if (!taskManager.IsPracticeSession)
            StudyLogger.Instance.StopLogging();
        taskManager.DestroySceneObjects();
    }

    private void OnAnswerSelected(int selectedIndex)
    {
        // A selection has been made, so enable the next button.
        hasSelectedAnswer = true;
        if (nextButton != null)
            nextButton.GetComponent<Interactable>().IsEnabled = true;

        selectedAnswerIndex = selectedIndex;
        UpdateButtonSelectionVisuals();
    }

    private void OnNextButtonPressed()
    {
        if (!hasSelectedAnswer) return;

        // Answers are logged 1-based, matching the correct-answer column of the question sheet.
        var correctIndex = questions[currentQuestionIndex].correctIndex;
        StudyLogger.Instance.LogQuizAnswer(
            currentQuestionIndex.ToString(),
            selectedAnswerIndex + 1,
            correctIndex,
            correctIndex == (selectedAnswerIndex + 1)
            );

        currentQuestionIndex++;

        if (taskManager.IsPracticeSession && practiceManager != null)
            practiceManager.OnQuestionAdvanced(currentQuestionIndex);
        ShowQuestion(currentQuestionIndex);
    }

    /// <summary>Toggles on only the button of the currently selected answer.</summary>
    private void UpdateButtonSelectionVisuals()
    {
        for (int i = 0; i < buttonHelpers.Length; i++)
        {
            var interactable = buttonHelpers[i].GetComponent<Interactable>();
            if (interactable != null)
                interactable.IsToggled = (i == selectedAnswerIndex);
        }
    }
}
