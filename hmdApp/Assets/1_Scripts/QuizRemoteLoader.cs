using SimpleJSON;
using System.Collections;
using System.Collections.Generic;
using UnityEngine;
using UnityEngine.Networking;

/// <summary>
/// Downloads the quiz questions for the current task and block from Google Sheets.
/// </summary>
public class QuizRemoteLoader : MonoBehaviour
{
    public QuizManager quizManager;
    public TaskManager taskManager;

    // Sheet layout: one header row, then one question per row.
    private const int HeaderRows = 1;
    private const int QuestionsPerBlock = 4;
    private const int PracticeQuestionCount = 8;
    private const int QuestionColumn = 2;
    private const int FirstOptionColumn = 3;
    private const int CorrectAnswerColumn = 7;

    public void StartFetchingQuizzes()
    {
        StartCoroutine(LoadQuestionsFromJson());
    }

    private IEnumerator LoadQuestionsFromJson()
    {
        string targetSheetName;

        switch (taskManager.CurrentTask)
        {
            case StudySettings.Task.main:
                targetSheetName = "Questions";
                break;
            case StudySettings.Task.practice:
                targetSheetName = "Practice";
                break;
            default:
                Debug.LogError("Unhandled task type: " + taskManager.CurrentTask + ". Cannot load questions.", this);
                yield break;
        }

        GoogleSheetsConfig config = GoogleSheetsConfig.Load();
        if (config == null) yield break;

        string url = config.GetValuesUrl(config.quizSheetId, targetSheetName);

        using UnityWebRequest www = UnityWebRequest.Get(url);
        yield return www.SendWebRequest();

        if (www.result != UnityWebRequest.Result.Success)
        {
            Debug.LogError("Failed to load questions: " + www.error);
            yield break;
        }

        var data = JSON.Parse(www.downloadHandler.text);
        var values = data["values"];
        if (values == null || values.Count < 2)
        {
            Debug.LogError("No data found in the sheet.");
            yield break;
        }

        // A practice session uses the first rows of its sheet; a study block uses its own slice.
        int firstRow = HeaderRows;
        int rowCount = PracticeQuestionCount;
        if (!taskManager.IsPracticeSession)
        {
            firstRow = HeaderRows + (taskManager.BlockID - 1) * QuestionsPerBlock;
            rowCount = QuestionsPerBlock;
        }

        List<Question> questions = new List<Question>();
        for (int i = firstRow; i < firstRow + rowCount && i < values.Count; i++)
        {
            var row = values[i];
            if (row.Count <= CorrectAnswerColumn) continue;

            questions.Add(new Question
            {
                questionText = row[QuestionColumn],
                options = new string[]
                {
                    row[FirstOptionColumn], row[FirstOptionColumn + 1], row[FirstOptionColumn + 2], row[FirstOptionColumn + 3]
                },
                correctIndex = int.TryParse(row[CorrectAnswerColumn], out int correct) ? correct : 0
            });
        }

        quizManager.InitializeQuiz(questions);
        taskManager.ReportQuizzesLoaded();
    }
}
