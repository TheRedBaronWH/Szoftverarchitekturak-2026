using UnityEngine;
using UnityEngine.InputSystem;
using UnityEngine.EventSystems;

[RequireComponent(typeof(GameplayController))]
public sealed class TutorialControls : MonoBehaviour
{
    private GameplayController game;
    private GUIStyle statusStyle;

    private void Awake()
    {
        game = GetComponent<GameplayController>();
    }

    private void Update()
    {
        Keyboard keyboard = Keyboard.current;
        Gamepad gamepad = Gamepad.current;
        
        bool moveUp = (keyboard != null && (keyboard.upArrowKey.isPressed || keyboard.wKey.isPressed))
                      || (gamepad != null && (gamepad.dpad.up.isPressed || gamepad.leftStick.up.isPressed));
        bool moveRight = (keyboard != null && (keyboard.rightArrowKey.isPressed || keyboard.dKey.isPressed))
                         || (gamepad != null && (gamepad.dpad.right.isPressed || gamepad.leftStick.right.isPressed));
        bool moveDown = (keyboard != null && (keyboard.downArrowKey.isPressed || keyboard.sKey.isPressed))
                        || (gamepad != null && (gamepad.dpad.down.isPressed || gamepad.leftStick.down.isPressed));
        bool moveLeft = (keyboard != null && (keyboard.leftArrowKey.isPressed || keyboard.aKey.isPressed)) 
                        || (gamepad != null && (gamepad.dpad.left.isPressed || gamepad.leftStick.left.isPressed));
        bool switchPers = (keyboard != null && (keyboard.spaceKey.wasPressedThisFrame|| keyboard.enterKey.wasPressedThisFrame)) 
                          || (gamepad != null && (gamepad.buttonSouth.wasPressedThisFrame || gamepad.buttonEast.wasPressedThisFrame));
        bool hintButton = (keyboard != null && keyboard.hKey.wasPressedThisFrame) 
                          || (gamepad != null && (gamepad.buttonWest.wasPressedThisFrame || gamepad.buttonNorth.wasPressedThisFrame));
        bool menuButton = (keyboard != null && keyboard.escapeKey.wasPressedThisFrame)
                          || (gamepad != null && gamepad.startButton.wasPressedThisFrame);
        bool diagnosticsButton = (keyboard != null && keyboard.f3Key.wasPressedThisFrame)
                          || (gamepad != null && gamepad.selectButton.wasPressedThisFrame);
        
        if (!game.IsReady)
            return;
        if (game.IsEnding)
        {
            if (menuButton) game.SkipFinale();
            return;
        }
        if (game.IsPaused)
        {
            if (menuButton) game.ResumeGame();
            return;
        }
        if (game.IsInputBlocked)
            return;

        if (moveUp) { game.RequestDirectionalMove(Vector2.up); return; }
        if (moveRight) { game.RequestDirectionalMove(Vector2.right); return; }
        if (moveDown) { game.RequestDirectionalMove(Vector2.down); return; }
        if (moveLeft) { game.RequestDirectionalMove(Vector2.left); return; }
        if (switchPers) { game.ToggleMode(); return; }
        if (hintButton) { game.ShowHint(); return; }
        
        if (diagnosticsButton) game.ToggleDiagnostics();
        if (menuButton)
        {
            if (game.HasWon)
                game.ExitToMenu();
            else
                game.PauseGame();
            return;
        }

        if (keyboard != null)
        {
            if (keyboard.rKey.wasPressedThisFrame)
            {
                game.RestartLevel();
                return;
            }
            if (keyboard.nKey.wasPressedThisFrame)
            {
                game.NextLevel();
                return;
            }
            if (keyboard.f5Key.wasPressedThisFrame)
            {
                game.SaveProgress();
                return;
            }
            if (keyboard.f9Key.wasPressedThisFrame)
            {
                game.LoadProgress();
                return;
            }
            if (game.HasWon)
                return;
            
            for (int index = 0; index < PlatformShortcuts.Keys.Length; index++)
            {
                if (keyboard[PlatformShortcuts.Keys[index]].wasPressedThisFrame
                    || index < PlatformShortcuts.NumberPadKeys.Length && keyboard[PlatformShortcuts.NumberPadKeys[index]].wasPressedThisFrame)
                {
                    game.RequestMove("P" + (index + 1));
                    return;
                }
            }
        }

        if (game.HasWon)
            return;

        Mouse mouse = Mouse.current;
        Camera camera = Camera.main;
        if (mouse == null || camera == null || !mouse.leftButton.wasPressedThisFrame)
            return;
        if (MenuUI.IsPointerOverUI(mouse.position.ReadValue()))
            return;

        game.SelectScreenPosition(mouse.position.ReadValue());
    }

    // Passive labels only. All input is handled by the Input System above.
    private void OnGUI()
    {
        if (!game.IsReady || game.IsPaused || game.HasWon || !game.DebugVisible)
            return;

        if (statusStyle == null)
        {
            statusStyle = new GUIStyle(GUI.skin.box);
            statusStyle.font = Resources.GetBuiltinResource<Font>("LegacyRuntime.ttf");
            statusStyle.fontSize = 14;
            statusStyle.alignment = TextAnchor.MiddleLeft;
            statusStyle.wordWrap = true;
        }

        string mode = game.ModeB ? "B" : "A";
        string status = game.Feedback;

        GUI.Box(new Rect(12, Mathf.Max(12, Screen.height - 168), Mathf.Min(620, Screen.width - 24), 156),
            "Pálya: " + game.LevelNumber + "/" + game.LevelCount + " " + game.LevelName + "   |   Cél: " + game.Goal
            + "\nPlatform: " + game.Platform + "   |   Mód: " + mode + "   |   Járható: " + game.ReachablePlatforms()
            + "\nFelirat szerinti billentyű / kattintás: lépés   Space/A/B: nézőpontváltás   R: újra   Esc/Select: szünet"
            + "\nH: tipp   F5: mentés   F9: betöltés   N: következő pálya"
            + "\n" + status + "\n" + game.SaveFeedback, statusStyle);
    }
}
