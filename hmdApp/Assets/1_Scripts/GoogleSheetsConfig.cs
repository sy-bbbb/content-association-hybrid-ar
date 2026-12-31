using UnityEngine;

/// <summary>
/// Credentials and spreadsheet IDs for the Google Sheets that hold the study content
/// (object descriptions and quiz questions).
///
/// The values are read from <c>Assets/Resources/GoogleSheetsConfig.json</c>, which is
/// deliberately not under version control. Copy <c>GoogleSheetsConfig.example.json</c>
/// from the project root to that location and fill in your own values.
/// </summary>
[System.Serializable]
public class GoogleSheetsConfig
{
    private const string ResourceName = "GoogleSheetsConfig";

    public string apiKey;
    public string labelSheetId;
    public string quizSheetId;

    private static GoogleSheetsConfig cached;

    /// <summary>Returns the configuration, or null (after logging an error) if it is missing.</summary>
    public static GoogleSheetsConfig Load()
    {
        if (cached != null) return cached;

        TextAsset asset = Resources.Load<TextAsset>(ResourceName);
        if (asset == null)
        {
            Debug.LogError($"Missing 'Assets/Resources/{ResourceName}.json'. " +
                           "Copy GoogleSheetsConfig.example.json there and fill in your values.");
            return null;
        }

        cached = JsonUtility.FromJson<GoogleSheetsConfig>(asset.text);
        return cached;
    }

    /// <summary>URL that returns every cell of one tab of a spreadsheet as JSON.</summary>
    public string GetValuesUrl(string sheetId, string sheetName)
    {
        return $"https://sheets.googleapis.com/v4/spreadsheets/{sheetId}/values/{sheetName}?key={apiKey}";
    }
}
