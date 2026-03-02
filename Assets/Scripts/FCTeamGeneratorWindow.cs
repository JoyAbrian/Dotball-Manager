#if UNITY_EDITOR
using UnityEngine;
using UnityEditor;
using UnityEngine.Networking;
using System.Threading.Tasks;
using System.Text.RegularExpressions;

public class FCTeamGeneratorWindow : EditorWindow
{
    [Header("Pengaturan API & Output")]
    private string geminiApiKey = "";
    private string targetTeamName = "Manchester City";
    private string savePath = "Assets/GameData/Players";

    private string logMessage = "Status: Menunggu instruksi...";

    [MenuItem("Dotball Tools/Generate Real Team Squad (Fake Names)")]
    public static void ShowWindow()
    {
        GetWindow<FCTeamGeneratorWindow>("Squad Generator");
    }

    void OnGUI()
    {
        GUILayout.Label("Gemini AI - Squad Generator (Hak Cipta Aman)", EditorStyles.boldLabel);

        geminiApiKey = EditorGUILayout.TextField("Gemini API Key", geminiApiKey);

        GUILayout.Space(10);
        GUILayout.Label("Ketik Nama Tim Asli (Statistik Nyata, Nama Disamarkan):", EditorStyles.boldLabel);
        targetTeamName = EditorGUILayout.TextField("Nama Tim Asli", targetTeamName);
        savePath = EditorGUILayout.TextField("Folder Output", savePath);

        GUILayout.Space(15);
        if (GUILayout.Button("Generate 20-25 Pemain Utama Sekarang", GUILayout.Height(40)))
        {
            if (string.IsNullOrEmpty(geminiApiKey))
            {
                logMessage = "Error: Masukkan API Key Gemini terlebih dahulu!";
                return;
            }
            if (string.IsNullOrEmpty(targetTeamName))
            {
                logMessage = "Error: Nama tim tidak boleh kosong!";
                return;
            }

            logMessage = $"Status: Menghubungi Gemini untuk membedah skuad {targetTeamName}... (Proses ini bisa memakan waktu 10-30 detik)";
            GenerateSquadFromGemini();
        }

        GUILayout.Space(20);
        GUILayout.Label(logMessage, EditorStyles.wordWrappedLabel);
    }

