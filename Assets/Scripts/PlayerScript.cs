using System.IO;
using System.Threading.Tasks;
using UnityEngine;
using UnityEngine.InputSystem;

public class PlayerScript : MonoBehaviour
{
    public Rigidbody2D playerBody;
    public BoxCollider2D playerCollision;
    public BoxCollider2D playerHitbox;
    private bool doubleJump = true;
    private bool airDash = true;
    public float jumpStrength;
    public float velocityMult;
    private bool isGrounded;
    private int framesPassed=0;
    public bool useRecorded = true;
    public InputGenerator inputGenerator;
    public TextAsset inputCsv;
    private bool[][] recordedInputs;
    private bool jumpHeldLastFrame;

    // Start is called once before the first execution of Update after the MonoBehaviour is created
    void Start()
    {
        if(useRecorded)
        {
            string csvText = LoadCsvText();

            if(csvText != null)
            {
                recordedInputs = ParseInputCsv(csvText);
                Debug.Log($"recorded input loaded: {recordedInputs.Length} lines, {recordedInputs[0].Length} frames");
            }
            else
            {
                Debug.LogWarning("no csv input");
            }
        }
    }

    private string LoadCsvText()
    {
        if(inputGenerator == null)
        {
            inputGenerator = FindFirstObjectByType<InputGenerator>();
        }

        if(inputGenerator != null)
        {
            inputGenerator.GenerateIfMissing();

            if(inputGenerator.FileExists())
            {
                return File.ReadAllText(inputGenerator.FilePath);
            }
        }

        return inputCsv != null ? inputCsv.text : null;
    }

    // Update is called once per frame
    void Update()
    {
        framesPassed++;

        ReadInput(out float moveInput, out bool jumpPressed);
        //float moveInput = Input.GetAxis("Horizontal");
        playerBody.linearVelocity = new Vector2(moveInput * velocityMult, playerBody.linearVelocity.y);

        if (jumpPressed && isGrounded)
        {
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, jumpStrength);
        }
        else if(jumpPressed && !isGrounded && doubleJump)
        {
            playerBody.linearVelocity = new Vector2(playerBody.linearVelocity.x, jumpStrength);
            doubleJump = false;
        }
    }

    private void ReadInput(out float moveInput, out bool jumpPressed)
    {
        if (recordedInputs == null)
        {
            moveInput = Input.GetAxis("Horizontal");
            jumpPressed = Input.GetButtonDown("Jump");
            return;
        }

        int frame = framesPassed - 1;
        bool left = IsHeld(InputGenerator.LeftLine, frame);
        bool right = IsHeld(InputGenerator.RightLine, frame);
        bool jumpHeld = IsHeld(InputGenerator.JumpLine, frame);

        moveInput = (right ? 1f : 0f) - (left ? 1f : 0f);
        jumpPressed = jumpHeld && !jumpHeldLastFrame;
        jumpHeldLastFrame = jumpHeld;
    }

    private bool IsHeld(int line, int frame)
    {
        if (line >= recordedInputs.Length)
        {
            return false;
        }

        bool[] states = recordedInputs[line];
        return frame < states.Length && states[frame];
    }

    private static bool[][] ParseInputCsv(string text)
    {
        string[] lines = text.Split('\n');
        bool[][] parsed = new bool[lines.Length][];

        for (int i = 0; i < lines.Length; i++)
        {
            string line = lines[i].TrimEnd('\r');
            parsed[i] = new bool[line.Length];

            for (int j = 0; j < line.Length; j++)
            {
                parsed[i][j] = line[j] == '1';
            }
        }

        return parsed;
    }

    private void OnTriggerExit2D(Collider2D col)
    {
        if(col.gameObject.tag == "Ground")
        {
            doubleJump = true;
            isGrounded = false;
        }
    }

    void OnCollisionEnter2D(Collision2D collision)
    {
        // Check if the player is on the ground
        if (collision.gameObject.CompareTag("Ground"))
        {
            isGrounded = true;
        }
    }

    private void OnTriggerEnter2D(Collider2D col)
    {
        if(col.gameObject.tag == "ObstacleStatic" || col.gameObject.tag == "ObstacleDynamic")
        {
            playerBody.constraints = RigidbodyConstraints2D.FreezePosition;
            Debug.Log($"player died, on frame {framesPassed}");
        }
    }

    private void MovementHandler()
    {
        float moveHorizontal = Input.GetAxis ("Horizontal");
        float moveVertical = Input.GetAxis ("Vertical");

        playerBody.linearVelocity = new Vector2(moveHorizontal * velocityMult, moveHorizontal * velocityMult);
    }
}
