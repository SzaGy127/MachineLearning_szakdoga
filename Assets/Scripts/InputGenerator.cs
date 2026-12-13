using UnityEngine;
using System.IO;
using System.Text;
#if UNITY_EDITOR
using UnityEditor;
#endif

public class InputGenerator : MonoBehaviour
{
    [SerializeField, Min(1)] private int frameCount = 2000;
    [SerializeField, Range(0, 1F)] private float leftChance = 0.7F;
    [SerializeField, Range(0, 1F)] private float rightChance = 0.7F;
    [SerializeField, Range(0, 1F)] private float jumpChance = 0.05F;
    //[SerializeField, Range(0, 1)] private float dashChance = 0.1F;
    [SerializeField] private string fileName = "RandomInputs.csv";
    [SerializeField] private bool useFixedSeed = false;
    [SerializeField] private int seed = 12345;

    public const int LeftLine = 0;
    public const int RightLine = 1;
    public const int JumpLine = 2;
    //public const int dashChance = 3;


    public string FilePath => Path.Combine(Application.dataPath, "InputRecordings", fileName);

    public bool FileExists()
    {
        return File.Exists(FilePath);
    }
    public void GenerateIfMissing()
    {
        /*if (FileExists())
        {
            Debug.Log($"Input CSV already exists at {FilePath}, skipping generation");
            return;
        }*/

        Generate();
    }

    [ContextMenu("Generate Random Input CSV")]
    public void Generate()
    {
        System.Random rng = useFixedSeed ? new System.Random(seed) : new System.Random();

        //normál esetben lenne egy 4. lehetséges gomb is
        //emiatt a float tömb 4d, nem 3d
        float[] chances = new float[3]; //majd finalized-ban átírni 4-re!!
        chances[0] = leftChance;
        chances[1] = rightChance;
        chances[2] = jumpChance;
        //chances[3] = dashChance;

        string[] lines = GenerateLines(frameCount, chances, rng);

        string path = FilePath;
        Directory.CreateDirectory(Path.GetDirectoryName(path));

        File.WriteAllLines(path, lines);
        Debug.Log($"Randomized input strings generated\n-Number of lines: {chances.Length}\n-Line length: {frameCount}");

        #if UNITY_EDITOR
        AssetDatabase.Refresh();
        #endif
    }

    public static string[] GenerateLines(int frameCount, float[] chances, System.Random rng)
    {
        char held = '1';
        char notHeld = '0';

        string[] lines = new string[chances.Length];
        StringBuilder sb = new StringBuilder(frameCount);

        for(int i = 0; i < chances.Length; i++)
        {
            sb.Clear();
            for(int j = 0; j  < frameCount; j++)
            {
                sb.Append(rng.NextDouble() < chances[i] ? held : notHeld);
            }
            lines[i] = sb.ToString();
        }

        return lines;
    }


    void Awake()
    {
        GenerateIfMissing();
    }

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {

    }

    // Update is called once per frame
    void Update()
    {

    }
}