    private async void GenerateSquadFromGemini()
    {
        string prompt = $@"
Bertindaklah sebagai ahli database sepak bola dari game EA FC 25/26. Saya membutuhkan data untuk 20 hingga 25 pemain utama dari klub nyata: '{targetTeamName}'. 
PENTING TENTANG HAK CIPTA: Anda WAJIB MENGGUNAKAN DATA STATISTIK, UMUR, TINGGI, BERAT, DAN NEGARA ASAL YANG NYATA dari pemain tersebut. NAMUN, ANDA WAJIB MENYAMARKAN NAMA MEREKA untuk menghindari hak cipta (Contoh: 'Marcus Rashford' menjadi 'Mark Rashman'), WAJIB NAMA LENGKAP.

Sesuaikan 'mainPosition', 'altPosition1', 'altPosition2' dengan standar (GK, CB, RB, LB, RWB, LWB, CDM, CM, CAM, RM, LM, RW, LW, CF, ST, None).
Sesuaikan 'mainRole' dengan (Goalkeeper, SweeperKeeper, DefendCB, BallPlayingCB, Fullback, Wingback, Falseback, Holding, BoxToBox, Playmaker, HalfWinger, Winger, InsideForward, Poacher, FalseNine, TargetForward).
Sesuaikan 'roleFamiliarity' dengan (Base, Plus, PlusPlus).
Sesuaikan 'preferredFoot' dengan (Right, Left, Both).
Sesuaikan 'attackingWorkRate' dan 'defendingWorkRate' dengan (Low, Medium, High).
Sesuaikan 'nationality' dengan daftar negara utama tanpa spasi (Contoh: England, Spain, Brazil, Portugal, Argentina, France, Germany, Italy, Netherlands, Indonesia).

Format keluaran WAJIB MURNI JSON seperti ini, tanpa markdown apapun:
{{
  ""teamName"": ""{targetTeamName}"",
  ""players"": [
    {{
      ""playerName"": ""B. Fernandis"", ""nationality"": ""Portugal"", ""age"": 29, ""heightCm"": 179, ""weightKg"": 69,
      ""preferredFoot"": ""Right"", ""attackingWorkRate"": ""High"", ""defendingWorkRate"": ""High"", ""weakFoot"": 4, ""skillMoves"": 4,
      ""mainPosition"": ""CAM"", ""altPosition1"": ""CM"", ""altPosition2"": ""RW"",
      ""roles"": [
        {{ ""role"": ""Playmaker"", ""familiarity"": ""PlusPlus"" }},
        {{ ""role"": ""InsideForward"", ""familiarity"": ""Base"" }}
      ],
      ""acceleration"": 77, ""sprintSpeed"": 76, ""positioning"": 87, ""finishing"": 81, ""shotPower"": 88, ""longShots"": 88, ""volleys"": 86, ""penalties"": 90,
      ""vision"": 90, ""crossing"": 87, ""freeKickAccuracy"": 85, ""shortPassing"": 88, ""longPassing"": 92, ""curve"": 89,
      ""agility"": 80, ""balance"": 79, ""reactions"": 89, ""ballControl"": 86, ""dribbling"": 83, ""composure"": 86,
      ""interceptions"": 66, ""headingAccuracy"": 58, ""defensiveAwareness"": 69, ""standingTackle"": 73, ""slidingTackle"": 65,
      ""jumping"": 73, ""stamina"": 94, ""strength"": 67, ""aggression"": 78,
      ""gkDiving"": 12, ""gkHandling"": 14, ""gkKicking"": 15, ""gkPositioning"": 8, ""gkReflexes"": 14
    }}
  ]
}}
Hanya keluarkan JSON yang valid, berikan sekitar 20 hingga 25 pemain utama.";

        string url = "https://generativelanguage.googleapis.com/v1beta/models/gemini-2.5-flash:generateContent?key=" + geminiApiKey;
        string jsonRequest = "{\"contents\":[{\"parts\":[{\"text\":\"" + prompt.Replace("\"", "\\\"").Replace("\n", " ") + "\"}]}]}";

        using (UnityWebRequest request = new UnityWebRequest(url, "POST"))
        {
            byte[] bodyRaw = System.Text.Encoding.UTF8.GetBytes(jsonRequest);
            request.uploadHandler = new UploadHandlerRaw(bodyRaw);
            request.downloadHandler = new DownloadHandlerBuffer();
            request.SetRequestHeader("Content-Type", "application/json");

            var operation = request.SendWebRequest();
            while (!operation.isDone) await Task.Yield();

            if (request.result == UnityWebRequest.Result.Success)
            {
                ProcessGeminiResponse(request.downloadHandler.text);
            }
            else
            {
                logMessage = "Error API: " + request.error;
            }
        }
    }

    private void ProcessGeminiResponse(string jsonResponse)
    {
        try
        {
            GeminiResponse geminiData = JsonUtility.FromJson<GeminiResponse>(jsonResponse);
            string rawText = geminiData.candidates[0].content.parts[0].text;
            rawText = Regex.Replace(rawText, @"```json|```", "").Trim();

            FCGeneratedTeam teamData = JsonUtility.FromJson<FCGeneratedTeam>(rawText);

            string teamFolderPath = $"{savePath}/{teamData.teamName}";
            if (!AssetDatabase.IsValidFolder(savePath)) AssetDatabase.CreateFolder("Assets", "GameData/Players");
            if (!AssetDatabase.IsValidFolder(teamFolderPath)) AssetDatabase.CreateFolder(savePath, teamData.teamName);

            foreach (var player in teamData.players)
            {
                PlayerProfile profile = ScriptableObject.CreateInstance<PlayerProfile>();

                profile.playerName = player.playerName;
                profile.age = player.age;
                profile.heightCm = player.heightCm;
                profile.weightKg = player.weightKg;
                profile.weakFoot = player.weakFoot;
                profile.skillMoves = player.skillMoves;

                if (System.Enum.TryParse(player.nationality, true, out Nationality natEnum))
                {
                    profile.nationality = natEnum;
                }
                else
                {
                    Debug.LogWarning($"Negara {player.nationality} tidak ditemukan di Enum, di-set ke default.");
                }

                System.Enum.TryParse(player.preferredFoot, out PreferredFoot pFoot); profile.preferredFoot = pFoot;
                System.Enum.TryParse(player.attackingWorkRate, out WorkRate aWR); profile.attackingWorkRate = aWR;
                System.Enum.TryParse(player.defendingWorkRate, out WorkRate dWR); profile.defendingWorkRate = dWR;

                System.Enum.TryParse(player.mainPosition, out PlayerPosition mPos); profile.mainPosition = mPos;
                System.Enum.TryParse(player.altPosition1, out PlayerPosition aPos1); profile.altPosition1 = aPos1;
                System.Enum.TryParse(player.altPosition2, out PlayerPosition aPos2); profile.altPosition2 = aPos2;

                profile.roles = new System.Collections.Generic.List<PlayerRoleData>();
                if (player.roles != null)
                {
                    foreach (var rData in player.roles)
                    {
                        if (System.Enum.TryParse(rData.role, true, out PlayerRole parsedRole) &&
                            System.Enum.TryParse(rData.familiarity, true, out RoleFamiliarity parsedFam))
                        {
                            profile.roles.Add(new PlayerRoleData { role = parsedRole, familiarity = parsedFam });
                        }
                    }
                }

                profile.acceleration = player.acceleration; profile.sprintSpeed = player.sprintSpeed;
                profile.positioning = player.positioning; profile.finishing = player.finishing;
                profile.shotPower = player.shotPower; profile.longShots = player.longShots;
                profile.volleys = player.volleys; profile.penalties = player.penalties;

                profile.vision = player.vision; profile.crossing = player.crossing;
                profile.freeKickAccuracy = player.freeKickAccuracy; profile.shortPassing = player.shortPassing;
                profile.longPassing = player.longPassing; profile.curve = player.curve;
                profile.agility = player.agility; profile.balance = player.balance;
                profile.reactions = player.reactions; profile.ballControl = player.ballControl;
                profile.dribbling = player.dribbling; profile.composure = player.composure;

                profile.interceptions = player.interceptions; profile.headingAccuracy = player.headingAccuracy;
                profile.defensiveAwareness = player.defensiveAwareness; profile.standingTackle = player.standingTackle;
                profile.slidingTackle = player.slidingTackle;
                profile.jumping = player.jumping; profile.stamina = player.stamina;
                profile.strength = player.strength; profile.aggression = player.aggression;
                profile.gkDiving = player.gkDiving; profile.gkHandling = player.gkHandling;
                profile.gkKicking = player.gkKicking; profile.gkPositioning = player.gkPositioning;
                profile.gkReflexes = player.gkReflexes;

                string cleanName = player.playerName.Replace(" ", "_").Replace(".", "");
                AssetDatabase.CreateAsset(profile, $"{teamFolderPath}/{cleanName}.asset");
            }

            AssetDatabase.SaveAssets();
            AssetDatabase.Refresh();
            logMessage = $"SUKSES! {teamData.players.Length} pemain {teamData.teamName} berhasil di-generate di folder {teamFolderPath}.";
        }
        catch (System.Exception e)
        {
            logMessage = "Error Parsing JSON: " + e.Message + "\nSilakan coba klik generate lagi (terkadang API AI menghasilkan format string yang salah).";
        }
    }
}

[System.Serializable] public class GeminiResponse { public Candidate[] candidates; }
[System.Serializable] public class Candidate { public Content content; }
[System.Serializable] public class Content { public Part[] parts; }
[System.Serializable] public class Part { public string text; }

[System.Serializable] public class FCGeneratedTeam { public string teamName; public FCPlayerData[] players; }

[System.Serializable]
public class FCPlayerData
{
    public string playerName; public string nationality; public int age; public float heightCm; public float weightKg;
    public string preferredFoot; public string attackingWorkRate; public string defendingWorkRate; public int weakFoot; public int skillMoves;
    public string mainPosition; public string altPosition1; public string altPosition2;
    public FCPlayerRoleJson[] roles;

    public int acceleration; public int sprintSpeed; public int positioning; public int finishing; public int shotPower; public int longShots; public int volleys; public int penalties;
    public int vision; public int crossing; public int freeKickAccuracy; public int shortPassing; public int longPassing; public int curve;
    public int agility; public int balance; public int reactions; public int ballControl; public int dribbling; public int composure;
    public int interceptions; public int headingAccuracy; public int defensiveAwareness; public int standingTackle; public int slidingTackle;
    public int jumping; public int stamina; public int strength; public int aggression;
    public int gkDiving; public int gkHandling; public int gkKicking; public int gkPositioning; public int gkReflexes;
}

[System.Serializable]
public class FCPlayerRoleJson
{
    public string role;
    public string familiarity;
}
#endif